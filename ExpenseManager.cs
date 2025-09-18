using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Expenses_Calculation
{
    public class ExpenseManager
    {
        public List<Expense> Expenses { get; private set; }

        public ExpenseManager()
        {
            Expenses = new List<Expense>();
        }

        public void AddExpense(string name, decimal price, DateTime date)
        {
            int nextNumber = Expenses.Count + 1;
            Expense newExpense = new Expense(nextNumber, name, price, date);
            Expenses.Add(newExpense);
        }

        public void DeleteExpense(int index)
        {
            if (index >= 0 && index < Expenses.Count)
            {
                Expenses.RemoveAt(index);
                RenumberExpenses();
            }
        }

        public decimal CalculateTotal()
        {
            return Expenses.Sum(e => e.Price);
        }

        public void RenumberExpenses()
        {
            for (int i = 0; i < Expenses.Count; i++)
            {
                Expenses[i].ItemNumber = i + 1;
            }
        }

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Item Number".PadRight(19) + "Item Name".PadRight(23) + "Price".PadRight(13) + "Date".PadRight(15));
                writer.WriteLine("-------------------------------------------------------------------------");

                foreach (var exp in Expenses)
                {
                    string line = exp.ItemNumber.ToString().PadRight(16) + "|".PadRight(3)
                                + exp.ItemName.PadRight(20) + "|".PadRight(3)
                                + exp.Price.ToString().PadRight(10) + "|".PadRight(3)
                                + exp.Date.ToString("dd/MM/yyyy").PadRight(15);

                    writer.WriteLine(line);
                }
            }
        }
    }
}
