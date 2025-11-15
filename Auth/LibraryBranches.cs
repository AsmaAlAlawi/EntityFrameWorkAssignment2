using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAndEShopeSystem.Auth
{
    public class LibraryBranches
    {
        [Key]
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactInformation { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
        public int BookId { get; set; }
        //public List<Book> bookList { get; set; } = new List<Book>();

        [ForeignKey(nameof(StaffId))]
        public LibraryStaff LibraryStaff { get; set; }
        public int StaffId { get; set; }
        //public List<LibraryStaff> staffList { get; set; } = new List<LibraryStaff>();

    }
}
