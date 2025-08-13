using System.Collections.Generic;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Interfaces;

namespace FinanceManagementSystem.Repositories
{
    public sealed class InMemoryTransactionRepository : ITransactionRepository
    {
        private readonly List<Transaction> _transactions = new();

        public void Add(Transaction transaction) => _transactions.Add(transaction);

        public IEnumerable<Transaction> GetAll() => _transactions;
    }
}
