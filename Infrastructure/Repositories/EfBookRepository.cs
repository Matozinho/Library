using Humanizer;
using Library.Domain.Entities;
using Library.Domain.Interfaces;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class EfBookRepository : IBookRepository
{
  private readonly LibraryDbContext _context;

  public EfBookRepository(LibraryDbContext context)
  {
    _context = context;
    _context.Database.EnsureCreated(); // Garante que o banco e tabelas existam
  }

  public void Add(Book book)
  {
    _context.Books.Add(book);
    _context.SaveChanges();
  }

  public void BulkLoad(IEnumerable<Book> books)
  {
    try
    {
      _context.Books.AddRange(books.Where(b => b != null));
      _context.SaveChanges();
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Erro principal: {ex.Message}");
      if (ex.InnerException != null)
      {
        Console.WriteLine($"Erro real (banco de dados): {ex.InnerException.Message}");
      }
      throw;
    }
  }

  // Se for no seu _repository, seria algo assim:
  public HashSet<string> GetExistingIsbns(IEnumerable<string> isbnsToCheck)
  {
    return _context.Books
        .Where(b => isbnsToCheck.Contains(b.Isbn))
        .Select(b => b.Isbn)
        .ToHashSet();
  }

  public Book? GetById(Guid id)
  {
    return _context.Books
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres)
        .FirstOrDefault(b => b.Id == id);
  }

  public IEnumerable<Book> GetAll()
  {
    return _context.Books
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres)
        .ToList();
  }

  public void Update(Book book)
  {
    _context.Books.Update(book);
    _context.SaveChanges();
  }

  public void Delete(Guid id)
  {
    var book = GetById(id);
    if (book != null)
    {
      _context.Books.Remove(book);
      _context.SaveChanges();
    }
  }

  public IEnumerable<Book> SearchByTitle(string title)
  {

    var items = _context.Books
        .Where(b => b.Title.Contains(title))
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres);

    // Printa a query SQL final que será enviada ao banco
    Console.WriteLine($"TITLE {title}");
    Console.WriteLine(items.ToQueryString());

    return items.ToList();
  }

  public Book? GetByIsbn(string isbn)
  {
    return _context.Books
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres)
        .FirstOrDefault(b => b.Isbn == isbn);
  }

  public IEnumerable<Book> SearchByAuthor(string author)
  {
    return _context.Books
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres)
        .Where(b => b.Authors.Any(a => EF.Functions.Like(a.Name, $"%{author}%")))
        .ToList();
  }

  public IEnumerable<Book> SearchByPublisher(string publisher)
  {
    return _context.Books
        .Include(b => b.Publisher)
        .Include(b => b.Authors)
        .Include(b => b.Genres)
        .Where(b => EF.Functions.Like(b.Publisher.Name, $"%{publisher}%"))
        .ToList();
  }
}
