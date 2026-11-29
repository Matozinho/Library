using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Domain.Entities;
using Library.Domain.Interfaces;
using Library.Services.Interfaces;

namespace Library.Services;

public class BookService : IBookService
{
  private readonly IBookRepository _repository;

  public BookService(IBookRepository repository)
  {
    _repository = repository;
  }

  public void AddBook(Book book)
  {
    ArgumentNullException.ThrowIfNull(book);

    if (string.IsNullOrWhiteSpace(book.Title))
      throw new ArgumentException("Book title cannot be empty.", nameof(book));

    if (book.Authors == null || !book.Authors.Any(a => !string.IsNullOrWhiteSpace(a.Name)))
      throw new ArgumentException("Book must have at least one valid author.", nameof(book));

    if (string.IsNullOrWhiteSpace(book.Isbn))
      throw new ArgumentException("Book ISBN cannot be empty.", nameof(book));

    var existingBook = _repository.GetByIsbn(book.Isbn);
    if (existingBook != null)
      throw new InvalidOperationException($"A book with ISBN '{book.Isbn}' already exists.");

    if (book.Id == Guid.Empty)
    {
      book.Id = Guid.NewGuid();
    }

    _repository.Add(book);
  }

  public void LoadBooksFromJson(string filePath)
  {
    if (!File.Exists(filePath))
      throw new FileNotFoundException($"The specified dataset file was not found: {filePath}");

    string jsonContent = File.ReadAllText(filePath);
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    var rawBooks = JsonSerializer.Deserialize<List<BookJsonDto>>(jsonContent, options);

    if (rawBooks == null || rawBooks.Count == 0) return;

    var incomingIsbns = rawBooks
        .Where(b => !string.IsNullOrWhiteSpace(b.Isbn))
        .Select(b => b.Isbn.Trim())
        .ToList();

    var isbnsInDatabase = _repository.GetExistingIsbns(incomingIsbns);
    var seenIsbnsInFile = new HashSet<string>();

    // Dicionários para garantir que cada Autor, Gênero e Editora seja instanciado apenas uma vez
    var authorsCache = new Dictionary<string, Author>();
    var genresCache = new Dictionary<string, Genre>();
    var publishersCache = new Dictionary<string, Publisher>();

    var books = new List<Book>();

    foreach (var dto in rawBooks)
    {
      var isbn = dto.Isbn?.Trim();

      if (string.IsNullOrEmpty(isbn)) continue;

      if (!seenIsbnsInFile.Add(isbn))
      {
        Console.WriteLine($"[DUPLICADO NO ARQUIVO] ISBN: {isbn} (Livro: {dto.Title})");
        continue;
      }
      if (isbnsInDatabase.Contains(isbn))
      {
        Console.WriteLine($"[JÁ EXISTE NO BANCO] ISBN: {isbn} (Livro: {dto.Title})");
        continue;
      }

      // Resolve Publisher
      var pubName = dto.Publisher ?? string.Empty;
      if (!publishersCache.TryGetValue(pubName, out var publisher))
      {
        publisher = new Publisher { Name = pubName };
        publishersCache[pubName] = publisher;
      }

      // Resolve Authors
      var authorsList = new List<Author>();
      var rawAuthors = dto.Authors?.Count > 0
          ? dto.Authors
          : (!string.IsNullOrWhiteSpace(dto.Author) ? dto.Author.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList() : new List<string>());

      foreach (var authorName in rawAuthors)
      {
        if (!authorsCache.TryGetValue(authorName, out var author))
        {
          author = new Author { Name = authorName };
          authorsCache[authorName] = author;
        }
        authorsList.Add(author);
      }

      // Resolve Genres
      var genresList = new List<Genre>();
      var rawGenres = dto.Genres?.Count > 0
          ? dto.Genres
          : (!string.IsNullOrWhiteSpace(dto.Genre) ? dto.Genre.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList() : new List<string>());

      foreach (var genreName in rawGenres)
      {
        if (!genresCache.TryGetValue(genreName, out var genre))
        {
          genre = new Genre { Name = genreName };
          genresCache[genreName] = genre;
        }
        genresList.Add(genre);
      }

      // Resolve Date
      DateOnly publishDate = DateOnly.MinValue;
      if (!string.IsNullOrWhiteSpace(dto.Published_Date) && DateOnly.TryParse(dto.Published_Date, out var pd))
        publishDate = pd;
      else if (dto.Year != null && int.TryParse(dto.Year.ToString(), out int year) && year > 0)
        publishDate = new DateOnly(year, 1, 1);

      books.Add(new Book
      {
        Id = Guid.NewGuid(),
        Title = dto.Title ?? string.Empty,
        Authors = authorsList,
        Genres = genresList,
        PublishDate = publishDate,
        Isbn = dto.Isbn ?? string.Empty,
        Publisher = publisher,
        TotalPages = dto.Total_Pages ?? dto.Pages ?? 0,
        Rating = dto.Rating ?? 0.0
      });
    }

    _repository.BulkLoad(books);
  }

  public void BulkLoad(string filePath)
  {
    LoadBooksFromJson(filePath);
  }

  public Book? GetBookById(Guid id)
  {
    return _repository.GetById(id);
  }

  public IEnumerable<Book> GetAllBooks()
  {
    return _repository.GetAll();
  }

  public IEnumerable<Book> SearchBooksByTitle(string title)
  {
    if (string.IsNullOrWhiteSpace(title))
      return Enumerable.Empty<Book>();

    var books = _repository.SearchByTitle(title);
    Console.WriteLine(books.Count());
    if (books.Any())
    {
      Console.WriteLine(books.ElementAt(0).Title);
    }
    return books;
  }

  public Book? GetBookByIsbn(string isbn)
  {
    if (string.IsNullOrWhiteSpace(isbn))
      return null;

    return _repository.GetByIsbn(isbn);
  }

  public IEnumerable<Book> SearchBooksByAuthor(string author)
  {
    if (string.IsNullOrWhiteSpace(author))
      return Enumerable.Empty<Book>();

    return _repository.SearchByAuthor(author);
  }

  public IEnumerable<Book> SearchBooksByPublisher(string publisher)
  {
    if (string.IsNullOrWhiteSpace(publisher))
      return Enumerable.Empty<Book>();

    return _repository.SearchByPublisher(publisher);
  }

  public void DeleteBook(string isbn)
  {
    if (string.IsNullOrWhiteSpace(isbn))
      throw new ArgumentException("ISBN cannot be empty.", nameof(isbn));

    var book = _repository.GetByIsbn(isbn);
    if (book == null)
      throw new KeyNotFoundException($"Book with ISBN '{isbn}' not found.");

    _repository.Delete(book.Id);
  }

  public void UpdateBook(Book book)
  {
    ArgumentNullException.ThrowIfNull(book);

    if (book.Id == Guid.Empty)
      throw new ArgumentException("Book ID cannot be empty.", nameof(book));

    if (string.IsNullOrWhiteSpace(book.Title))
      throw new ArgumentException("Book title cannot be empty.", nameof(book));

    if (book.Authors == null || !book.Authors.Any(a => !string.IsNullOrWhiteSpace(a.Name)))
      throw new ArgumentException("Book author cannot be empty.", nameof(book));

    if (string.IsNullOrWhiteSpace(book.Isbn))
      throw new ArgumentException("Book ISBN cannot be empty.", nameof(book));

    var existingBook = _repository.GetById(book.Id);
    if (existingBook == null)
      throw new KeyNotFoundException($"Book with ID '{book.Id}' not found.");

    var existingWithIsbn = _repository.GetByIsbn(book.Isbn);
    if (existingWithIsbn != null && existingWithIsbn.Id != book.Id)
      throw new InvalidOperationException($"Another book with ISBN '{book.Isbn}' already exists.");

    _repository.Update(book);
  }

  private class BookJsonDto
  {
    public string? Title { get; set; }
    public string? Author { get; set; }
    public List<string>? Authors { get; set; }
    public object? Year { get; set; }

    [JsonPropertyName("published_date")]
    public string? Published_Date { get; set; }

    public string? Genre { get; set; }
    public List<string>? Genres { get; set; }
    public string? Isbn { get; set; }
    public string? Publisher { get; set; }
    public int? Pages { get; set; }

    [JsonPropertyName("total_pages")]
    public int? Total_Pages { get; set; }

    public double? Rating { get; set; }
  }
}
