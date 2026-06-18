using LibraryManagementSystem.Data;
using System;
using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Repositories
{
    public class TransactionRepository
    {
        public static void AddTransaction(Transaction transaction)
        {
            Database.Transactions.Add(transaction);
        }

        public static List<Transaction> GetAllTransactions()
        {
            return Database.Transactions;
        }

        public static List<Transaction> GetTransactionsByMemberId(string memberId)
        {
            return Database.Transactions.FindAll(t => t.MemberId == memberId);
        }
    }
}
