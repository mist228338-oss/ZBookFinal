using System;
using System.Data.SqlClient;
using System.Windows;

namespace ZBookFinal
{
    public partial class RegisterWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";

        public RegisterWindow() => InitializeComponent();

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string email = EmailTextBox.Text.Trim();
            string displayName = DisplayNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                // проверка существования логина
                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Login = @login", conn);
                checkCmd.Parameters.AddWithValue("@login", login);
                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("Логин уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // получаем роль Reader (ID обычно 1, но лучше запросом)
                var roleCmd = new SqlCommand("SELECT RoleID FROM Roles WHERE RoleName = 'Reader'", conn);
                object roleObj = roleCmd.ExecuteScalar();
                if (roleObj == null)
                {
                    MessageBox.Show("Роль Reader не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int roleId = (int)roleObj;

                // вставка пользователя
                var insertCmd = new SqlCommand(@"
                    INSERT INTO Users (Login, PasswordHash, Email, DisplayName, RoleID, IsFrozen, CreatedAt)
                    VALUES (@login, @pass, @email, @display, @roleId, 0, @created)", conn);
                insertCmd.Parameters.AddWithValue("@login", login);
                insertCmd.Parameters.AddWithValue("@pass", password);
                insertCmd.Parameters.AddWithValue("@email", email);
                insertCmd.Parameters.AddWithValue("@display", displayName);
                insertCmd.Parameters.AddWithValue("@roleId", roleId);
                insertCmd.Parameters.AddWithValue("@created", DateTime.Now);
                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
        }
    }
}