using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ZBookFinal
{
    public partial class AdminUsersWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";

        public AdminUsersWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.UserID, u.Login, u.Email, u.DisplayName, r.RoleName, u.IsFrozen
                    FROM Users u
                    INNER JOIN Roles r ON u.RoleID = r.RoleID", conn);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                UsersGrid.ItemsSource = dt.DefaultView;
            }
        }

        private void ToggleFreeze_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                // сначала получаем текущее состояние
                var getCmd = new SqlCommand("SELECT IsFrozen FROM Users WHERE UserID = @id", conn);
                getCmd.Parameters.AddWithValue("@id", userId);
                bool isFrozen = (bool)getCmd.ExecuteScalar();
                bool newState = !isFrozen;
                var updCmd = new SqlCommand("UPDATE Users SET IsFrozen = @state WHERE UserID = @id", conn);
                updCmd.Parameters.AddWithValue("@state", newState);
                updCmd.Parameters.AddWithValue("@id", userId);
                updCmd.ExecuteNonQuery();
            }
            LoadUsers();
        }
    }
}