using System;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Processors
{
    public sealed class MobileMoneyProcessor : ITransactionProcessor
    {
        public void ProcessTransaction(Transaction transaction)
        {
            Console.WriteLine($"Processing mobile money payment: {transaction.Category} for {transaction.Amount:C}");
        }
    }
}
