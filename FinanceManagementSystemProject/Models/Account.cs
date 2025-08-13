using System;
using FinanceManagementSystem.Interfaces;

namespace FinanceManagementSystem.Models
{
    public abstract class Account
    {
        public int Id { get; }
        public string Owner { get; }
        public decimal Balance { get; protected set; }
        public decimal OverdraftLimit { get; protected set; }
        private readonly IAccountBehavior _behavior;

        protected Account(int id, string owner, decimal initialBalance, decimal overdraftLimit, IAccountBehavior behavior)
        {
            if (string.IsNullOrWhiteSpace(owner)) throw new ArgumentException("Owner cannot be empty.");
            if (initialBalance < 0) throw new ArgumentException("Initial balance cannot be negative.");
            if (overdraftLimit < 0) throw new ArgumentException("Overdraft limit cannot be negative.");

            Id = id;
            Owner = owner;
            Balance = initialBalance;
            OverdraftLimit = overdraftLimit;
            _behavior = behavior;
        }

        public virtual void ApplyTransaction(decimal amount) => _behavior.ApplyTransaction(this, amount);
    }
}
