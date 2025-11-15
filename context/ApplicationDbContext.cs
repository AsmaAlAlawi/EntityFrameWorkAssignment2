using LibraryAndEShopeSystem.Auth;
using LibraryAndEshopSystem.Auth;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.context
{
    public class ApplicationDbContext : DbContext
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });
            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(b => b.Authors)
                .HasForeignKey(ba => ba.BookId);
            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId);
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<LibraryMembers> Members { get; set; }
        public DbSet<LibraryStaff> Staff { get; set; }
        public DbSet<LibraryBranches> Branches { get; set; }
        public DbSet<LibraryTransactions> Transactions { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Publishers> Publishers { get; set; }
        public DbSet<BookAuthor> bookAuthors { get; set; }
       

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string con = "server = localhost\\MSSQLSERVER15; database = librarysystemDb ; encrypt = true ; trust server certificate = true ; ";
            optionsBuilder.UseSqlServer(con);
        }

      


    }
}
