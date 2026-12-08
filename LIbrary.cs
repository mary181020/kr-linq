using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace kr3linq
{
    [Table("authors")]
    public class Author
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("country")]
        public string Country { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new();
    }

    [Table("books")]
    public class Book
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("author_id")]
        public int AuthorId { get; set; }

        [Column("year")]
        public short Year { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("genre")]
        public string Genre { get; set; } = string.Empty;

        public Author? Author { get; set; }
        public List<Loan> Loans { get; set; } = new();
    }

    [Table("loans")]
    public class Loan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("book_id")]
        public int BookId { get; set; }

        [Column("reader")]
        public string Reader { get; set; } = string.Empty;

        [Column("loan_date")]
        public DateOnly LoanDate { get; set; }

        [Column("return_date")]
        public DateOnly? ReturnDate { get; set; }

        public Book? Book { get; set; }
    }

    public class LibraryContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "Host=localhost;Port=5432;Database=library_db;Username=postgres;Password=;";
                optionsBuilder.UseNpgsql(connectionString);
            }
        }
    }
}
