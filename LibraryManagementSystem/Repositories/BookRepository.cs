using LibraryManagementSystem.Data;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
namespace LibraryManagementSystem.Repositories
{
    public class BookRepository
    {
        
        public static void AddBook(Book book)
        {
            Database.Books.Add(book);
        }
        //public static void UpdateBook(string bookId,Book book)
        //{ 
        //    Book existingBook = Database.Books.Find(b => b.BookId == bookId);
        //    if (existingBook != null) { 
        //       existingBook.Title = book.Title;
        //        existingBook.Author = book.Author;
        //    }
        //}
        public static void RemoveBook(string bookId) 
        { 
            Book book = Database.Books.Find(b =>b.BookId == bookId);
            if (book != null) { 
                Database.Books.Remove(book);
            }
            else
            {
                throw new BookNotFoundException();
            }
        }
        public static Book GetBookDetails(string bookId)
        {
            return Database.Books.Find(B => B.BookId == bookId); 
        }
        public static List<Book> SearchBookByName(string bookTitle)
        {       
            return Database.Books.FindAll(
                b => b.Title.Contains(bookTitle, StringComparison.OrdinalIgnoreCase)); 
        }
        public static bool BookExists(string bookId)
        {
            Book bookExists = Database.Books.Find(B => B.BookId == bookId);
            if (bookExists != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static List<Book> GetAllBooks()
        {
            return Database.Books;
        }

    }
}
