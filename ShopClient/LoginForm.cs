using System.Net.Sockets;
using System.Text;

namespace ShopClient
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string login = textBoxLogin.Text;
                string password = textBoxPassword.Text;

                using (var client = new TcpClient())
                {
                    await client.ConnectAsync("127.0.0.1", 8888);

                    using (var stream = client.GetStream())
                    using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        // Отправляем запрос
                        await writer.WriteLineAsync($"LOGIN|{login}|{password}");

                        // Читаем ответ
                        string response = await reader.ReadLineAsync();

                        // Отладка
                        MessageBox.Show($"Ответ сервера: '{response}'");

                        if (response == "OK")
                        {
                            MessageBox.Show("Вход выполнен!");
                            var mainForm = new Form1();
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}