using System;
using System.Collections.Generic;

namespace Assignment3
{
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            // i) SavingsAccount with initial balance 1000
            var account = new SavingsAccount("ACC-1001", 1000m);

            // ii) Three Transaction records
            var t1 = new Transaction(1, DateTime.Now, 120m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 250m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 400m, "Entertainment");

            // iii) Processors per spec mapping
            ITransactionProcessor momo = new MobileMoneyProcessor();   // → t1
            ITransactionProcessor bank = new BankTransferProcessor();  // → t2
            ITransactionProcessor crypto = new CryptoWalletProcessor();  // → t3

            momo.Process(t1);
            bank.Process(t2);
            crypto.Process(t3);

            // iv) Apply each transaction to the SavingsAccount
            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            // v) Store transactions
            _transactions.AddRange(new[] { t1, t2, t3 });

            // Optional: small summary
            Console.WriteLine("\n--- Summary ---");
            Console.WriteLine($"Final Balance: {account.Balance:C}");
            Console.WriteLine($"Total Transactions: {_transactions.Count}");
        }
    }
}
