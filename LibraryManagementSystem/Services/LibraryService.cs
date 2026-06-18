using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    public class LibraryService
    {
        public static void IssueBook(string memberId, string bookId)
        {
            Member member = null;
            Book book = null;
            bool memberExists = MemberRepository.MemberExists(memberId);
            if (memberExists) 
            {
                 member = MemberRepository.GetMemberDetails(memberId);
                 
                bool bookExists = BookRepository.BookExists(bookId);
                if (bookExists)
                {
                    book = BookRepository.GetBookDetails(bookId);
                    if (book is PhysicalBook physicalBook)
                    {
                        if(physicalBook.AvailableCopies > 0)
                        {
                            if (member.BorrowedBooks < 5)
                            {
                                physicalBook.AvailableCopies--;
                                member.BorrowedBooks++;
                                member.BookDetails.Add(book.BookId,book);
                                Transaction t = new Transaction();
                                t.MemberId = memberId;
                                t.BookId = bookId;
                                t.IssueDate = DateTime.Now;
                                Random random = new Random();
                                char letter1 = (char)random.Next(65, 91);
                                char letter2 = (char)random.Next(65, 91);
                                int number = random.Next(1000, 10000);
                                t.TransactionId= $"T{letter1}{letter2}{number}";
                                TransactionService.AddTransaction(t);
                                Console.WriteLine("Issuing transaction added successfully");
                            }
                            else
                            {
                                //exception class call
                                throw new BookLimitExceededException();
                            }
                        }
                        else
                        {
                            //exception class call
                            throw new BookUnavailableException();
                        }
                    }
                    else if(book is EBook eBook) 
                    {
                        Console.WriteLine(eBook);
                    }
                }
                else
                {
                    //exception class call
                    throw new BookNotFoundException();
                }
            }
            else
            {
                //exception class call 
                throw new MemberNotFoundException();
            }

        }
        public static void ReturnBook(string memberId, string bookId)
        {
            Member member = null;
            Book book = null;
            bool memberExists = MemberRepository.MemberExists(memberId);
            if (memberExists)
            {
                member = MemberRepository.GetMemberDetails(memberId);

                bool bookExists = BookRepository.BookExists(bookId);
                if (bookExists)
                {
                    book = BookRepository.GetBookDetails(bookId);
                    if (book is PhysicalBook physicalBook)
                    {
                        if (member.BookDetails.ContainsKey(book.BookId))
                        {
                            member.BorrowedBooks--;
                            member.BookDetails.Remove(book.BookId);
                            physicalBook.AvailableCopies++;
                            Transaction t = new Transaction();
                            t.MemberId = memberId;
                            t.BookId = bookId;
                            t.ReturnDate = DateTime.Now;
                            Random random = new Random();
                            char letter1 = (char)random.Next(65, 91);
                            char letter2 = (char)random.Next(65, 91);
                            int number = random.Next(1000, 10000);
                            t.TransactionId = $"T{letter1}{letter2}{number}";
                            TransactionService.AddTransaction(t);
                            Console.WriteLine("Return Transaction added successfully");
                        }
                        else
                        {
                            throw new BookNotOwnedException();
                        }
                    }
                    else
                    {
                        throw new BookNotFoundException();
                    }
                }
                else
                {
                    //exception class call
                    throw new UnrecognizedBookException();
                }
            }
            else
            {
                //exception class call 
                throw new MemberNotFoundException();
            }
        }
    }
}
