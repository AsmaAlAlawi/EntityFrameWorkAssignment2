using LibraryAndEShopeSystem.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace LibraryAndEShopeSystem.Auth
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        public string Title { get; set; }
        public int PublicationYear { get; set; }
        public string ISBN { get; set; }
        public string IsAvialabel { get; set; }

        [NotMapped]

        [ForeignKey(nameof(GenreId))]
        public Genre Genre { get; set; }
        public int GenreId { get; set; }

        [NotMapped]

        [ForeignKey(nameof(PublisherId))]
        public Publishers Publishers { get; set; }
        public int PublisherId { get; set; }

        [NotMapped]

        [ForeignKey(nameof(BranchId))]
        public LibraryBranches LibraryBranches { get; set; }
        public int BranchId { get; set; }


        public List<Author> authorList { get; set; } = new List<Author>();
        public List<LibraryBranches> librarybranchesList { get; set; } = new List<LibraryBranches>();
        public List<LibraryTransactions> TransactionsList { get; set; } = new List<LibraryTransactions>();


    }
}
