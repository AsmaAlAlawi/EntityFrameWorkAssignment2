using LibraryAndEShopeSystem.Auth;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEshopSystem.Auth
{
    public class BookAuthor
    {
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
        public int BookId { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public Author Author { get; set; }
        public int AuthorId { get; set; }
        //public List<Author> authorList { get; set; } = new List<Author>();

        public List<Book> bookList { get; set; } = new List<Book>();

    }
}
