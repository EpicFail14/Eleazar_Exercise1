namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }

            public virtual string GetInfo()
            {
                return $"{Title} by {Author}";
            }
        }
        public class Magazine : Book
        {
            public int IssueNumber { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - Issue #{IssueNumber}";
            }
        }
        public class Ebook : Book
        {
            public double FileSizeMB { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - {FileSizeMB} MB Ebook";
            }
        }
        public class Textbook : Book
        {
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"{Title} by {Author} - Subject: {Subject}";
            }
        }
        public class AudioBook : Book
        {
            public string Duration { get; set; }
            public string Narrator { get; set; }

            public override string GetInfo()
            {
                return $"{Title} by {Author} - Duration: {Duration} - Narrator: {Narrator}";
            }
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
                    IssueNumber = 45
                },

                new Ebook
                {
                    Title = "Learn OOP",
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
}
