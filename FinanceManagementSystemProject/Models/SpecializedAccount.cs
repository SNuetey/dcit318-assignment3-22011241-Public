namespace FinanceManagementSystem.Models
{
    public sealed class SpecializedAccount : Account
    {
        public SpecializedAccount(int id, string owner, decimal initialBalance, decimal overdraftLimit, Interfaces.IAccountBehavior behavior)
            : base(id, owner, initialBalance, overdraftLimit, behavior) { }
    }
}
