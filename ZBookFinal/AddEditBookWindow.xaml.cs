using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace ZBookFinal
{
    public partial class AddEditBookWindow : Window
    {
        private const string ConnectionString = "Server=ZXC;Database=ZXCZXC;Integrated Security=True;TrustServerCertificate=True;";
        private int _authorID;

        public AddEditBookWindow(int authorID)
        {
            InitializeComponent();
            _authorID = authorID;
            LoadGenres();
        }

        private void LoadGenres()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT GenreID, GenreName FROM Genres ORDER BY GenreName", conn);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                GenresListBox.ItemsSource = dt.DefaultView;
                GenresListBox.DisplayMemberPath = "GenreName";
                GenresListBox.SelectedValuePath = "GenreID";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleBox.Text.Trim();
            string desc = DescriptionBox.Text.Trim();
            string content = ContentBox.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                // вставка книги
                var insertBook = new SqlCommand(@"
                    INSERT INTO Books (Title, Description, Content, AuthorID, IsFrozen, CreatedAt)
                    VALUES (@title, @desc, @content, @author, 0, @created);
                    SELECT SCOPE_IDENTITY();", conn);
                insertBook.Parameters.AddWithValue("@title", title);
                insertBook.Parameters.AddWithValue("@desc", desc);
                insertBook.Parameters.AddWithValue("@content", content);
                insertBook.Parameters.AddWithValue("@author", _authorID);
                insertBook.Parameters.AddWithValue("@created", DateTime.Now);
                int bookId = Convert.ToInt32(insertBook.ExecuteScalar());

                // добавление жанров
                foreach (DataRowView row in GenresListBox.SelectedItems)
                {
                    int genreId = Convert.ToInt32(row["GenreID"]);
                    var insertGenre = new SqlCommand("INSERT INTO BookGenres (BookID, GenreID) VALUES (@bid, @gid)", conn);
                    insertGenre.Parameters.AddWithValue("@bid", bookId);
                    insertGenre.Parameters.AddWithValue("@gid", genreId);
                    insertGenre.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Книга добавлена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}