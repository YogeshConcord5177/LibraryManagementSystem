using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Models
{
    public class Member : IPrintable
    {
        public string MemberId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int BorrowedBooks { get; set; }
        public Dictionary<string, Book> BookDetails { get; set; } = new Dictionary<string, Book>();
        public void PrintDetails()
        {
            Console.WriteLine("----- Member Details -----");
            Console.WriteLine($"Member ID: {MemberId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Borrowed Books Count: {BorrowedBooks}");
            Console.WriteLine("Borrowed Book Names:");
            if (BookDetails != null && BookDetails.Count > 0)
            {
                foreach (var book in BookDetails)
                {
                    Console.WriteLine(book);
                }
            }
            else
            {
                Console.WriteLine("No books borrowed.");
            }

        }

    }
}
