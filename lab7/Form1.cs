using lab7;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace lab7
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

        private void LoadBooks()
        {
            listBoxBooks.DataSource = null;
            listBoxBooks.DataSource = GetBooksWithAuthors();
        }

        // LAB 7 PAGINATION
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

        public async Task<List<BookDisplay>> GetBooksAsync()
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

        private async Task LoadBooksAsync()
        {
            listBoxBooks.DataSource = null;
            listBoxBooks.DataSource =
                await GetBooksByPageAsync(currentPage);

            lblPageNumber.Text =
                $"Page {currentPage}";
        }

        // ADD BOOK WITH ERROR HANDLING
        public async Task AddAuthorWithBookAsync(
            string authorName,
            string bookTitle)
        {
            try
            {
                using (var context = new BookstoreContext())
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

        public async Task UpdateBookAndAuthorAsync(
            int bookId,
            string newTitle,
            string newAuthorName)
        {
            using (var context = new BookstoreContext())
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

        public async Task DeleteBookAsync(int bookId)
        {
            using (var context = new BookstoreContext())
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

        public async Task<List<BookDisplay>>
            SearchBooksAsync(string title)
        {
            using (var context = new BookstoreContext())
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

        public List<BookDisplay> GetBooksWithAuthors()
        {
            using (var context = new BookstoreContext())
            {
                var books = context.Books
                    .Include(b => b.Author)
                    .Select(b => new BookDisplay
                    {
                        BookID = b.BookID,
                        Title = b.Title,
                        AuthorName = b.Author.Name
                    })
                    .ToList();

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

        // ADD BOOK
        public async void btnAddBook_Click(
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

        // UPDATE
        public async void btnUpdateBook_Click(
            object sender,
            EventArgs e)
        {
            int id =
                int.Parse(txtBookID.Text);

            await UpdateBookAndAuthorAsync(
                id,
                txtBookTitle.Text,
                txtAuthorName.Text
            );

            await LoadBooksAsync();

            MessageBox.Show(
                "Book updated successfully!");
        }

        // DELETE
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

        // SEARCH
        public async void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            listBoxBooks.DataSource = null;

            listBoxBooks.DataSource =
                await SearchBooksAsync(
                    txtSearch.Text);
        }

        // FORM LOAD
        public async void Form1_Load(
            object sender,
            EventArgs e)
        {
            await LoadBooksAsync();
        }

        // FETCH BOOKS WITH PROGRESSBAR
        public async void btnFetchBooks_Click(
            object sender,
            EventArgs e)
        {
            progressBar1.Value = 0;

            progressBar1.Value = 30;

            await Task.Delay(300);

            var books = await GetBooksAsync();

            progressBar1.Value = 70;

            await Task.Delay(300);

            listBoxBooks.DataSource = books;

            progressBar1.Value = 100;

            MessageBox.Show("Books loaded!");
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

            saveFileDialog.Title =
                "Save Book List";

            if (saveFileDialog.ShowDialog()
                == DialogResult.OK)
            {
                string filePath =
                    saveFileDialog.FileName;

                await ExportBooksAsync(filePath);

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
    }
}