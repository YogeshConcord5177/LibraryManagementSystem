using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


namespace LibraryManagementSystem.Models
{
    public class EBook : Book
    {
        public string FileSize {  get; set; }

        public string DownloadUrl {  get; set; }
        public string Format {  get; set; }

        public override void PrintDetails()
        {
            base.PrintDetails();
            Console.WriteLine($"File Size: {FileSize}");
            Console.WriteLine($"Download URL: {DownloadUrl}");
            Console.WriteLine($"Format: {Format}");
        }
    }
}
