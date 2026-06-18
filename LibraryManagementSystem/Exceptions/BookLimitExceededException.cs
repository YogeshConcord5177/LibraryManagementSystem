using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class BookLimitExceededException :Exception
    {
        public BookLimitExceededException() : base("Book issue Limit excedded for the Member") { }
    }
}
