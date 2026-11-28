
using Blazor_Lab_Starter_Code.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blazor_Lab_Starter_Code.Tests
{
    [TestClass]
    public class LibraryServiceTests
    {
        private readonly string testDirectory;
        private readonly LibraryService service;

        public LibraryServiceTests()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString()
            );

            Directory.CreateDirectory(
                Path.Combine(testDirectory, "Data")
            );

            var builder = WebApplication.CreateBuilder(
                new WebApplicationOptions
                {
                    ContentRootPath = testDirectory
                }
            );

            service = new LibraryService(builder.Environment);
        }

        // BOOK TESTS
        [TestMethod]
        public void AddBook_AddsBookToLibrary()
        {
            // Arrange
            string title = "The Hobbit";
            string author = "J.R.R. Tolkien";
            string isbn = "123456789";

            // Act
            service.AddBook(title, author, isbn);

            // Assert
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual(title, service.Books[0].Title);
            Assert.AreEqual(author, service.Books[0].Author);
            Assert.AreEqual(isbn, service.Books[0].ISBN);
            Assert.AreEqual(1, service.Books[0].Id);
        }

        [TestMethod]
        public void EditBook_UpdatesExistingBook()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            // Act
            bool result = service.EditBook(
                1,
                "The Lord of the Rings",
                "J.R.R. Tolkien",
                "987654321"
            );

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual("The Lord of the Rings", service.Books[0].Title);
            Assert.AreEqual("J.R.R. Tolkien", service.Books[0].Author);
            Assert.AreEqual("987654321", service.Books[0].ISBN);
        }

        [TestMethod]
        public void EditBook_ReturnsFalseForInvalidId()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            // Act
            bool result = service.EditBook(
                999,
                "Updated Title",
                "Updated Author",
                "987654321"
            );

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual("The Hobbit", service.Books[0].Title);
        }

        [TestMethod]
        public void DeleteBook_RemovesExistingBook()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            // Act
            bool result = service.DeleteBook(1);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(0, service.Books.Count);
        }

        [TestMethod]
        public void DeleteBook_ReturnsFalseForInvalidId()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            // Act
            bool result = service.DeleteBook(999);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Books.Count);
        }

        [TestMethod]
        public void ReadBooks_LoadsBooksFromCsv()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            // Act
            service.ReadBooks();

            // Assert
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual("The Hobbit", service.Books[0].Title);
        }

        // USER TESTS
        [TestMethod]
        public void AddUser_AddsUserToLibrary()
        {
            // Arrange
            string name = "John Smith";
            string email = "john@example.com";

            // Act
            service.AddUser(name, email);

            // Assert
            Assert.AreEqual(1, service.Users.Count);
            Assert.AreEqual(name, service.Users[0].Name);
            Assert.AreEqual(email, service.Users[0].Email);
            Assert.AreEqual(1, service.Users[0].Id);
        }

        [TestMethod]
        public void EditUser_UpdatesExistingUser()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool result = service.EditUser(
                1,
                "Jane Smith",
                "jane@example.com"
            );

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, service.Users.Count);
            Assert.AreEqual("Jane Smith", service.Users[0].Name);
            Assert.AreEqual("jane@example.com", service.Users[0].Email);
        }

        [TestMethod]
        public void EditUser_ReturnsFalseForInvalidId()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool result = service.EditUser(
                999,
                "Jane Smith",
                "jane@example.com"
            );

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Users.Count);
            Assert.AreEqual("John Smith", service.Users[0].Name);
        }

        [TestMethod]
        public void DeleteUser_RemovesExistingUser()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool result = service.DeleteUser(1);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(0, service.Users.Count);
        }

        [TestMethod]
        public void DeleteUser_ReturnsFalseForInvalidId()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool result = service.DeleteUser(999);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Users.Count);
        }

        [TestMethod]
        public void ReadUsers_LoadsUsersFromCsv()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            // Act
            service.ReadUsers();

            // Assert
            Assert.AreEqual(1, service.Users.Count);
            Assert.AreEqual("John Smith", service.Users[0].Name);
        }

        [TestMethod]
        public void DeleteUser_ReturnsFalseWhenUserHasBorrowedBooks()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");
            service.BorrowBook(1, 1);

            // Act
            bool result = service.DeleteUser(1);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Users.Count);
        }

        // BORROW BOOK TESTS
        [TestMethod]
        public void BorrowBook_MovesBookToUser()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool result = service.BorrowBook(1, 1);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(0, service.Books.Count);
            Assert.AreEqual(1, service.GetBorrowedBooks(service.Users[0]).Count);
            Assert.AreEqual(
                "The Hobbit",
                service.GetBorrowedBooks(service.Users[0])[0].Title
            );
        }

        [TestMethod]
        public void BorrowBook_ReturnsFalseForInvalidIds()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");

            // Act
            bool invalidBookResult = service.BorrowBook(999, 1);
            bool invalidUserResult = service.BorrowBook(1, 999);

            // Assert
            Assert.IsFalse(invalidBookResult);
            Assert.IsFalse(invalidUserResult);
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual(0, service.GetBorrowedBooks(service.Users[0]).Count);
        }

        [TestMethod]
        public void BorrowBook_ReturnsFalseWhenBookIsAlreadyBorrowed()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");
            service.AddUser("Jane Smith", "jane@example.com");

            service.BorrowBook(1, 1);

            // Act
            bool result = service.BorrowBook(1, 2);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.GetBorrowedBooks(service.Users[0]).Count);
            Assert.AreEqual(0, service.GetBorrowedBooks(service.Users[1]).Count);
        }

        // RETURN BOOK TESTS
        [TestMethod]
        public void ReturnBook_ReturnsBookToLibrary()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");

            service.BorrowBook(1, 1);

            var borrowedBook =
                service.GetBorrowedBooks(service.Users[0])[0];

            // Act
            bool result = service.ReturnBook(1, borrowedBook);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual(0, service.GetBorrowedBooks(service.Users[0]).Count);
            Assert.AreEqual("The Hobbit", service.Books[0].Title);
        }

        [TestMethod]
        public void ReturnBook_ReturnsFalseForUnborrowedBook()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");

            var book = service.Books[0];

            // Act
            bool result = service.ReturnBook(1, book);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1, service.Books.Count);
            Assert.AreEqual(0, service.GetBorrowedBooks(service.Users[0]).Count);
        }

        [TestMethod]
        public void ReturnBook_ReturnsFalseForInvalidUserId()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");
            service.AddUser("John Smith", "john@example.com");

            service.BorrowBook(1, 1);

            var borrowedBook =
                service.GetBorrowedBooks(service.Users[0])[0];

            // Act
            bool result = service.ReturnBook(999, borrowedBook);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(0, service.Books.Count);
            Assert.AreEqual(1, service.GetBorrowedBooks(service.Users[0]).Count);
        }

        // PERSISTENCE TESTS
        [TestMethod]
        public void AddBook_SavesBookToCsv()
        {
            // Arrange
            service.AddBook("The Hobbit", "J.R.R. Tolkien", "123456789");

            var builder = WebApplication.CreateBuilder(
                new WebApplicationOptions
                {
                    ContentRootPath = testDirectory
                }
            );

            var newService = new LibraryService(builder.Environment);

            // Act
            var books = newService.Books;

            // Assert
            Assert.AreEqual(1, books.Count);
            Assert.AreEqual("The Hobbit", books[0].Title);
        }

        [TestMethod]
        public void AddUser_SavesUserToCsv()
        {
            // Arrange
            service.AddUser("John Smith", "john@example.com");

            var builder = WebApplication.CreateBuilder(
                new WebApplicationOptions
                {
                    ContentRootPath = testDirectory
                }
            );

            var newService = new LibraryService(builder.Environment);

            // Act
            var users = newService.Users;

            // Assert
            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("John Smith", users[0].Name);
        }

        [TestMethod]
        public void IntentionalFailure_Test()
        {
            Assert.AreEqual(1, 2);
        }

        // CLEANUP
        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
            {
                Directory.Delete(testDirectory, true);
            }
        }
    }
}
