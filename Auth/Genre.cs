using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.Auth
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }
        public string Name { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
        public int BookId { get; set; }


        public List<Book> bookList { get; set; } = new List<Book>();
        

    }
}
