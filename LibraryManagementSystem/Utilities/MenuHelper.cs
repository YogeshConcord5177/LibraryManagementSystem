using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Services;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LibraryManagementSystem.Utilities
{
    public class MenuHelper
    {
        public void ShowMenu()
        {
            int val = 0;
            while (val != 15)
            {
                Console.WriteLine("==========Library Management System==========");
                Console.WriteLine("1.Add Book");
                Console.WriteLine("2.Update Book Details");
                Console.WriteLine("3.View Books");
                Console.WriteLine("4.Search Book");
                Console.WriteLine("5.Remove Book");
                Console.WriteLine("6.Register Member");
                Console.WriteLine("7.Update Member Details");
                Console.WriteLine("8.View Members");
                Console.WriteLine("9.Search Member");
                Console.WriteLine("10.Remove Member");
                Console.WriteLine("11.Issue Book");
                Console.WriteLine("12.Return Book");
                Console.WriteLine("13.View Transactions");
                Console.WriteLine("14.View Transactions by MemberId");
                Console.WriteLine("15.Exit");
                Console.Write("Please Select any one option => ");
                int option = 0;
                try
                {
                    option = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid choice number, not alphabets.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: The number entered is too large or too small.");
                }
                switch (option)
                {
                    case 1://Add books
                        Console.WriteLine("Which Book You Want to add ? ");
                        Console.WriteLine("1.Physical Book");
                        Console.WriteLine("2.EBook");
                        Console.Write("Enter the choice => ");
                        int choice = 0;
                        try
                        {
                            choice = int.Parse(Console.ReadLine());
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Please enter a valid number, not alphabets.");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("Error: The number entered is too large or too small.");
                        }
                        BookSelection(choice);
                        break;
                    case 2: //update book
                        Console.Write("Enter the bookId => ");
                        string bookId = Console.ReadLine();
                        bool bookexists = BookService.BookExists(bookId);
                        if (bookexists)
                        {
                            Book book = BookService.GetBookDetails(bookId);
                            BookUpdation(book);
                        }
                        else
                        {
                            throw new BookNotFoundException();
                        }
                        break;
                    case 3: //view books
                        List<Book> books = BookService.GetAllBooks();
                        if (books != null && books.Count > 0)
                        {
                            foreach (Book ViewBook in books)
                            {
                                if (ViewBook is PhysicalBook physicalbook)
                                {
                                    Console.WriteLine($"Book Type : {physicalbook.GetType} || BookId: {physicalbook.BookId} || Author: {physicalbook.Author} || Title: {physicalbook.Title} || Total No of Copies: {physicalbook.TotalCopies} || Available Copies: {physicalbook.AvailableCopies} || Shelf Number: {physicalbook.ShelfNumber} || Location:{physicalbook.Location}");
                                }
                                else if (ViewBook is EBook ebook)
                                {
                                    Console.WriteLine($"Book Type : {ebook.GetType} || BookId: {ebook.BookId} ||  Title: {ebook.Title} || Author: {ebook.Author} || File Size: {ebook.FileSize} || Download URL: {ebook.DownloadUrl} || File Format: {ebook.Format}");
                                }
                            }
                        }
                        else
                        {
                            throw new BookNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 4://Search book
                        Console.Write("Enter the book id => ");
                        string bookid = Console.ReadLine();
                        Book searchedBook = BookService.GetBookDetails(bookid);
                        if (searchedBook != null && searchedBook is PhysicalBook pbook)
                        {
                            Console.WriteLine($"Book Type : {pbook.GetType} || BookId: {pbook.BookId} || Author: {pbook.Author} || Title: {pbook.Title} || Total No of Copies: {pbook.TotalCopies} || Available Copies: {pbook.AvailableCopies} || Shelf Number: {pbook.ShelfNumber} || Location:{pbook.Location}");
                        }
                        else if (searchedBook != null && searchedBook is EBook ebook)
                        {
                            Console.WriteLine($"Book Type : {ebook.GetType} || BookId: {ebook.BookId} ||  Title: {ebook.Title} || Author: {ebook.Author} || File Size: {ebook.FileSize} || Download URL: {ebook.DownloadUrl} || File Format: {ebook.Format}");
                        }
                        else
                        {
                            throw new BookNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 5://Remove book
                        Console.Write("Enter the book id => ");
                        string bookIdToRemove = Console.ReadLine();
                        BookService.RemoveBook(bookIdToRemove);
                        Console.WriteLine("=====Book Removed Successfully=====");
                        Console.WriteLine();
                        break;
                    case 6: //Add member
                        Console.Write("Enter the Name => ");
                        Member member = new Member();
                        member.Name = Console.ReadLine();
                        Console.Write("Enter Phone number => ");
                        member.Phone = Console.ReadLine();
                        Console.Write("Enter Email => ");
                        member.Email = Console.ReadLine();
                        Random random = new Random();
                        char x = (char)random.Next(65, 91);
                        char y = (char)random.Next(65, 91);
                        int z = random.Next(1000, 10000);
                        member.MemberId = $"{x}{y}{z}";
                        member.BookDetails = new Dictionary<string, Book>();
                        member.BorrowedBooks = 0;
                        MemberService.AddMember(member);
                        Console.WriteLine("=====Member Added Successfully=====");
                        Console.WriteLine();
                        break;
                    case 7: //update member
                        Console.Write("Enter the Member ID => ");
                        string memberId = Console.ReadLine();
                        bool exists = MemberService.MemberExists(memberId);
                        Member memberDetails = null;
                        if (exists)
                        {
                            memberDetails = MemberService.GetMemberDetails(memberId);
                            MemberUpdation(memberDetails);
                        }
                        else
                        {
                            throw new MemberNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 8: //View Members
                        List<Member> MembersList = MemberService.GetAllMembers();
                        if (MembersList != null && MembersList.Count > 0)
                        {
                            foreach (var item in MembersList)
                            {
                                Console.WriteLine($"MemberID: {item.MemberId} || Name: {item.Name} || Email: {item.Email} || Phone: {item.Phone} || No of Books Borrowed: {item.BorrowedBooks} || Book Details: {item.BookDetails}");
                            }
                        }
                        else
                        {
                            throw new MemberNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 9: //Search Members
                        Console.Write("Enter the MemberId => ");
                        string getMemberDetailsId = Console.ReadLine();
                        Member m = MemberService.GetMemberDetails(getMemberDetailsId);
                        if (m != null)
                        {
                            Console.WriteLine($"MemberID: {m.MemberId} || Name: {m.Name} || Email: {m.Email} || Phone: {m.Phone} || No of Books Borrowed: {m.BorrowedBooks} || Book Details: {m.BookDetails}");
                        }
                        else
                        {
                            throw new MemberNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 10: //Remove Member
                        Console.Write("Enter the MemberId => ");
                        string MemberId = Console.ReadLine();
                        MemberService.RemoveMember(MemberId);
                        Console.WriteLine("=====Member Removed Successfully=====");
                        Console.WriteLine();
                        break;
                    case 11: //Issue book
                        Console.Write("Enter the MemberId => ");
                        string IssuingMemberId = Console.ReadLine();
                        Console.Write("Enter the book Id => ");
                        string IssuingBookId = Console.ReadLine();
                        LibraryService.IssueBook(IssuingMemberId, IssuingBookId);
                        Console.WriteLine("=====Book Issued Successfully=====");
                        Console.WriteLine();
                        break;
                    case 12://Return book
                        Console.Write("Enter the MemberId => ");
                        string ReturnMemberId = Console.ReadLine();
                        Console.Write("Enter the book Id => ");
                        string ReturnBookId = Console.ReadLine();
                        LibraryService.ReturnBook(ReturnMemberId, ReturnBookId);
                        Console.WriteLine("=====Book Returned Successfully=====");
                        Console.WriteLine();
                        break;
                    case 13://View Transactions
                        List<Transaction> transactions = TransactionService.GetAllTransactions();
                        if (transactions != null && transactions.Count > 0)
                        {
                            foreach (var transaction in transactions)
                            {
                                Console.WriteLine($"TransactionId: {transaction.TransactionId} || MemberId: {transaction.MemberId} || BookId: {transaction.BookId} || Issue Date: {transaction.IssueDate} || Return Date: {transaction.ReturnDate}");
                            }
                        }
                        else
                        {
                            throw new TransactionNotFoundException();
                        }
                        Console.WriteLine();
                        break;
                    case 14://View Transactions by MemberId
                        Console.Write("Enter the MemberId => ");
                        string memberIdForTransaction = Console.ReadLine();
                        List<Transaction> memberTransactions = TransactionService.GetTransactionsByMemberId(memberIdForTransaction);
                        if (memberTransactions != null && memberTransactions.Count > 0)
                        {
                            foreach (var transaction in memberTransactions)
                            {
                                Console.WriteLine($"TransactionId: {transaction.TransactionId} || MemberId: {transaction.MemberId} || BookId: {transaction.BookId} || Issue Date: {transaction.IssueDate} || Return Date: {transaction.ReturnDate}");
                            }
                        }
                        else
                        {
                            throw new TransactionNotFoundForMemberException();
                        }
                        Console.WriteLine();
                        break;

                    default:
                        Console.WriteLine("Thankyou Visit Again");
                        break;
                }
            }
        }
        public static void BookSelection(int choice)
        {
            switch (choice)
            {

                case 1:
                    PhysicalBook PBook = new PhysicalBook();
                    Console.WriteLine("=====Please Enter the book details=====");
                    Console.Write("Enter Book Title => ");
                    PBook.Title = Console.ReadLine();
                    Console.Write("Enter Book Author => ");
                    PBook.Author = Console.ReadLine();
                    Console.Write("Enter the total number of copies => ");
                    PBook.TotalCopies = int.Parse((string)Console.ReadLine());
                    PBook.AvailableCopies = PBook.TotalCopies;
                    Random random = new Random();
                    char letter1 = (char)random.Next(65, 91);
                    char letter2 = (char)random.Next(65, 91);
                    int number = random.Next(1000, 10000);
                    PBook.BookId = $"{letter1}{letter2}{number}";
                    Console.Write("Enter the location => ");
                    PBook.Location = Console.ReadLine();
                    Console.Write("Enter the book shelf number => ");
                    PBook.ShelfNumber = Console.ReadLine();
                    BookService.AddBook(PBook);
                    Console.WriteLine("=====Book Added Successfully=====");
                    Console.WriteLine();
                    break;
                case 2:
                    EBook eBook = new EBook();
                    Console.WriteLine("=====Please Enter the book details=====");
                    Console.Write("Enter Book Title => ");
                    eBook.Title = Console.ReadLine();
                    Console.Write("Enter Book Author => ");
                    eBook.Author = Console.ReadLine();
                    Random erandom = new Random();
                    char letter3 = (char)erandom.Next(65, 91);
                    char letter4 = (char)erandom.Next(65, 91);
                    int enumber = erandom.Next(1000, 10000);
                    eBook.BookId = $"{letter3}{letter4}{enumber}";
                    Console.Write("Enter the File Size => ");
                    eBook.FileSize = Console.ReadLine();
                    Console.Write("Enter the URL =>");
                    eBook.DownloadUrl = Console.ReadLine();
                    Console.Write("Enter the Format of the file => ");
                    eBook.Format = Console.ReadLine();
                    BookService.AddBook(eBook);
                    Console.WriteLine("=====EBook Added Successfully=====");
                    Console.WriteLine();
                    break;
            }
        }
        public static void BookUpdation(Book book)
        {
            if (book is PhysicalBook physicalBook)
            {
                int i = 0;
                while (i != 5)
                {
                    Console.WriteLine("=====What You Want to Update=====");
                    Console.WriteLine();
                    Console.WriteLine("1.Title");
                    Console.WriteLine("2.Author");
                    Console.WriteLine("3.Shelf Number");
                    Console.WriteLine("4.Location");
                    Console.WriteLine("5.Exit");
                    Console.Write("Enter the choice => ");
                    try
                    {
                        i = int.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Error: Please enter a valid choice number, not alphabets.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Error: The number entered is too large or too small.");
                    }
                    switch (i)
                    {
                        case 1:
                            Console.Write("Enter the new title => ");
                            physicalBook.Title = Console.ReadLine();
                            Console.WriteLine("======Title Updated Successfully=====");
                            break;
                        case 2:
                            Console.Write("Enter the new author => ");
                            physicalBook.Author = Console.ReadLine();
                            Console.WriteLine("======Author Updated Successfully=====");
                            break;
                        case 3:
                            Console.Write("Enter the shelf number => ");
                            physicalBook.ShelfNumber = Console.ReadLine();
                            Console.WriteLine("======Shelf Number Updated Successfully=====");
                            break;
                        case 4:
                            Console.Write("Enter new Location =>");
                            physicalBook.Location = Console.ReadLine();
                            Console.WriteLine("======Location Updated Successfully=====");
                            break;
                    }
                    Console.WriteLine();
                }
            }
            else if (book is EBook eBook)
            {
                int i = 0;
                while (i != 6)
                {
                    Console.WriteLine("=====What You Want to Update=====");
                    Console.WriteLine();
                    Console.WriteLine("1.Title");
                    Console.WriteLine("2.Author");
                    Console.WriteLine("3.File Size");
                    Console.WriteLine("4.Download URL");
                    Console.WriteLine("5.Format");
                    Console.WriteLine("6.Exit");
                    Console.Write("Enter the choice => ");
                    try
                    {
                        i = int.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Error: Please enter a valid choice number, not alphabets.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Error: The number entered is too large or too small.");
                    }
                    switch (i)
                    {
                        case 1:
                            Console.Write("Enter the new title => ");
                            eBook.Title = Console.ReadLine();
                            Console.WriteLine("======Title Updated Successfully=====");
                            break;
                        case 2:
                            Console.Write("Enter the new author => ");
                            eBook.Author = Console.ReadLine();
                            Console.WriteLine("======Author Updated Successfully=====");
                            break;
                        case 3:
                            Console.Write("Enter the file size => ");
                            eBook.FileSize = Console.ReadLine();
                            Console.WriteLine("======File Size Updated Successfully=====");
                            break;
                        case 4:
                            Console.Write("Enter new New Url =>");
                            eBook.DownloadUrl = Console.ReadLine();
                            Console.WriteLine("======URL Updated Successfully=====");
                            break;
                        case 5:
                            Console.Write("Enter new Format =>");
                            eBook.Format = Console.ReadLine();
                            Console.WriteLine("======Format Updated Successfully=====");
                            break;
                    }
                    Console.WriteLine();
                }
            }
        }

        public static void MemberUpdation(Member member)
        {
            int i = 0;
            while (i != 4)
            {
                Console.WriteLine("What you want to update ?");
                Console.WriteLine("1.Name");
                Console.WriteLine("2.Phone");
                Console.WriteLine("3.Email");
                Console.WriteLine("4.Exit");
                Console.Write("Enter your choice => ");
                try
                {
                    i = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid choice number, not alphabets.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: The number entered is too large or too small.");
                }
                switch (i)
                {
                    case 1:
                        Console.Write("Enter new name => ");
                        member.Name = Console.ReadLine();
                        Console.WriteLine("======Name Updated Successfully=====");
                        break;
                    case 2:
                        Console.Write("Enter new Phone no => ");
                        member.Phone = Console.ReadLine();
                        Console.WriteLine("======Phone No. Updated Successfully=====");
                        break;
                    case 3:
                        Console.Write("Enter new Email => ");
                        member.Email = Console.ReadLine();
                        Console.WriteLine("======Email Updated Successfully=====");
                        break;
                }
                Console.WriteLine();
            }
        }
    }
}
