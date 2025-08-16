using NUnit.Framework;
using tdd_oop_inheritance.CSharp.Main;

namespace tdd_oop_inheritance.CSharp.Test
{
    public class LibraryTest
    {
        [Test]
        public void shouldAddAndCheckOutBook()
        {
            Library library = new Library();
            var author = new Author("John Smith", "john@example.com", "www.johnsmith.com");
            Book book = new Book("Test Book", author);
            library.addToStock(book);

            Assert.AreEqual("item has been checked out", library.checkOutItem("Test Book"));
            Assert.AreEqual("item is currently on loan", library.checkOutItem("Test Book"));
        }

        [Test]
        public void shouldAddAndCheckInArticle()
        {
            Library library = new Library();
            var author = new Author("John Smith", "john@example.com", "www.johnsmith.com");
            Article article = new Article("Test Article", author);
            library.addToStock(article);
            library.checkOutItem("Test Article");

            Assert.AreEqual("item has been checked in", library.checkInItem("Test Article"));
            Assert.AreEqual("item has been checked out", library.checkOutItem("Test Article"));
        }

        [Test]
        public void shouldHandleNewspaperLoan()
        {
            Library library = new Library();
            Newspaper newspaper = new Newspaper("Test Newspaper");
            library.addToStock(newspaper);

            Assert.AreEqual("newspapers are not available for loan", library.checkOutItem("Test Newspaper"));
            Assert.AreEqual("newspapers are not available for loan", library.checkInItem("Test Newspaper"));
        }
    }
}