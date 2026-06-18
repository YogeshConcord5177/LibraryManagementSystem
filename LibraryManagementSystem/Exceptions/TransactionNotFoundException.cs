using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class TransactionNotFoundException : Exception
    {
        public TransactionNotFoundException() : base("No Transaction Till Date!") { }
    }
}
