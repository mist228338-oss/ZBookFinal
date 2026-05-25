using System;
using System.Data.SqlClient;
using System.Windows;

namespace ZBookFinal
{
    public partial class LoginWindow : Window
    {
        // Строка подключения – измените под свой сервер
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";

        public LoginWindow() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT u.UserID, u.IsFrozen, r.RoleName 
                    FROM Users u
                    INNER JOIN Roles r ON u.RoleID = r.RoleID
                    WHERE u.Login = @login AND u.PasswordHash = @password";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            bool isFrozen = reader.GetBoolean(1);
                            string role = reader.GetString(2);
                            if (!isFrozen)
                            {
                                new MainWindow(userId, role).Show();
                                Close();
                            }
                            else
                                MessageBox.Show("Аккаунт заморожен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                            MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e) => new RegisterWindow().ShowDialog();
    }
}