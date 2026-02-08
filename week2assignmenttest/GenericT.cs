// using System;
// using System.Collections.Generic;

// class Ledger<T> where T : Transaction
// {
//     private List<T> entries = new List<T>();

//     public void AddEntry(T entry)
//     {
//         entries.Add(entry);
//     }

//     public double CalculateTotal()
//     {
//         double total = 0;
//         for (int i = 0; i < entries.Count; i++)
//         {
//             total += entries[i].Amount;
//         }
//         return total;
//     }

//     public List<T> GetTransactionsByDate(DateTime date)
//     {
//         List<T> result = new List<T>();
//         for (int i = 0; i < entries.Count; i++)
//         {
//             if (entries[i].Date.Date == date.Date)
//             {
//                 result.Add(entries[i]);
//             }
//         }
//         return result;
//     }

//     public List<T> GetAll()
//     {
//         return entries;
//     }
// }
