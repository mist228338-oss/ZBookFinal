using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
namespace ZBookFinal
{
    public partial class MyReadingListsWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";
        private int _userID;

        public MyReadingListsWindow(int userID)
        {
            InitializeComponent();
            _userID = userID;
            LoadLists();
        }

        private void LoadLists()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT rl.ReadingListID, b.Title, rl.Status, rl.AddedAt
                    FROM ReadingLists rl
                    INNER JOIN Books b ON rl.BookID = b.BookID
                    WHERE rl.UserID = @uid
                    ORDER BY rl.AddedAt DESC", conn);
                cmd.Parameters.AddWithValue("@uid", _userID);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                ListsGrid.ItemsSource = dt.DefaultView;
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM ReadingLists WHERE ReadingListID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            LoadLists();
        }
    }
}