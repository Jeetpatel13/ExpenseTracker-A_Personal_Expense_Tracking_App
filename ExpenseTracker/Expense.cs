using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ExpenseTracker
{
    public class Expense
    {
        public DateTime Date { get; set; }
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string ReceiptFile { get; set; } = "";

        public int Id { get; set; }

        public string ExtractedText { get; set; } = "";

        public string ToFileLine()
        {
            return Id + "," + Date.ToString("yyyy-MM-dd") + "," + Category + "," + Description + ","
                 + Amount.ToString("0.00") + "," + ReceiptFile;
        }
    }
}
