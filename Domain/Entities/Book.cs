namespace Library.Domain.Entities;

public class Book
{
  public Guid Id { get; set; } = Guid.NewGuid();

  public string Title { get; set; } = string.Empty;

  public int TotalPages { get; set; } = 0;

  public double Rating { get; set; } = 0.0;

  public string Isbn { get; set; } = string.Empty;

  public DateOnly PublishDate { get; set; } = DateOnly.MaxValue;

  public Publisher Publisher { get; set; } = new();

  public ICollection<Author> Authors { get; set; } = new List<Author>();

  public ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
