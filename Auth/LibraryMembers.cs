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
    public class LibraryMembers
    {


        [Key]
        public int MemberId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactDetails { get; set; }
        public string MembershipStatus { get; set; }


        [ForeignKey(nameof(TransactionsId))]
        public LibraryTransactions libraryTransactions { get; set; }
        public int TransactionsId;
        //public List<LibraryTransactions> TransactionsList { get; set; } = new List<LibraryTransactions>();
    
        
    }
}
