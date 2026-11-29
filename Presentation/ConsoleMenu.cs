using Library.Domain.Entities;
using Library.Services.Interfaces;

namespace Library.Presentation;

public class ConsoleMenu
{
    private readonly IBookService _bookService;

    public ConsoleMenu(IBookService bookService)
    {
        _bookService = bookService;
    }

    private bool _isRunning = true;

    public void Run()
    {
        _isRunning = true;

        while (_isRunning)
        {
            DisplayMenu();
            string? option = Console.ReadLine();
            Console.WriteLine();

            ProcessOption(option);

            if (_isRunning)
            {
                Console.WriteLine("\nPress any key to return to the main menu...");
                if (Console.IsInputRedirected)
                {
                    Console.ReadLine();
                }
                else
                {
                    Console.ReadKey();
                }

                if (!Console.IsOutputRedirected && !Console.IsInputRedirected)
                {
                    try { Console.Clear(); } catch { }
                }
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       LIBRARY MANAGEMENT SYSTEM        ");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Register New Book");
        Console.WriteLine("2. List All Books");
        Console.WriteLine("3. Search Book by Title");
        Console.WriteLine("4. Search Book by ISBN");
        Console.WriteLine("5. Search Book by Author");
        Console.WriteLine("6. Search Book by Publisher");
        Console.WriteLine("7. Delete Book");
        Console.WriteLine("8. Bulk Load Books from JSON");
        Console.WriteLine("9. Update Book by Id");
        Console.WriteLine("0. Exit");
        Console.WriteLine("========================================");
        Console.Write("Select an option: ");
    }

    private void ProcessOption(string? option)
    {
        switch (option)
        {
            case "1":
                ExecuteAddBook();
                break;
            case "2":
                ExecuteListBooks();
                break;
            case "3":
                ExecuteSearchByTitle();
                break;
            case "4":
                ExecuteSearchByIsbn();
                break;
            case "5":
                ExecuteSearchByAuthor();
                break;
            case "6":
                ExecuteSearchByPublisher();
                break;
            case "7":
                ExecuteDeleteBook();
                break;
            case "8":
                ExecuteBulkLoad();
                break;
            case "9":
                ExecuteUpdateBook();
                break;
            case "0":
                Console.WriteLine("Exiting Library Management System. Goodbye!");
                _isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid option!");
                break;
        }
    }

    private void ExecuteAddBook()
    {
        Console.WriteLine("--- Register New Book ---");
        try
        {
            Console.Write("Title: ");
            string title = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Author(s) (comma separated): ");
            string authorsInput = Console.ReadLine()?.Trim() ?? string.Empty;
            var authors = authorsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                      .Select(a => new Author { Name = a })
                                      .ToList();

            Console.Write("Publisher: ");
            string publisherInput = Console.ReadLine()?.Trim() ?? string.Empty;
            var publisher = new Publisher { Name = publisherInput };

            Console.Write("Genre(s) (comma separated): ");
            string genresInput = Console.ReadLine()?.Trim() ?? string.Empty;
            List<Genre> genres = genresInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                    .Select(g => new Genre { Name = g })
                                    .ToList();

            Console.Write("Publish Date (yyyy-MM-dd or Year): ");
            string dateInput = Console.ReadLine()?.Trim() ?? string.Empty;
            DateOnly publishDate = DateOnly.MinValue;
            if (DateOnly.TryParse(dateInput, out var parsedDate))
            {
                publishDate = parsedDate;
            }
            else if (int.TryParse(dateInput, out int year) && year > 0)
            {
                publishDate = new DateOnly(year, 1, 1);
            }

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Total Pages: ");
            int.TryParse(Console.ReadLine()?.Trim(), out int totalPages);

            Console.Write("Rating (0.0 to 5.0): ");
            double.TryParse(Console.ReadLine()?.Trim(), out double rating);

            var book = new Book
            {
                Title = title,
                Authors = authors,
                Publisher = publisher,
                Genres = genres,
                PublishDate = publishDate,
                Isbn = isbn,
                TotalPages = totalPages,
                Rating = rating
            };

            _bookService.AddBook(book);
            Console.WriteLine("\n[SUCCESS] Book registered successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Failed to register book: {ex.Message}");
        }
    }

    private void ExecuteListBooks()
    {
        Console.WriteLine("--- Book Collection ---");
        try
        {
            var books = _bookService.GetAllBooks().ToList();
            if (books.Count == 0)
            {
                Console.WriteLine("No books found in the collection.");
                return;
            }

            Console.WriteLine($"Found {books.Count} book(s):\n");
            DisplayBooks(books);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Failed to list books: {ex.Message}");
        }
    }

    private void ExecuteSearchByTitle()
    {
        Console.WriteLine("--- Search Book by Title ---");
        try
        {
            Console.Write("Enter title search term: ");
            string title = Console.ReadLine()?.Trim() ?? string.Empty;

            var books = _bookService.SearchBooksByTitle(title).ToList();
            if (books.Count == 0)
            {
                Console.WriteLine("No books found matching the title search.");
                return;
            }

            Console.WriteLine($"Found {books.Count} matching book(s):\n");
            DisplayBooks(books);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Search failed: {ex.Message}");
        }
    }

    private void ExecuteSearchByIsbn()
    {
        Console.WriteLine("--- Search Book by ISBN ---");
        try
        {
            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine()?.Trim() ?? string.Empty;

            var book = _bookService.GetBookByIsbn(isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found with the specified ISBN.");
                return;
            }

            Console.WriteLine("Book details:\n");
            DisplayBook(book);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Search failed: {ex.Message}");
        }
    }

    private void ExecuteSearchByAuthor()
    {
        Console.WriteLine("--- Search Book by Author ---");
        try
        {
            Console.Write("Enter author name search term: ");
            string author = Console.ReadLine()?.Trim() ?? string.Empty;

            var books = _bookService.SearchBooksByAuthor(author).ToList();
            if (books.Count == 0)
            {
                Console.WriteLine("No books found matching the author search.");
                return;
            }

            Console.WriteLine($"Found {books.Count} matching book(s):\n");
            DisplayBooks(books);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Search failed: {ex.Message}");
        }
    }

    private void ExecuteSearchByPublisher()
    {
        Console.WriteLine("--- Search Book by Publisher ---");
        try
        {
            Console.Write("Enter publisher name search term: ");
            string publisher = Console.ReadLine()?.Trim() ?? string.Empty;

            var books = _bookService.SearchBooksByPublisher(publisher).ToList();
            if (books.Count == 0)
            {
                Console.WriteLine("No books found matching the publisher search.");
                return;
            }

            Console.WriteLine($"Found {books.Count} matching book(s):\n");
            DisplayBooks(books);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Search failed: {ex.Message}");
        }
    }

    private void ExecuteDeleteBook()
    {
        Console.WriteLine("--- Delete Book ---");
        try
        {
            Console.Write("Enter ISBN of book to delete: ");
            string isbn = Console.ReadLine()?.Trim() ?? string.Empty;

            _bookService.DeleteBook(isbn);
            Console.WriteLine($"\n[SUCCESS] Book with ISBN '{isbn}' deleted successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Failed to delete book: {ex.Message}");
        }
    }

    private void ExecuteBulkLoad()
    {
        Console.WriteLine("--- Bulk Load Books from JSON ---");
        try
        {
            Console.Write("Enter file path [Default: books_dump.json]: ");
            string inputPath = Console.ReadLine()?.Trim() ?? string.Empty;
            string filePath = string.IsNullOrWhiteSpace(inputPath) ? "books_dump.json" : inputPath;

            Console.WriteLine($"Loading books from '{filePath}'...");
            _bookService.LoadBooksFromJson(filePath);

            int count = _bookService.GetAllBooks().Count();
            Console.WriteLine($"\n[SUCCESS] Dataset loaded successfully! Total books in collection: {count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Failed to bulk load dataset: {ex.Message}");
        }
    }

    private void ExecuteUpdateBook()
    {
        Console.WriteLine("--- Update Book by Id ---");
        try
        {
            Console.Write("Enter Book ID (Guid): ");
            string idInput = Console.ReadLine()?.Trim() ?? string.Empty;

            if (!Guid.TryParse(idInput, out Guid id))
            {
                Console.WriteLine("\n[ERROR] Invalid Guid format.");
                return;
            }

            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                Console.WriteLine("\n[ERROR] Book not found with the specified ID.");
                return;
            }

            Console.WriteLine("\nCurrent Book Details:");
            DisplayBook(book);
            Console.WriteLine("\nEnter new values (or press Enter to keep current value):");

            Console.Write($"Title [{book.Title}]: ");
            string titleInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(titleInput)) book.Title = titleInput;

            string currentAuthors = string.Join(", ", book.Authors.Select(a => a.Name));
            Console.Write($"Author(s) [{currentAuthors}]: ");
            string authorsInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(authorsInput))
            {
                book.Authors = authorsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                           .Select(a => new Author { Name = a })
                                           .ToList();
            }

            string currentPublisher = book.Publisher?.Name ?? string.Empty;
            Console.Write($"Publisher [{currentPublisher}]: ");
            string publisherInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(publisherInput))
            {
                book.Publisher = new Publisher { Name = publisherInput };
            }

            string currentGenres = string.Join(", ", book.Genres.Select(g => g.Name));
            Console.Write($"Genre(s) [{currentGenres}]: ");
            string genresInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(genresInput))
            {
                book.Genres = genresInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                         .Select(g => new Genre { Name = g })
                                         .ToList();
            }

            Console.Write($"Publish Date [{book.PublishDate}]: ");
            string dateInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(dateInput))
            {
                if (DateOnly.TryParse(dateInput, out var parsedDate))
                {
                    book.PublishDate = parsedDate;
                }
                else if (int.TryParse(dateInput, out int year) && year > 0)
                {
                    book.PublishDate = new DateOnly(year, 1, 1);
                }
            }

            Console.Write($"ISBN [{book.Isbn}]: ");
            string isbnInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(isbnInput)) book.Isbn = isbnInput;

            Console.Write($"Total Pages [{book.TotalPages}]: ");
            string pagesInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(pagesInput) && int.TryParse(pagesInput, out int pages))
            {
                book.TotalPages = pages;
            }

            Console.Write($"Rating [{book.Rating}]: ");
            string ratingInput = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ratingInput) && double.TryParse(ratingInput, out double rating))
            {
                book.Rating = rating;
            }

            _bookService.UpdateBook(book);
            Console.WriteLine("\n[SUCCESS] Book updated successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Failed to update book: {ex.Message}");
        }
    }

    private static void DisplayBooks(IEnumerable<Book> books)
    {
        foreach (var book in books)
        {
            DisplayBook(book);
            Console.WriteLine(new string('-', 40));
        }
    }

    private static void DisplayBook(Book book)
    {
        string authors = book.Authors != null && book.Authors.Count > 0
            ? string.Join(", ", book.Authors.Select(a => a.Name))
            : "N/A";

        string genres = book.Genres != null && book.Genres.Count > 0
            ? string.Join(", ", book.Genres.Select(g => g.Name))
            : "N/A";

        string publisher = !string.IsNullOrWhiteSpace(book.Publisher?.Name)
            ? book.Publisher.Name
            : "N/A";

        Console.WriteLine($"{"ID:",-15} {book.Id}");
        Console.WriteLine($"{"Title:",-15} {book.Title}");
        Console.WriteLine($"{"Author(s):",-15} {authors}");
        Console.WriteLine($"{"Publisher:",-15} {publisher}");
        Console.WriteLine($"{"Genre(s):",-15} {genres}");
        Console.WriteLine($"{"Publish Date:",-15} {book.PublishDate}");
        Console.WriteLine($"{"ISBN:",-15} {book.Isbn}");
        Console.WriteLine($"{"Total Pages:",-15} {book.TotalPages}");
        Console.WriteLine($"{"Rating:",-15} {book.Rating:F2}");
    }
}
