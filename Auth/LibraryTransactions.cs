using LibraryAndEShopeSystem.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryAndEShopeSystem.Auth
{
    public class LibraryTransactions
    {

        [Key]
        public int TransactionId { get; set; }
        public Borrowede BookBorrowes { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal FineAmount { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
        public int BookId { get; set; }
        //public List<Book> bookList { get; set; } = new List<Book>();

        [ForeignKey(nameof(StaffId))]
        public LibraryStaff LibraryStaff { get; set; }
        public int StaffId { get; set; }
       // public List<LibraryStaff> staffList { get; set; } = new List<LibraryStaff>();

        [ForeignKey(nameof(MemberId))]
        public LibraryMembers libraryMembers { get; set; }
        public int MemberId { get; set; }


        public List<LibraryMembers> MembersList { get; set; } = new List<LibraryMembers>();

    }
}
