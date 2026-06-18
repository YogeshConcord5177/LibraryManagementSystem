using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LibraryManagementSystem.Models
{
    public class PhysicalBook : Book
    {
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string ShelfNumber {  get; set; }
        public string Location {  get; set; }
        public override void PrintDetails()
        {
            base.PrintDetails();
            Console.WriteLine($"TotalCopies: {TotalCopies}");
            Console.WriteLine($"Available Copies: {AvailableCopies}");
            Console.WriteLine($"Shelf Number: {ShelfNumber}");
            Console.WriteLine($"Location: {Location}");
        }
    }
}
