using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class BookUnavailableException : Exception
    {
        public BookUnavailableException() : base("Currently the book availability is 0 ") { }
    }
}
