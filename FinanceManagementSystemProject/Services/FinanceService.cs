using System;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Interfaces;

namespace FinanceManagementSystem.Services
{
    public sealed class FinanceService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly ITransactionRepository _transactionRepo;
        private readonly ITransactionProcessor _processor;

        public FinanceService(IAccountRepository accountRepo, ITransactionRepository transactionRepo, ITransactionProcessor processor)
        {
            _accountRepo = accountRepo ?? throw new ArgumentNullException(nameof(accountRepo));
            _transactionRepo = transactionRepo ?? throw new ArgumentNullException(nameof(transactionRepo));
            _processor = processor ?? throw new ArgumentNullException(nameof(processor));
        }

        public void ExecuteTransaction(int accountId, Transaction transaction)
        {
            var account = _accountRepo.GetById(accountId);
            if (account == null) throw new InvalidOperationException("Account not found.");

            account.ApplyTransaction(transaction.Amount);
            _transactionRepo.Add(transaction);
            _processor.ProcessTransaction(transaction);
        }
    }
}
