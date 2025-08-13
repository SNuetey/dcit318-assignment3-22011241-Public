using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Interfaces
{
    public interface ITransactionProcessor
    {
        void ProcessTransaction(Transaction transaction);
    }
}
