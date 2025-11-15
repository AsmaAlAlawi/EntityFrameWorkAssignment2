using LibraryAndEShopeSystem.Auth;
using LibraryAndEshopSystem.Auth;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.Auth
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public string Nationality { get; set; }
        public string NotableWorks { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
        public int BookId { get; set; }


        public List<BookAuthor> bookauthorList { get; set; } = new List<BookAuthor>();

    }
}