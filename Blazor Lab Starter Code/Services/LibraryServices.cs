
using Blazor_Lab_Starter_Code.Models;
using Microsoft.VisualBasic.FileIO;

namespace Blazor_Lab_Starter_Code.Services
{
    public class LibraryService
    {
        private readonly string booksFile;
        private readonly string usersFile;

        private List<Book> books = new();
        private List<User> users = new();

        private Dictionary<User, List<Book>> borrowedBooks = new();

        public IReadOnlyList<Book> Books => books;
        public IReadOnlyList<User> Users => users;

        public LibraryService(IWebHostEnvironment environment)
        {
            string dataFolder = Path.Combine(environment.ContentRootPath, "Data");

            booksFile = Path.Combine(dataFolder, "Books.csv");
            usersFile = Path.Combine(dataFolder, "Users.csv");

            ReadBooks();
            ReadUsers();
        }

        // READ BOOKS FROM CSV
        public void ReadBooks()
        {
            books.Clear();

            if (!File.Exists(booksFile))
                return;

            using var parser = new TextFieldParser(booksFile);
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            while (!parser.EndOfData)
            {
                string[]? fields = parser.ReadFields();

                if (fields != null && fields.Length >= 4 &&
                    int.TryParse(fields[0], out int id))
                {
                    books.Add(new Book
                    {
                        Id = id,
                        Title = fields[1],
                        Author = fields[2],
                        ISBN = fields[3]
                    });
                }
            }
        }

        // READ USERS FROM CSV
        public void ReadUsers()
        {
            users.Clear();

            if (!File.Exists(usersFile))
                return;

            using var parser = new TextFieldParser(usersFile);
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            while (!parser.EndOfData)
            {
                string[]? fields = parser.ReadFields();

                if (fields != null && fields.Length >= 3 &&
                    int.TryParse(fields[0], out int id))
                {
                    users.Add(new User
                    {
                        Id = id,
                        Name = fields[1],
                        Email = fields[2]
                    });
                }
            }
        }

        // SAVE BOOKS TO CSV
        private void SaveBooks()
        {
            File.WriteAllLines(booksFile, books.Select(b =>
                $"{b.Id},{EscapeCsv(b.Title)},{EscapeCsv(b.Author)},{EscapeCsv(b.ISBN)}"));
        }

        // SAVE USERS TO CSV
        private void SaveUsers()
        {
            File.WriteAllLines(usersFile, users.Select(u =>
                $"{u.Id},{EscapeCsv(u.Name)},{EscapeCsv(u.Email)}"));
        }

        // HANDLE CSV SPECIAL CHARACTERS
        private string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') ||
                value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        // ADD BOOK
        public void AddBook(string title, string author, string isbn)
        {
            int id = books.Any() ? books.Max(b => b.Id) + 1 : 1;

            books.Add(new Book
            {
                Id = id,
                Title = title,
                Author = author,
                ISBN = isbn
            });

            SaveBooks();
        }

        // EDIT BOOK
        public bool EditBook(int id, string title, string author, string isbn)
        {
            Book? book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return false;

            book.Title = title;
            book.Author = author;
            book.ISBN = isbn;

            SaveBooks();
            return true;
        }

        // DELETE BOOK
        public bool DeleteBook(int id)
        {
            Book? book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return false;

            books.Remove(book);
            SaveBooks();
            return true;
        }

        // ADD USER
        public void AddUser(string name, string email)
        {
            int id = users.Any() ? users.Max(u => u.Id) + 1 : 1;

            users.Add(new User
            {
                Id = id,
                Name = name,
                Email = email
            });

            SaveUsers();
        }

        // EDIT USER
        public bool EditUser(int id, string name, string email)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return false;

            user.Name = name;
            user.Email = email;

            SaveUsers();
            return true;
        }

        // DELETE USER
        public bool DeleteUser(int id)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return false;

            if (borrowedBooks.ContainsKey(user) &&
                borrowedBooks[user].Count > 0)
                return false;

            borrowedBooks.Remove(user);
            users.Remove(user);

            SaveUsers();
            return true;
        }

        // BORROW BOOK
        // BORROW BOOK
        public bool BorrowBook(int bookId, int userId)
        {
            Book? book = books.FirstOrDefault(b => b.Id == bookId);
            User? user = users.FirstOrDefault(u => u.Id == userId);

            if (book == null || user == null)
                return false;

            if (!borrowedBooks.ContainsKey(user))
                borrowedBooks[user] = new List<Book>();

            borrowedBooks[user].Add(book);
            books.Remove(book);

            return true;
        }

        // RETURN BOOK
        // RETURN BOOK
        public bool ReturnBook(int userId, Book book)
        {
            User? user = users.FirstOrDefault(u => u.Id == userId);

            if (user == null || !borrowedBooks.ContainsKey(user))
                return false;

            if (!borrowedBooks[user].Remove(book))
                return false;

            books.Add(book);

            return true;
        }

        // GET BORROWED BOOKS FOR A USER
        public IReadOnlyList<Book> GetBorrowedBooks(User user)
        {
            if (borrowedBooks.TryGetValue(user, out var borrowed))
                return borrowed;

            return Array.Empty<Book>();
        }

        // LIST ALL BORROWED BOOKS
        public IReadOnlyDictionary<User, List<Book>> BorrowedBooks
            => borrowedBooks;
    }
}
