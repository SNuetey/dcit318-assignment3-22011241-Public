using System.Collections.Generic;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Interfaces
{
    public interface IAccountRepository
    {
        void Add(Account account);
        Account? GetById(int id);
        IEnumerable<Account> GetAll();
    }
}
