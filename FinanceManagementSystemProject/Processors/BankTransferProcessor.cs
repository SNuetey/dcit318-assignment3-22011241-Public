using System;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Processors
{
    public sealed class BankTransferProcessor : ITransactionProcessor
    {
        public void ProcessTransaction(Transaction transaction)
        {
            Console.WriteLine($"Processing bank transfer: {transaction.Category} for {transaction.Amount:C}");
        }
    }
}
