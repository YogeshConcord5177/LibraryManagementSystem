using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace LibraryManagementSystem.Services
{
    public class BookService
    {
        public static void AddBook(Book book)
        {
            BookRepository.AddBook(book);
        }
        public static bool  BookExists(string bookId)
        {
           return BookRepository.BookExists(bookId);
        }
        public static Book GetBookDetails(string bookId)
        {
            return BookRepository.GetBookDetails(bookId);
        }

        public static List<Book> GetAllBooks()
        {
            return BookRepository.GetAllBooks();
        }

        public static List<Book> SearchBookByName(string bookTitle)
        {
            return BookRepository.SearchBookByName(bookTitle);
        }

        public static void RemoveBook(string bookId) {
            BookRepository.RemoveBook(bookId);
        }
    }
}
