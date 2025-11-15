using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.Auth
{
    public class LibraryStaff
    {
        [Key]
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string ContactDetails { get; set; }

        [ForeignKey(nameof(TransactionId))]
        public LibraryTransactions LibraryTransactions { get; set; }
        public int TransactionId { get; set; }
       // public List<LibraryTransactions> transactionsList { get; set; } = new List<LibraryTransactions>();
        //public List<LibraryBranches> librarybranchesList { get; set; } = new List<LibraryBranches>();

        public List<LibraryTransactions> TransactionsList { get; set; } = new List<LibraryTransactions>();

    }
}
