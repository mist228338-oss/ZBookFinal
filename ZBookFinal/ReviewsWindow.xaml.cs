using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ZBookFinal
{
    public partial class ReviewsWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";
        private int _bookID, _userID;

        public ReviewsWindow(int bookID, int userID)
        {
            InitializeComponent();
            _bookID = bookID;
            _userID = userID;
            LoadBookTitle();
            LoadReviews();
        }

        private void LoadBookTitle()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Title FROM Books WHERE BookID = @id", conn);
                cmd.Parameters.AddWithValue("@id", _bookID);
                object title = cmd.ExecuteScalar();
                BookTitleText.Text = title?.ToString();
            }
        }

        private void LoadReviews()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.Login, r.Rating, r.Comment, r.CreatedAt
                    FROM Reviews r
                    INNER JOIN Users u ON r.UserID = u.UserID
                    WHERE r.BookID = @bookId
                    ORDER BY r.CreatedAt DESC", conn);
                cmd.Parameters.AddWithValue("@bookId", _bookID);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                ReviewsGrid.ItemsSource = dt.DefaultView;
            }
        }

        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            int rating = int.Parse((RatingCombo.SelectedItem as ComboBoxItem).Content.ToString());
            string comment = CommentBox.Text.Trim();
            if (string.IsNullOrEmpty(comment))
            {
                MessageBox.Show("Введите текст отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO Reviews (BookID, UserID, Rating, Comment, CreatedAt)
                    VALUES (@bid, @uid, @rate, @comm, @date)", conn);
                cmd.Parameters.AddWithValue("@bid", _bookID);
                cmd.Parameters.AddWithValue("@uid", _userID);
                cmd.Parameters.AddWithValue("@rate", rating);
                cmd.Parameters.AddWithValue("@comm", comment);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Отзыв добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}