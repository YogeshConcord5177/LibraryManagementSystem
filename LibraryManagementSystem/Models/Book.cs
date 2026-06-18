using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Models
{
    public class Book : IPrintable
    {
        public string BookId { get; set; } //automatic property where field is prvate and method is public to store the value in the private field
        public string Title {  get; set; }
        public string Author { get; set; }
        public virtual void PrintDetails()
        {
            Console.WriteLine("----- Book Details -----");
            Console.WriteLine($"Book ID: {BookId}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
        }
    }
}
