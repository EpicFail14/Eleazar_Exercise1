using lab8;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Net.Http;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab8
{
    public partial class Form1 : Form
    {
        private int pageSize = 10;
        private int currentPage = 1;

        public Form1()
        {
            InitializeComponent();
        }

        public class Author
        {
            public int AuthorID { get; set; }

            public string Name { get; set; }

            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }

            public string Title { get; set; }

            public int AuthorID { get; set; }

            public virtual Author Author { get; set; }
        }

        public class BookDisplay
        {
            public int BookID { get; set; }

            public string Title { get; set; }

            public string AuthorName { get; set; }

            public override string ToString()
            {
                return $"{BookID} - {Title} - {AuthorName}";
            }
        }

        // LOAD BOOKS
        private async Task LoadBooksAsync()
        {
            listBoxBooks.DataSource = null;

            listBoxBooks.DataSource =
            await GetBooksByPageAsync(currentPage);

            listBoxBooks.ClearSelected();
        }

        // GET BOOKS WITH PAGINATION
        public async Task<List<BookDisplay>>
            GetBooksByPageAsync(int pageNumber)
        {
            using (var context = new BookstoreContext())
            {
                var books = await context.Books
                    .Include(b => b.Author)
                    .OrderBy(b => b.BookID)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(b => new BookDisplay
                    {
                        BookID = b.BookID,
                        Title = b.Title,
                        AuthorName = b.Author.Name
                    })
                    .ToListAsync();

                return books;
            }
        }

        // GET ALL BOOKS
        public async Task<List<BookDisplay>>
            GetBooksAsync()
        {
            using (var context = new BookstoreContext())
            {
                var books = await context.Books
                    .Include(b => b.Author)
                    .Select(b => new BookDisplay
                    {
                        BookID = b.BookID,
                        Title = b.Title,
                        AuthorName = b.Author.Name
                    })
                    .ToListAsync();

                return books;
            }
        }

        // ADD BOOK
        public async Task AddAuthorWithBookAsync(
            string authorName,
            string bookTitle)
        {
            try
            {
                using (var context =
                    new BookstoreContext())
                {
                    var author = new Author
                    {
                        Name = authorName
                    };

                    var book = new Book
                    {
                        Title = bookTitle,
                        Author = author
                    };

                    context.Authors.Add(author);

                    context.Books.Add(book);

                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE
        public async Task UpdateBookAndAuthorAsync(
            int bookId,
            string newTitle,
            string newAuthorName)
        {
            using (var context =
                new BookstoreContext())
            {
                var book = await context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(
                        b => b.BookID == bookId);

                if (book != null)
                {
                    book.Title = newTitle;

                    book.Author.Name = newAuthorName;

                    await context.SaveChangesAsync();
                }
            }
        }

        // DELETE
        public async Task DeleteBookAsync(
            int bookId)
        {
            using (var context =
                new BookstoreContext())
            {
                var book = await context.Books
                    .FirstOrDefaultAsync(
                        b => b.BookID == bookId);

                if (book != null)
                {
                    context.Books.Remove(book);

                    await context.SaveChangesAsync();
                }
            }
        }

        // SEARCH
        public async Task<List<BookDisplay>>
            SearchBooksAsync(string title)
        {
            using (var context =
                new BookstoreContext())
            {
                var books = await context.Books
                    .Include(b => b.Author)
                    .Where(b =>
                        b.Title.Contains(title))
                    .Select(b => new BookDisplay
                    {
                        BookID = b.BookID,
                        Title = b.Title,
                        AuthorName = b.Author.Name
                    })
                    .ToListAsync();

                return books;
            }
        }

        // EXPORT BOOKS
        public async Task ExportBooksAsync(
            string filePath)
        {
            var books =
                await GetBooksByPageAsync(currentPage);

            using (StreamWriter writer =
                new StreamWriter(filePath))
            {
                foreach (var book in books)
                {
                    await writer.WriteLineAsync(
                        $"{book.BookID} - {book.Title} - {book.AuthorName}");
                }
            }
        }

        // GOOGLE BOOKS API
        public async Task<string>
            GetBookInfoFromAPIAsync(
            string isbn)
        {
            try
            {
                string apiUrl =
                    $"https://www.googleapis.com/books/v1/volumes?q=isbn:{isbn}";

                using (HttpClient client =
                    new HttpClient())
                {
                    var response =
                        await client.GetStringAsync(apiUrl);

                    JObject jsonResponse =
                        JObject.Parse(response);

                    if (jsonResponse["items"] == null)
                    {
                        return "No book found.";
                    }

                    var title =
                        jsonResponse["items"][0]
                        ["volumeInfo"]["title"]
                        .ToString();

                    var authors =
                        string.Join(", ",
                        jsonResponse["items"][0]
                        ["volumeInfo"]["authors"]
                        .Select(a => a.ToString()));

                    return
                        $"Title: {title}" +
                        Environment.NewLine +
                        $"Authors: {authors}";
                }
            }
            catch (HttpRequestException)
            {
                return
                    "Error connecting to API.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // FORM LOAD
        private async void Form1_Load(
            object sender,
            EventArgs e)
        {
            await LoadBooksAsync();
        }
        

        // API FETCH BUTTON
        private async void btnFetchAPIBook_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string isbn =
                    txtISBN.Text;

                string result =
                    await GetBookInfoFromAPIAsync(isbn);

                txtBookDetails.Text =
                    result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }


        // ADD BUTTON
        private async void btnAddBook_Click(
            object sender,
            EventArgs e)
        {
            await AddAuthorWithBookAsync(
                txtAuthorName.Text,
                txtBookTitle.Text);

            await LoadBooksAsync();

            MessageBox.Show(
                "Book added successfully!");
        }

        // SHOW BOOKS
        private async void btnShowBooks_Click(
            object sender,
            EventArgs e)
        {
            await LoadBooksAsync();
        }

        // UPDATE BUTTON
        private async void btnUpdateBook_Click(
            object sender,
            EventArgs e)
        {
            int id =
                int.Parse(txtBookID.Text);

            await UpdateBookAndAuthorAsync(
                id,
                txtBookTitle.Text,
                txtAuthorName.Text);

            await LoadBooksAsync();

            MessageBox.Show(
                "Book updated successfully!");
        }

        // DELETE BUTTON
        private async void btnDeleteBook_Click(
            object sender,
            EventArgs e)
        {
            int id =
                int.Parse(txtBookID.Text);

            await DeleteBookAsync(id);

            await LoadBooksAsync();

            MessageBox.Show(
                "Book deleted successfully!");
        }

        // SEARCH BUTTON
        private async void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            listBoxBooks.DataSource = null;

            listBoxBooks.DataSource =
                await SearchBooksAsync(
                    txtSearch.Text);
        }

        // FETCH BOOKS
        private async void btnFetchBooks_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                progressBar1.Value = 0;

                await Task.Delay(300);

                progressBar1.Value = 30;

                var books =
                    await GetBooksAsync();

                progressBar1.Value = 70;

                await Task.Delay(300);

                listBoxBooks.DataSource = null;

                listBoxBooks.DataSource = books;

                listBoxBooks.ClearSelected();

                progressBar1.Value = 100;

                MessageBox.Show(
                    $"Books loaded: {books.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // NEXT PAGE
        private async void btnNextPage_Click(
            object sender,
            EventArgs e)
        {
            currentPage++;

            await LoadBooksAsync();
        }

        // PREVIOUS PAGE
        private async void btnPreviousPage_Click(
            object sender,
            EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;

                await LoadBooksAsync();
            }
        }

        // EXPORT BUTTON
        private async void btnExportBooks_Click(
            object sender,
            EventArgs e)
        {
            SaveFileDialog saveFileDialog =
                new SaveFileDialog();

            saveFileDialog.Filter =
                "Text Files (*.txt)|*.txt";

            if (saveFileDialog.ShowDialog()
                == DialogResult.OK)
            {
                await ExportBooksAsync(
                    saveFileDialog.FileName);

                MessageBox.Show(
                    "Books exported successfully!");
            }
        }

        // LISTBOX CLICK
        private void listBoxBooks_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (listBoxBooks.SelectedItem != null)
            {
                BookDisplay selectedBook =
                    (BookDisplay)
                    listBoxBooks.SelectedItem;

                txtBookID.Text =
                    selectedBook.BookID.ToString();

                txtBookTitle.Text =
                    selectedBook.Title;

                txtAuthorName.Text =
                    selectedBook.AuthorName;
            }
        }

        // API FETCH BUTTON
        private async void btnFetchBook_Click(
            object sender,
            EventArgs e)
        {
            string isbn =
                txtISBN.Text;

            string result =
                await GetBookInfoFromAPIAsync(isbn);

            txtBookDetails.Text =
                result;
        }
    }
}