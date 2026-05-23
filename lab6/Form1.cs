using lab6;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace lab6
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
            listBoxBooks.DataSource = await GetBooksAsync();
        }
        public async Task AddAuthorWithBookAsync(
            string authorName,
            string bookTitle)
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
        public async Task UpdateBookAndAuthorAsync(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = await context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.BookID == bookId);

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
                    .FirstOrDefaultAsync(b => b.BookID == bookId);

                if (book != null)
                {
                    context.Books.Remove(book);

                    await context.SaveChangesAsync();
                }
            }
        }
        public async Task<List<BookDisplay>> SearchBooksAsync(string title)
        {
            using (var context = new BookstoreContext())
            {
                var books = await context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(title))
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
       
       
        public async void btnAddBook_Click(object sender, EventArgs e)
        {
            await AddAuthorWithBookAsync(
                txtAuthorName.Text,
                txtBookTitle.Text);

            await LoadBooksAsync();

            MessageBox.Show("Book added successfully!");
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();

            listBoxBooks.DataSource = books;
        }

        public async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookID.Text);

            await UpdateBookAndAuthorAsync(
                id,
                txtBookTitle.Text,
                txtAuthorName.Text
            );

            LoadBooks();

            MessageBox.Show("Book updated successfully!");
        }

        private async void btnDeleteBook_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookID.Text);

            await DeleteBookAsync(id);

            LoadBooks();

            MessageBox.Show("Book deleted successfully!");
        }

        public async void btnSearch_Click(object sender, EventArgs e)
        {
            listBoxBooks.DataSource = null;

            listBoxBooks.DataSource =
                await SearchBooksAsync(txtSearch.Text);
        }

        public async void Form1_Load(object sender, EventArgs e)
        {
            await LoadBooksAsync();
        }

        private void InitializeComponent()
        {
            btnSearch = new Button();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnShowBooks = new Button();
            btnAddBook = new Button();
            listBoxBooks = new ListBox();
            txtBookID = new TextBox();
            label3 = new Label();
            txtBookTitle = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtAuthorName = new TextBox();
            progressBar1 = new ProgressBar();
            btnFetchBooks = new Button();
            txtSearch = new TextBox();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(935, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(215, 40);
            btnSearch.TabIndex = 23;
            btnSearch.Text = "Search Book";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(62, 527);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(215, 40);
            btnDeleteBook.TabIndex = 22;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(62, 451);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(215, 40);
            btnUpdateBook.TabIndex = 21;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(62, 373);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(215, 40);
            btnShowBooks.TabIndex = 20;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(62, 297);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(215, 40);
            btnAddBook.TabIndex = 19;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(375, 81);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(775, 469);
            listBoxBooks.TabIndex = 18;
            listBoxBooks.SelectedIndexChanged += listBoxBooks_SelectedIndexChanged;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(12, 240);
            txtBookID.Name = "txtBookID";
            txtBookID.PlaceholderText = "Enter Book ID...";
            txtBookID.Size = new Size(337, 38);
            txtBookID.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 206);
            label3.Name = "label3";
            label3.Size = new Size(92, 31);
            label3.TabIndex = 16;
            label3.Text = "Book ID";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(12, 151);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Enter Book Title...";
            txtBookTitle.Size = new Size(337, 38);
            txtBookTitle.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 117);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 14;
            label2.Text = "Book Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(151, 31);
            label1.TabIndex = 13;
            label1.Text = "Author Name";
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 60);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Enter Author Name...";
            txtAuthorName.Size = new Size(337, 38);
            txtAuthorName.TabIndex = 12;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(375, 568);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(775, 75);
            progressBar1.TabIndex = 24;
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(62, 603);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(215, 40);
            btnFetchBooks.TabIndex = 25;
            btnFetchBooks.Text = "Fetch Books";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(375, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Book Title...";
            txtSearch.Size = new Size(550, 38);
            txtSearch.TabIndex = 26;
            // 
            // Form1
            // 
            ClientSize = new Size(1176, 671);
            Controls.Add(txtSearch);
            Controls.Add(btnFetchBooks);
            Controls.Add(progressBar1);
            Controls.Add(btnSearch);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnShowBooks);
            Controls.Add(btnAddBook);
            Controls.Add(listBoxBooks);
            Controls.Add(txtBookID);
            Controls.Add(label3);
            Controls.Add(txtBookTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthorName);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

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
        private Button btnSearch;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private Button btnShowBooks;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private TextBox txtBookID;
        private Label label3;
        private TextBox txtBookTitle;
        private Label label2;
        private Label label1;
        private ProgressBar progressBar1;
        private Button btnFetchBooks;
        private TextBox txtSearch;
        private TextBox txtAuthorName;

        public async void btnFetchBooks_Click(object sender, EventArgs e)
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
    }
}
