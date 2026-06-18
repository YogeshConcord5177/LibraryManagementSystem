using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class BookNotOwnedException : Exception
    {
        public BookNotOwnedException() : base("Unrecognized Book: Item does not belong to your library account.") { }
    }
}
