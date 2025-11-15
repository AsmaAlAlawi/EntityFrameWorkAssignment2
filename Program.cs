using LibraryAndEShopeSystem.Auth;
using LibraryAndEShopeSystem.context;
using LibraryAndEshopSystem.Auth;

namespace LibraryAndEshopSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext context = new ApplicationDbContext();

            Book book1 = new Book()
            {
                Title = "1984",
                PublicationYear = 1949,
                ISBN = "9780451524935",
                IsAvialabel = "",
                GenreId = 1,
                PublisherId = 1,
            };
           
             context.Books.Add(book1);
             context.SaveChanges();


            Author author = new Author()
            {
                Name = "George Orwell",
                Nationality = "British",
                NotableWorks = "1984, Animal Farm"

            };
            context.Authors.Add(author);
            context.SaveChanges();

            Genre genre = new Genre()
            {
                Name = "Ali"
            };
            context.Genres.Add(genre);
            context.SaveChanges();

            LibraryBranches branch = new LibraryBranches()
            {
                Name = "Central Library",
                Address = "123 Muscat St, Oman",
                ContactInformation = "Phone:94567890, Email:cen@gmail.com"

            };
            context.Branches.Add(branch);
            context.SaveChanges();

            LibraryMembers member = new LibraryMembers()
            {
                Name = "Asma",
                Address = "456 , Oman",
                ContactDetails = "Phone:96543210, Email:Abs@gmail.com"
            };
            context.Members.Add(member);
            context.SaveChanges();

            LibraryStaff staff = new LibraryStaff()
            {
                Name = "Ahmed",
                Position = "Librarian",
                ContactDetails = "Phone:91234567, Email:ahmed32@gmail.com"
            };
            context.Staff.Add(staff);
            context.SaveChanges();

            LibraryTransactions transactions = new LibraryTransactions()
            {

                BookId = book1.BookId,
                MemberId = member.MemberId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                ReturnDate = DateTime.Now.AddDays(10),
                FineAmount = 1
            };
            context.Transactions.Add(transactions);
            context.SaveChanges();

            Publishers publisher = new Publishers()
            {
                Name = "Penguin Books",
                ContactDetails = "Phone:98765432, Email:pBook@gmail.com"
            };
            context.Publishers.Add(publisher);
            context.SaveChanges();


            var bookAuthor = new BookAuthor { AuthorId = 1, BookId = 1 };
             context.bookAuthors.Add(bookAuthor);
            context.SaveChanges(); 

        }

    }
}
