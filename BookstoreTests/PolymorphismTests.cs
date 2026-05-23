using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab3;

namespace BookstoreTests
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestBookCreation()
        {
            Book book = new Book
            {
                Title = "C# Programming",
                Author = "John Smith"
            };

            Assert.AreEqual("C# Programming", book.Title);
            Assert.AreEqual("John Smith", book.Author);
        }

        [TestMethod]
        public void TestMagazineCreation()
        {
            Magazine magazine = new Magazine
            {
                Title = "Tech Weekly",
                Author = "Jane Doe",
                IssueNumber = 12
            };

            Assert.AreEqual("Tech Weekly", magazine.Title);
            Assert.AreEqual(12, magazine.IssueNumber);
        }

        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            Book[] books =
            {
                new Book
                {
                    Title = "Generic Book",
                    Author = "John Smith"
                },

                new Magazine
                {
                    Title = "Tech Weekly",
                    Author = "Jane Doe",
                    IssueNumber = 12
                },

                new Ebook
                {
                    Title = "Learn C#",
                    Author = "Mark Jones",
                    FileSizeMB = 5
                }
            };

            Assert.AreEqual(
                "Generic Book by John Smith",
                books[0].GetInfo());

            Assert.AreEqual(
                "Tech Weekly by Jane Doe - Issue #12",
                books[1].GetInfo());

            Assert.AreEqual(
                "Learn C# by Mark Jones - 5 MB Ebook",
                books[2].GetInfo());
        }
        [TestMethod]
        public void TestInvalidMagazineCreation()
        {
            try
            {
                Magazine magazine = new Magazine
                {
                    Title = "Invalid",
                    Author = "Jane Doe",
                    IssueNumber = -1
                };

                Assert.Fail("Expected exception was not thrown.");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void TestBookWithEmptyTitle()
        {
            Book book = new Book
            {
                Title = "",
                Author = "John Smith"
            };

            Assert.AreEqual("", book.Title);
        }

        [TestMethod]
        public void TestNegativeIssueNumber()
        {
            try
            {
                Magazine magazine = new Magazine
                {
                    Title = "Invalid Magazine",
                    Author = "Jane Doe",
                    IssueNumber = -5
                };

                Assert.Fail("Expected exception was not thrown.");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void TestInvalidTextbookSubject()
        {
            try
            {
                Textbook textbook = new Textbook
                {
                    Title = "Math Book",
                    Author = "Albert Cruz",
                    Subject = ""
                };

                Assert.Fail("Expected exception was not thrown.");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }
    }
}