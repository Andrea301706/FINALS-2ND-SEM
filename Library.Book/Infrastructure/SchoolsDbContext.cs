using Microsoft.EntityFrameworkCore;
using Library.Book.Infrastructure.Models;

namespace Library.Book.Infrastructure.Data;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {    
    }

    public DbSet<NewBooks> NewBooks => Set<NewBooks>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NewBooks>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ISBN)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.Title)
                  .HasMaxLength(150)
                  .IsRequired();

            entity.Property(e => e.Author)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Category)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.CopiesAvailable)
                  .IsRequired();
        });
    }
}