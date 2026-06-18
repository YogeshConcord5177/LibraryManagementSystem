using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public BookNotFoundException() : base("The requested book was not found") { }
    }
}
