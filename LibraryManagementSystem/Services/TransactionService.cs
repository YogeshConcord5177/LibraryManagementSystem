using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Services
{
    public class TransactionService
    {
        public static void AddTransaction(Transaction transaction)
        {
            TransactionRepository.AddTransaction(transaction);
        }

        public static List<Transaction> GetAllTransactions()
        {
            return TransactionRepository.GetAllTransactions();
        }

        public static List<Transaction> GetTransactionsByMemberId(string memberId)
        {
            return TransactionRepository.GetTransactionsByMemberId(memberId);
        }
    }
}
