using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Library.Infrastructure.Data;

public class LibraryDbContext : DbContext
{
  private readonly string _connectionString;

  public LibraryDbContext(IConfiguration? configuration = null)
  {
    var connectionString = configuration?.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString))
      throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    _connectionString = connectionString;
  }

  public DbSet<Book> Books => Set<Book>();
  public DbSet<Author> Authors => Set<Author>();
  public DbSet<Genre> Genres => Set<Genre>();
  public DbSet<Publisher> Publishers => Set<Publisher>();

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlite(_connectionString);
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Book>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.HasIndex(e => e.Isbn).IsUnique(); // Garante unicidade de ISBN no banco

      entity.HasMany(b => b.Authors)
            .WithMany()
            .UsingEntity(j => j.ToTable("BookAuthors"));

      entity.HasMany(b => b.Genres)
            .WithMany()
            .UsingEntity(j => j.ToTable("BookGenres"));

      entity.HasOne(b => b.Publisher)
            .WithMany();
    });

    modelBuilder.Entity<Author>(entity => entity.HasKey(e => e.Id));

    modelBuilder.Entity<Genre>(entity => entity.HasKey(e => e.Id));

    modelBuilder.Entity<Publisher>(entity => entity.HasKey(e => e.Id));
  }
}
