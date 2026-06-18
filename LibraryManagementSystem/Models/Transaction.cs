using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Models
{
    public class Transaction
    {
        public string TransactionId { get; set; }
        public string MemberId { get; set; }
        public string BookId { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
