using System;

namespace Expenses_Calculation
{
    public class Expense
    {
        public int ItemNumber { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }

        public Expense(int itemNumber, string itemName, decimal price, DateTime date)
        {
            ItemNumber = itemNumber;
            ItemName = itemName;
            Price = price;
            Date = date;
        }
    }
}
