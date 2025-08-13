using System.Collections.Generic;
using System.Linq;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Interfaces;

namespace FinanceManagementSystem.Repositories
{
    public sealed class InMemoryAccountRepository : IAccountRepository
    {
        private readonly List<Account> _accounts = new();

        public void Add(Account account) => _accounts.Add(account);

        public Account? GetById(int id) => _accounts.FirstOrDefault(a => a.Id == id);

        public IEnumerable<Account> GetAll() => _accounts;
    }
}
