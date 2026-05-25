using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ZBookFinal
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";

        private int _currentUserID;
        private string _currentUserRole;
        private DataTable _allBooks;

        public MainWindow(int userID, string role)
        {
            InitializeComponent();
            _currentUserID = userID;
            _currentUserRole = role;
            LoadGenres();
            LoadBooks();
            if (role == "Author" || role == "Admin") AddBookButton.Visibility = Visibility.Visible;
            if (role == "Admin") AdminMenu.Visibility = Visibility.Visible;
        }

        private void LoadGenres()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT GenreID, GenreName FROM Genres ORDER BY GenreName", conn);
                var reader = cmd.ExecuteReader();
                GenreFilterCombo.Items.Add(new { Id = 0, Name = "Все жанры" });
                while (reader.Read())
                    GenreFilterCombo.Items.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                GenreFilterCombo.DisplayMemberPath = "Name";
                GenreFilterCombo.SelectedValuePath = "Id";
                GenreFilterCombo.SelectedIndex = 0;
            }
        }

        private void LoadBooks()
        {
            string sql = @"
                SELECT b.BookID, b.Title, b.AvgRating, u.Login AS AuthorName,
                    STUFF((SELECT ', ' + g.GenreName 
                           FROM BookGenres bg 
                           INNER JOIN Genres g ON bg.GenreID = g.GenreID 
                           WHERE bg.BookID = b.BookID 
                           FOR XML PATH('')), 1, 2, '') AS Genres
                FROM Books b
                INNER JOIN Users u ON b.AuthorID = u.UserID
                WHERE b.IsFrozen = 0
                ORDER BY b.Title";
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var da = new SqlDataAdapter(sql, conn);
                _allBooks = new DataTable();
                da.Fill(_allBooks);
                ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allBooks.AsEnumerable();

            if (GenreFilterCombo.SelectedItem != null && (int)GenreFilterCombo.SelectedValue != 0)
            {
                int genreId = (int)GenreFilterCombo.SelectedValue;
                // получаем ID книг этого жанра
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT BookID FROM BookGenres WHERE GenreID = @gid", conn);
                    cmd.Parameters.AddWithValue("@gid", genreId);
                    var set = new HashSet<int>();
                    var reader = cmd.ExecuteReader();
                    while (reader.Read()) set.Add(reader.GetInt32(0));
                    filtered = filtered.Where(row => set.Contains(row.Field<int>("BookID")));
                }
            }

            string search = SearchBox.Text?.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(row => row.Field<string>("Title").ToLower().Contains(search));

            BooksGrid.ItemsSource = filtered.CopyToDataTable().DefaultView;
        }

        private void GenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            int bookId = (int)((Button)sender).Tag;
            new ReviewsWindow(bookId, _currentUserID).ShowDialog();
            LoadBooks();
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            int bookId = (int)((Button)sender).Tag;
            new ReadingListWindow(_currentUserID, bookId).ShowDialog();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            new AddEditBookWindow(_currentUserID).ShowDialog();
            LoadBooks();
        }

        private void MyReadingLists_Click(object sender, RoutedEventArgs e)
        {
            new MyReadingListsWindow(_currentUserID).ShowDialog();
        }

        private void ManageUsers_Click(object sender, RoutedEventArgs e)
        {
            new AdminUsersWindow().ShowDialog();
        }

        private void TopBooks_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT TOP 5 b.Title, COUNT(r.ReviewID) AS ReviewCount
                    FROM Books b
                    LEFT JOIN Reviews r ON b.BookID = r.BookID
                    GROUP BY b.BookID, b.Title
                    ORDER BY ReviewCount DESC, b.Title", conn);
                var reader = cmd.ExecuteReader();
                string msg = "";
                while (reader.Read())
                    msg += $"{reader.GetString(0)} – {reader.GetInt32(1)} отзывов\n";
                MessageBox.Show(msg, "Топ-5 книг");
            }
        }

        private void TopRaters_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT DISTINCT u.Login, u.Email
                    FROM Users u
                    INNER JOIN Reviews r ON u.UserID = r.UserID
                    WHERE r.Rating = 10", conn);
                var reader = cmd.ExecuteReader();
                string msg = "";
                while (reader.Read())
                    msg += $"{reader.GetString(0)} ({reader.GetString(1)})\n";
                MessageBox.Show(msg, "Пользователи с оценкой 10");
            }
        }

        private void GenreStats_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT g.GenreName, COUNT(DISTINCT bg.BookID) AS BooksCount, AVG(CAST(r.Rating AS FLOAT)) AS AvgRating
                    FROM Genres g
                    LEFT JOIN BookGenres bg ON g.GenreID = bg.GenreID
                    LEFT JOIN Books b ON bg.BookID = b.BookID
                    LEFT JOIN Reviews r ON b.BookID = r.BookID
                    GROUP BY g.GenreID, g.GenreName
                    ORDER BY AvgRating DESC", conn);
                var reader = cmd.ExecuteReader();
                string report = "";
                while (reader.Read())
                    report += $"{reader.GetString(0)}: книг {reader.GetInt32(1)}, рейтинг {reader.GetDouble(2):F2}\n";
                MessageBox.Show(report, "Статистика по жанрам");
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}