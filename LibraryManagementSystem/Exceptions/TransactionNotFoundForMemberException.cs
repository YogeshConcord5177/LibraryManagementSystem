using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class TransactionNotFoundForMemberException : Exception
    {
        public TransactionNotFoundForMemberException() : base("No Transaction Found for this Member OR MemberID is Wrong") { }
    }
}
