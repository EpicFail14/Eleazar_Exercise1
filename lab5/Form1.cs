using Microsoft.EntityFrameworkCore;

namespace lab5
{
    public partial class Form1 : Form
    {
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

        public void AddAuthorWithBook(string authorName, string bookTitle)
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

                context.SaveChanges();
            }
        }
        public List<BookDisplay> GetBooksWithAuthors()
        {
            using(var context = new BookstoreContext())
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
        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                    .Include(b => b.Author)
                    .FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    book.Title = newTitle;

                    book.Author.Name = newAuthorName;

                    context.SaveChanges();
                }
            }
        }
        public void DeleteBook(int bookId)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                    .FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    context.Books.Remove(book);

                    context.SaveChanges();
                }
            }
        }
        public List<string> SearchBooksByAuthor(string authorName)
        {
            using (var context = new BookstoreContext())
            {
                var books = context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Author.Name == authorName)
                    .Select(b => b.Title + " - " + b.Author.Name)
                    .ToList();

                return books;
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddAuthorWithBook(txtAuthorName.Text, txtBookTitle.Text);

            LoadBooks();

            MessageBox.Show("Book added successfully!");
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();

            listBoxBooks.DataSource = books;
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);

            UpdateBookAndAuthor(
                bookId,
                txtBookTitle.Text,
                txtAuthorName.Text
            );

            MessageBox.Show("Updated Successfully!");
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);

            DeleteBook(bookId);

            MessageBox.Show("Book Deleted!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var books = SearchBooksByAuthor(txtAuthorName.Text);

            listBoxBooks.DataSource = books;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }
        private void listBoxBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedItem != null)
            {
                BookDisplay selectedBook =
                    (BookDisplay)listBoxBooks.SelectedItem;

                txtBookID.Text = selectedBook.BookID.ToString();
                txtBookTitle.Text = selectedBook.Title;
                txtAuthorName.Text = selectedBook.AuthorName;
            }
        }
    }
}
