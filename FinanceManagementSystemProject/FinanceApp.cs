using System;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Repositories;
using FinanceManagementSystem.Behaviors;
using FinanceManagementSystem.Processors;
using FinanceManagementSystem.Services;

namespace FinanceManagementSystem
{
    public sealed class FinanceApp
    {
        private readonly IAccountRepository _accountRepo;
        private readonly ITransactionRepository _transactionRepo;

        public FinanceApp()
        {
            _accountRepo = new InMemoryAccountRepository();
            _transactionRepo = new InMemoryTransactionRepository();
        }

        public void Run()
        {
            Console.WriteLine("=== Finance Management System Simulation ===");

            // Create accounts
            var savings = new SavingsAccount(1, "Alice", 5000m);
            var overdraft = new SpecializedAccount(2, "Bob", 2000m, 500m, new OverdraftAccountBehavior());

            _accountRepo.Add(savings);
            _accountRepo.Add(overdraft);

            // Create services
            var financeService = new FinanceService(_accountRepo, _transactionRepo, new MobileMoneyProcessor());

            // Execute transactions
            financeService.ExecuteTransaction(1, new Transaction(1, "Salary", 1500m));
            financeService.ExecuteTransaction(2, new Transaction(2, "Groceries", -300m));

            // Show all accounts
            Console.WriteLine("\nAccounts Summary:");
            foreach (var acc in _accountRepo.GetAll())
            {
                Console.WriteLine($"ID: {acc.Id}, Owner: {acc.Owner}, Balance: {acc.Balance:C}");
            }

            // Show all transactions
            Console.WriteLine("\nTransactions:");
            foreach (var tx in _transactionRepo.GetAll())
            {
                Console.WriteLine($"ID: {tx.Id}, Category: {tx.Category}, Amount: {tx.Amount:C}");
            }
        }
    }
}
