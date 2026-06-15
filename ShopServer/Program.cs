using ShopServer.Models;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;

namespace ShopServer
{
    class Program
    {
        // Используем Singleton для получения контекста БД
        private static AppDbContext _db = DatabaseSingleton.Instance.GetContext();
        private static TcpListener? _server;

        static async Task Main(string[] args)
        {
            _db.Database.EnsureCreated();
            SeedDatabase();

            _server = new TcpListener(System.Net.IPAddress.Loopback, 8888);
            _server.Start();
            Console.WriteLine("TCP сервер запущен на порту 8888");
            Console.WriteLine("Ожидание подключений...");

            // При завершении программы освобождаем ресурсы
            AppDomain.CurrentDomain.ProcessExit += (s, e) =>
            {
                DatabaseSingleton.Instance.Dispose();
                Console.WriteLine("Ресурсы освобождены");
            };

            while (true)
            {
                var client = await _server.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(client));
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            Console.WriteLine("Клиент подключился");
            using (client)
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                try
                {
                    string? request = await reader.ReadLineAsync();
                    Console.WriteLine($"Запрос: {request}");

                    string response = ProcessRequest(request ?? "");
                    await writer.WriteLineAsync(response);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            Console.WriteLine("Клиент отключился");
        }

        private static string ProcessRequest(string request)
        {
            Console.WriteLine($"Обработка: {request}");
            try
            {
                // ============ АВТОРИЗАЦИЯ ============
                if (request.StartsWith("LOGIN|"))
                {
                    var parts = request.Split('|');
                    if (parts.Length >= 3 && parts[1] == "admin" && parts[2] == "123")
                        return "OK";
                    return "FAIL";
                }

                // ============ ORM ЗАПРОСЫ ============
                if (request == "GET /products")
                {
                    var products = _db.Products.Include(p => p.Category).Include(p => p.Style).ToList();
                    return JsonConvert.SerializeObject(products);
                }
                else if (request == "GET /clients")
                {
                    var clients = _db.Clients.ToList();
                    return JsonConvert.SerializeObject(clients);
                }
                else if (request.StartsWith("GET /products/search?name="))
                {
                    var searchName = request.Replace("GET /products/search?name=", "");
                    var products = _db.Products.Where(p => p.Name.Contains(searchName)).ToList();
                    return JsonConvert.SerializeObject(products);
                }
                else if (request.StartsWith("POST /products"))
                {
                    var json = request.Substring(request.IndexOf('{'));
                    var product = JsonConvert.DeserializeObject<Product>(json);
                    if (product != null)
                    {
                        _db.Products.Add(product);
                        _db.SaveChanges();
                        return JsonConvert.SerializeObject(new { success = true, id = product.Id });
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }
                else if (request.StartsWith("DELETE /products/"))
                {
                    var idStr = request.Replace("DELETE /products/", "");
                    if (int.TryParse(idStr, out int id))
                    {
                        var product = _db.Products.Find(id);
                        if (product != null)
                        {
                            _db.Products.Remove(product);
                            _db.SaveChanges();
                            return JsonConvert.SerializeObject(new { success = true });
                        }
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }
                else if (request.StartsWith("PUT /products/"))
                {
                    var parts = request.Split('|');
                    var idStr = parts[0].Replace("PUT /products/", "");
                    if (int.TryParse(idStr, out int id) && parts.Length > 1)
                    {
                        var product = _db.Products.Find(id);
                        if (product != null)
                        {
                            var updated = JsonConvert.DeserializeObject<Product>(parts[1]);
                            if (updated != null)
                            {
                                product.Name = updated.Name;
                                product.Price = updated.Price;
                                product.Stock = updated.Stock;
                                _db.SaveChanges();
                                return JsonConvert.SerializeObject(new { success = true });
                            }
                        }
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }

                // ============ SQL ЗАПРОСЫ (с префиксом SQL|) ============
                else if (request.StartsWith("SQL|GET /products"))
                {
                    using (var command = _db.Database.GetDbConnection().CreateCommand())
                    {
                        command.CommandText = "SELECT Id, Name, Price, Stock, CategoryId, StyleId FROM Products";
                        _db.Database.OpenConnection();
                        using (var reader = command.ExecuteReader())
                        {
                            var products = new List<Product>();
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Price = reader.GetDecimal(2),
                                    Stock = reader.GetInt32(3),
                                    CategoryId = reader.GetInt32(4),
                                    StyleId = reader.GetInt32(5)
                                });
                            }
                            return JsonConvert.SerializeObject(products);
                        }
                    }
                }
                else if (request.StartsWith("SQL|POST /products"))
                {
                    var json = request.Substring(request.IndexOf('{'));
                    var product = JsonConvert.DeserializeObject<Product>(json);
                    if (product != null)
                    {
                        using (var command = _db.Database.GetDbConnection().CreateCommand())
                        {
                            command.CommandText = "INSERT INTO Products (Name, Price, Stock, CategoryId, StyleId) VALUES (@name, @price, @stock, @catId, @styleId)";
                            var p1 = command.CreateParameter(); p1.ParameterName = "@name"; p1.Value = product.Name;
                            var p2 = command.CreateParameter(); p2.ParameterName = "@price"; p2.Value = product.Price;
                            var p3 = command.CreateParameter(); p3.ParameterName = "@stock"; p3.Value = product.Stock;
                            var p4 = command.CreateParameter(); p4.ParameterName = "@catId"; p4.Value = product.CategoryId;
                            var p5 = command.CreateParameter(); p5.ParameterName = "@styleId"; p5.Value = product.StyleId;
                            command.Parameters.AddRange(new[] { p1, p2, p3, p4, p5 });
                            _db.Database.OpenConnection();
                            int rows = command.ExecuteNonQuery();
                            return JsonConvert.SerializeObject(new { success = rows > 0 });
                        }
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }
                else if (request.StartsWith("SQL|DELETE /products/"))
                {
                    var idStr = request.Replace("SQL|DELETE /products/", "");
                    if (int.TryParse(idStr, out int id))
                    {
                        using (var command = _db.Database.GetDbConnection().CreateCommand())
                        {
                            command.CommandText = "DELETE FROM Products WHERE Id = @id";
                            var p = command.CreateParameter(); p.ParameterName = "@id"; p.Value = id;
                            command.Parameters.Add(p);
                            _db.Database.OpenConnection();
                            int rows = command.ExecuteNonQuery();
                            return JsonConvert.SerializeObject(new { success = rows > 0 });
                        }
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }
                else if (request.StartsWith("SQL|PUT /products/"))
                {
                    var parts = request.Split('|');
                    var idStr = parts[0].Replace("SQL|PUT /products/", "");
                    if (int.TryParse(idStr, out int id) && parts.Length > 1)
                    {
                        var product = JsonConvert.DeserializeObject<Product>(parts[1]);
                        if (product != null)
                        {
                            using (var command = _db.Database.GetDbConnection().CreateCommand())
                            {
                                command.CommandText = "UPDATE Products SET Name = @name, Price = @price, Stock = @stock, CategoryId = @catId, StyleId = @styleId WHERE Id = @id";
                                var p1 = command.CreateParameter(); p1.ParameterName = "@name"; p1.Value = product.Name;
                                var p2 = command.CreateParameter(); p2.ParameterName = "@price"; p2.Value = product.Price;
                                var p3 = command.CreateParameter(); p3.ParameterName = "@stock"; p3.Value = product.Stock;
                                var p4 = command.CreateParameter(); p4.ParameterName = "@catId"; p4.Value = product.CategoryId;
                                var p5 = command.CreateParameter(); p5.ParameterName = "@styleId"; p5.Value = product.StyleId;
                                var p6 = command.CreateParameter(); p6.ParameterName = "@id"; p6.Value = id;
                                command.Parameters.AddRange(new[] { p1, p2, p3, p4, p5, p6 });
                                _db.Database.OpenConnection();
                                int rows = command.ExecuteNonQuery();
                                return JsonConvert.SerializeObject(new { success = rows > 0 });
                            }
                        }
                    }
                    return JsonConvert.SerializeObject(new { success = false });
                }
                else
                {
                    return "[]";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return $"{{\"error\": \"{ex.Message}\"}}";
            }
        }

        private static void SeedDatabase()
        {
            if (!_db.Categories.Any())
            {
                _db.Categories.AddRange(
                    new Category { Name = "Футболки" },
                    new Category { Name = "Джинсы" },
                    new Category { Name = "Куртки" },
                    new Category { Name = "Обувь" }
                );
                _db.SaveChanges();
            }

            if (!_db.Styles.Any())
            {
                _db.Styles.AddRange(
                    new Style { Name = "Casual" },
                    new Style { Name = "Sport" },
                    new Style { Name = "Office" }
                );
                _db.SaveChanges();
            }

            if (!_db.Products.Any())
            {
                _db.Products.AddRange(
                    new Product { Name = "Белая футболка", Price = 999, CategoryId = 1, StyleId = 1, Stock = 50 },
                    new Product { Name = "Черная футболка", Price = 999, CategoryId = 1, StyleId = 1, Stock = 45 },
                    new Product { Name = "Синие джинсы", Price = 2999, CategoryId = 2, StyleId = 1, Stock = 30 }
                );
                _db.SaveChanges();
            }

            if (!_db.Clients.Any())
            {
                _db.Clients.AddRange(
                    new Client { Name = "Анна Иванова", Email = "anna@mail.ru", PasswordHash = "hash123", Phone = "1234567", Address = "Москва" }
                );
                _db.SaveChanges();
            }
        }
    }
}