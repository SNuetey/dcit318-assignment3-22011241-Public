using System;
using FinanceManagementSystem.Interfaces;

namespace FinanceManagementSystem.Behaviors
{
    public sealed class OverdraftAccountBehavior : IAccountBehavior
    {
        public void ApplyTransaction(Account account, decimal amount)
        {
            if (account.Balance + amount < -account.OverdraftLimit)
                throw new InvalidOperationException("Overdraft limit exceeded.");
            account.Balance += amount;
        }
    }
}
