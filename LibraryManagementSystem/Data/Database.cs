using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Data
{
    public class Database
    {
       
        public static List<Book> Books = new List<Book>();
        public static List<Member> Members = new List<Member>();
        public static List<Transaction> Transactions = new List<Transaction>();
    }
}
