using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Exceptions
{
    public class MemberNotFoundException : Exception
    {
        public MemberNotFoundException() : base("Member Not Found! Please add the Member first "){ }
    }
}
