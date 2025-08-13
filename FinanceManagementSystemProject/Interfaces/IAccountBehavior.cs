namespace FinanceManagementSystem.Interfaces
{
    public interface IAccountBehavior
    {
        void ApplyTransaction(Account account, decimal amount);
    }
}
