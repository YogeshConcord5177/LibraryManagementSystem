using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class UnrecognizedBookException : Exception
    {
        public UnrecognizedBookException() : base("This book is not currently in our library system catalog.") { }
    }
}
