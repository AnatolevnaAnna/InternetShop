using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

namespace ShopClient
{
    public partial class Form1 : Form
    {
        private string _serverAddress = "127.0.0.1";
        private int _port = 8888;

        public Form1()
        {
            InitializeComponent();
        }

        private string SendRequest(string request)
        {
            using (var client = new TcpClient())
            {
                client.Connect(_serverAddress, _port);
                using (var stream = client.GetStream())
                using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    writer.WriteLine(request);
                    return reader.ReadLine() ?? "[]";
                }
            }
        }

        // Загрузка товаров (ORM)
        private async void buttonLoadProducts_Click(object sender, EventArgs e)
        {
            try
            {
                var json = await Task.Run(() => SendRequest("GET /products"));
                var products = JsonConvert.DeserializeObject<List<Product>>(json);
                dataGridView1.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\nУбедитесь, что сервер запущен");
            }
        }

        // Загрузка клиентов
        private async void buttonLoadClients_Click(object sender, EventArgs e)
        {
            try
            {
                var json = await Task.Run(() => SendRequest("GET /clients"));
                var clients = JsonConvert.DeserializeObject<List<Client>>(json);
                dataGridView1.DataSource = clients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\nУбедитесь, что сервер запущен");
            }
        }

        // Поиск
        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = textBoxSearch.Text;
                var json = await Task.Run(() => SendRequest($"GET /products/search?name={searchText}"));
                var products = JsonConvert.DeserializeObject<List<Product>>(json);
                dataGridView1.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // ДОБАВЛЕНИЕ ТОВАРА (ORM)
        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = ShowInputDialog("Добавление товара", "Введите название товара:", "Новый товар");
                string priceStr = ShowInputDialog("Добавление товара", "Введите цену:", "1000");
                string stockStr = ShowInputDialog("Добавление товара", "Введите количество на складе:", "10");

                if (!decimal.TryParse(priceStr, out decimal price) || !int.TryParse(stockStr, out int stock))
                {
                    MessageBox.Show("Некорректные цена или количество");
                    return;
                }

                var product = new Product
                {
                    Name = name,
                    Price = price,
                    Stock = stock,
                    CategoryId = 1,
                    StyleId = 1
                };

                var json = JsonConvert.SerializeObject(product);
                var response = await Task.Run(() => SendRequest($"POST /products {json}"));
                MessageBox.Show(response);
                buttonLoadProducts_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // УДАЛЕНИЕ ТОВАРА (ORM)
        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                    var result = MessageBox.Show($"Удалить товар с ID={id}?", "Подтверждение", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        var response = await Task.Run(() => SendRequest($"DELETE /products/{id}"));
                        MessageBox.Show(response);
                        buttonLoadProducts_Click(sender, e);
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для удаления");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // ИЗМЕНЕНИЕ ТОВАРА (ORM)
        private async void buttonEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                    string oldName = dataGridView1.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "";

                    string newName = ShowInputDialog("Редактирование", "Введите новое название:", oldName);
                    string priceStr = ShowInputDialog("Редактирование", "Введите новую цену:", "1000");
                    string stockStr = ShowInputDialog("Редактирование", "Введите новое количество:", "10");

                    if (!decimal.TryParse(priceStr, out decimal price) || !int.TryParse(stockStr, out int stock))
                    {
                        MessageBox.Show("Некорректные цена или количество");
                        return;
                    }

                    var product = new Product { Name = newName, Price = price, Stock = stock, CategoryId = 1, StyleId = 1 };
                    var json = JsonConvert.SerializeObject(product);
                    var response = await Task.Run(() => SendRequest($"PUT /products/{id}|{json}"));
                    MessageBox.Show(response);
                    buttonLoadProducts_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Выберите товар для редактирования");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // ============ SQL ЗАПРОСЫ ============

        // SQL: Загрузка товаров
        private async void buttonSqlLoad_Click(object sender, EventArgs e)
        {
            try
            {
                var json = await Task.Run(() => SendRequest("SQL|GET /products"));
                var products = JsonConvert.DeserializeObject<List<Product>>(json);
                dataGridView1.DataSource = products;
                MessageBox.Show("Товары загружены через SQL!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка SQL: {ex.Message}");
            }
        }

        // SQL: Добавление товара
        private async void buttonSqlAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = ShowInputDialog("SQL Добавление", "Введите название:", "SQL Товар");
                string priceStr = ShowInputDialog("SQL Добавление", "Введите цену:", "500");
                string stockStr = ShowInputDialog("SQL Добавление", "Введите количество:", "5");

                if (!decimal.TryParse(priceStr, out decimal price) || !int.TryParse(stockStr, out int stock))
                {
                    MessageBox.Show("Некорректные данные");
                    return;
                }

                var product = new Product { Name = name, Price = price, Stock = stock, CategoryId = 1, StyleId = 1 };
                var json = JsonConvert.SerializeObject(product);
                var response = await Task.Run(() => SendRequest($"SQL|POST /products {json}"));
                MessageBox.Show($"SQL ответ: {response}");
                buttonSqlLoad_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // SQL: Удаление товара
        private async void buttonSqlDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                    var result = MessageBox.Show($"SQL: Удалить товар с ID={id}?", "Подтверждение", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        var response = await Task.Run(() => SendRequest($"SQL|DELETE /products/{id}"));
                        MessageBox.Show($"SQL ответ: {response}");
                        buttonSqlLoad_Click(sender, e);
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для удаления");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка SQL DELETE: {ex.Message}");
            }
        }

        // SQL: Изменение товара
        private async void buttonSqlEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                    string oldName = dataGridView1.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "";

                    string newName = ShowInputDialog("SQL Редактирование", "Введите новое название:", oldName);
                    string priceStr = ShowInputDialog("SQL Редактирование", "Введите новую цену:", "1000");
                    string stockStr = ShowInputDialog("SQL Редактирование", "Введите новое количество:", "10");

                    if (!decimal.TryParse(priceStr, out decimal price) || !int.TryParse(stockStr, out int stock))
                    {
                        MessageBox.Show("Некорректные цена или количество");
                        return;
                    }

                    var product = new Product { Name = newName, Price = price, Stock = stock, CategoryId = 1, StyleId = 1 };
                    var json = JsonConvert.SerializeObject(product);
                    var response = await Task.Run(() => SendRequest($"SQL|PUT /products/{id}|{json}"));
                    MessageBox.Show($"SQL ответ: {response}");
                    buttonSqlLoad_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Выберите товар для редактирования");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка SQL UPDATE: {ex.Message}");
            }
        }

        // КНОПКА ВЫХОДА
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Простой диалог ввода
        private string ShowInputDialog(string title, string prompt, string defaultValue = "")
        {
            Form dialog = new Form();
            TextBox textBox = new TextBox();
            Button okButton = new Button();
            Button cancelButton = new Button();

            dialog.Text = title;
            dialog.Size = new Size(300, 150);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.ControlBox = false;

            Label label = new Label();
            label.Text = prompt;
            label.Location = new Point(10, 10);
            label.Size = new Size(260, 20);

            textBox.Text = defaultValue;
            textBox.Location = new Point(10, 35);
            textBox.Size = new Size(260, 20);

            okButton.Text = "OK";
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(120, 70);
            okButton.Size = new Size(70, 25);

            cancelButton.Text = "Отмена";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(200, 70);
            cancelButton.Size = new Size(70, 25);

            dialog.Controls.Add(label);
            dialog.Controls.Add(textBox);
            dialog.Controls.Add(okButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog() == DialogResult.OK)
                return textBox.Text;
            else
                return defaultValue;
        }

        // Обязательные методы для Designer
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
        private void button1_Click_2(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
    }

    // Модели данных
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public int StyleId { get; set; }
    }

    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}