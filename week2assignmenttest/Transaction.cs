using System;

interface IReportable
{
    void GetSummary();
}
abstract class Transaction : IReportable
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public double Amount { get; set; }
    public string Description { get; set;} 

    public Transaction()
    {
        Date = DateTime.Now;
    }

    public abstract void GetSummary();
}
class IncomeTransaction : Transaction
{
    public string Source { get; set; }

    public IncomeTransaction(int id, double amount, string description, string source)
    {
        Id = id;
        Amount = amount;
        Description = description;
        Source = source;
    }

    public override void GetSummary()
    {
        Console.WriteLine($"Income | Amount: ${Amount} | Source: {Source} | Desc: {Description} | Date: {Date}");
    }
}
class ExpenseTransaction : Transaction
{
    public string Category { get; set; }

    public ExpenseTransaction(int id, double amount, string description, string category)
    {
        Id = id;
        Amount = amount;
        Description = description;
        Category = category;
    }

    public override void GetSummary()
    {
        Console.WriteLine($"Expense | Amount: ${Amount} | Category: {Category} | Desc: {Description} | Date: {Date}");
    }
}
class Ledger<T> where T : Transaction
{
    internal List<T> entries = new List<T>();

    public void AddEntry(T entry)
    {
        entries.Add(entry);
    }

    public double CalculateTotal()
    {
        double total = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            total += entries[i].Amount;
        }
        return total;
    }

    public List<T> GetTransactionsByDate(DateTime date)
    {
        List<T> result = new List<T>();
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Date.Date == date.Date)
            {
                result.Add(entries[i]);
            }
        }
        return result;
    }

    public List<T> GetAll()
    {
        return entries;
    }
}
