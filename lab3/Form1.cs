namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            Book[] books =
            {
                new Book
                {
                    Title = "C# Basics",
                    Author = "John Doe"
                },

                new Magazine
                {
                    Title = "Tech Weekly",
                    Author = "Jane Smith",
                    IssueNumber = 45
                },

                new Ebook
                {
                    Title = "Learn OOP",
                    Author = "Mike Ross",
                    FileSizeMB = 15.5
                },

                new Textbook
                {
                    Title = "Mathematics Fundamentals",
                    Author = "Albert Cruz",
                    Subject = "Mathematics"
                },

                new AudioBook
                {
                    Title = "English Speaking Guide",
                    Author = "Sarah Lee",
                    Duration = "2 Hours",
                    Narrator = "David Miller"
                }
            };

            foreach (Book book in books)
            {
                listBox1.Items.Add(book.GetInfo());
            }
        }
    }

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";

        public virtual string GetInfo()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        private int issueNumber;

        public int IssueNumber
        {
            get { return issueNumber; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Issue number cannot be negative.");

                issueNumber = value;
            }
        }

        public override string GetInfo()
        {
            return $"{Title} by {Author} - Issue #{IssueNumber}";
        }
    }

    public class Ebook : Book
    {
        public double FileSizeMB { get; set; }

        public override string GetInfo()
        {
            return $"{Title} by {Author} - {FileSizeMB} MB Ebook";
        }
    }

    public class Textbook : Book
    {
        private string subject = "";

        public string Subject
        {
            get { return subject; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Subject cannot be empty.");

                subject = value;
            }
        }
    }

    public class AudioBook : Book
    {
        public string Duration { get; set; } = "";
        public string Narrator { get; set; } = "";

        public override string GetInfo()
        {
            return $"{Title} by {Author} - Duration: {Duration} - Narrator: {Narrator}";
        }
    }
}