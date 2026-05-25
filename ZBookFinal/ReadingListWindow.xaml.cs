using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ZBookFinal
{
    public partial class ReadingListWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";
        private int _userID, _bookID;

        public ReadingListWindow(int userID, int bookID)
        {
            InitializeComponent();
            _userID = userID;
            _bookID = bookID;
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Status FROM ReadingLists WHERE UserID = @uid AND BookID = @bid", conn);
                cmd.Parameters.AddWithValue("@uid", userID);
                cmd.Parameters.AddWithValue("@bid", bookID);
                object status = cmd.ExecuteScalar();
                if (status != null) StatusCombo.Text = status.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string status = (StatusCombo.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (string.IsNullOrEmpty(status)) return;

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM ReadingLists WHERE UserID = @uid AND BookID = @bid)
                        UPDATE ReadingLists SET Status = @status WHERE UserID = @uid AND BookID = @bid
                    ELSE
                        INSERT INTO ReadingLists (UserID, BookID, Status, AddedAt) VALUES (@uid, @bid, @status, GETDATE())", conn);
                cmd.Parameters.AddWithValue("@uid", _userID);
                cmd.Parameters.AddWithValue("@bid", _bookID);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Список обновлён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}