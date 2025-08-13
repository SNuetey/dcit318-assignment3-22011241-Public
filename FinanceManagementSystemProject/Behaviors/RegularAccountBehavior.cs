using System;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Behaviors
{
    public sealed class RegularAccountBehavior : IAccountBehavior
    {
        public void ApplyTransaction(Account account, decimal amount)
        {
            if (account.Balance + amount < 0)
                throw new InvalidOperationException("Insufficient funds.");
            account.Balance += amount;
        }
    }
}
