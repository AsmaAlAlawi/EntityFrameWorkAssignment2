using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.Auth
{
    public class Publishers
    {
        //// [ForeignKey(nameof(Books))]
        // public int BookId { get; set; }

        // public ICollection<Book> Books { get; set; }= new List<Book>();


        public int PublisherId { get; set; }
        public string Name { get; set; }
        public string ContactDetails { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        public List<Book> bookList { get; set; } = new List<Book>();
        //public List<Publishers> publishersList { get; set; } = new List<Publishers>();
    }
}
