using System.Collections.Generic;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Interfaces
{
    public interface ITransactionRepository
    {
        void Add(Transaction transaction);
        IEnumerable<Transaction> GetAll();
    }
}
