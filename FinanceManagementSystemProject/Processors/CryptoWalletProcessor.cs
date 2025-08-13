using System;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Processors
{
    public sealed class CryptoWalletProcessor : ITransactionProcessor
    {
        public void ProcessTransaction(Transaction transaction)
        {
            Console.WriteLine($"Processing crypto wallet payment: {transaction.Category} for {transaction.Amount:C}");
        }
    }
}
