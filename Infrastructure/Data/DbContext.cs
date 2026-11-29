using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public class LibraryDbContext : DbContext
{
  public DbSet<Book> Books => Set<Book>();
  public DbSet<Author> Authors => Set<Author>();
  public DbSet<Genre> Genres => Set<Genre>();
  public DbSet<Publisher> Publishers => Set<Publisher>();

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    // Cria ou conecta ao banco de dados SQLite local
    optionsBuilder.UseSqlite("Data Source=library.db");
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
