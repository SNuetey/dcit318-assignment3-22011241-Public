using System;

namespace FinanceManagementSystem.Models
{
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(int id, string owner, decimal initialBalance)
            : base(id, owner, initialBalance, 0, null!)
        {
        }

        public override void ApplyTransaction(decimal amount)
        {
            if (amount < 0 && Math.Abs(amount) > Balance)
            {
                Console.WriteLine("Insufficient funds");
            }
            else
            {
                Balance += amount;
                Console.WriteLine($"Updated balance: {Balance}");
            }
        }
    }
}
