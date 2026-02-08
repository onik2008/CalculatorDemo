using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Ledger<IncomeTransaction> incomeLedger = new Ledger<IncomeTransaction>();

        IncomeTransaction income = new IncomeTransaction(1, 500, "Petty Cash Refill", "Main Cash");

        incomeLedger.AddEntry(income);

        Ledger<ExpenseTransaction> expenseLedger = new Ledger<ExpenseTransaction>();

        ExpenseTransaction e1 = new ExpenseTransaction(2, 20, "Stationery Purchase", "Office");

        ExpenseTransaction e2 = new ExpenseTransaction(3, 15, "Team Snacks", "Food");

        expenseLedger.AddEntry(e1);
        expenseLedger.AddEntry(e2);

        double totalIncome = incomeLedger.CalculateTotal();
        double totalExpense = expenseLedger.CalculateTotal();
        double balance = totalIncome - totalExpense;

        Console.WriteLine("Total Income : $" + totalIncome);
        Console.WriteLine("Total Expense: $" + totalExpense);
        Console.WriteLine("Net Balance  : $" + balance);

        Console.WriteLine("\n--- Transaction Summary ---");

        List<Transaction> allTransactions = new List<Transaction>();
        allTransactions.Add(income);
        allTransactions.Add(e1);
        allTransactions.Add(e2);

        for (int i = 0; i < allTransactions.Count; i++)
        {
            allTransactions[i].GetSummary();
        }
    }
}
