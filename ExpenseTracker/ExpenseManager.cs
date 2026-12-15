using System;
using System.Collections.Generic;
using System.Globalization;


namespace ExpenseTracker
{
    public class ExpenseManager
    {
        private List<Expense> expenses = new List<Expense>();
        private string filePath;
        private string receiptsFolder;

        public ExpenseManager()
        {
            //string folder = AppDomain.CurrentDomain.BaseDirectory;
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            filePath = Path.Combine(folder, "expenses.txt");
            receiptsFolder = Path.Combine(folder, "Receipts");
        }

        public List<Expense> GetAll()
        {
            return expenses;
        }

        public static readonly string[] Categories =
              { "Food", "Groceries", "Transportation", "Shopping", "Entertainment", "Bills", "Health", "Other" };


        public List<Expense> GetByCategory(string category)
        {
            if (category == "All")
            {
                return expenses;
            }

            List<Expense> result = new List<Expense>();
            foreach (Expense e in expenses)
            {
                if (e.Category == category)
                {
                    result.Add(e);
                }
            }
            return result;
        }

        
        private int GetNextId()
        {
            int highest = 0;
            foreach (Expense e in expenses)
            {
                if (e.Id > highest)
                {
                    highest = e.Id;
                }
            }
            return highest + 1;
        }

        public void Add(Expense e)
        {
            e.Id = GetNextId();   
            expenses.Add(e);
            SaveToFile();
        }

     
        public void Update(Expense edited)
        {
            foreach (Expense e in expenses)
            {
                if (e.Id == edited.Id)
                {
                    e.Date = edited.Date;
                    e.Category = edited.Category;
                    e.Description = edited.Description;
                    e.Amount = edited.Amount;
                    e.ReceiptFile = edited.ReceiptFile;
                    break;
                }
            }

            SaveToFile();
        }

        public void Remove(Expense e)
        {
            
            if (e.ReceiptFile != "")
            {
                string path = GetReceiptPath(e.ReceiptFile);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            expenses.Remove(e);
            SaveToFile();
        }

        public decimal TotalAll()
        {
            decimal total = 0;
            foreach (Expense e in expenses)
            {
                total += e.Amount;
            }
            return total;
        }

        public decimal TotalByCategory(string category)
        {
            decimal total = 0;
            foreach (Expense e in expenses)
            {
                if (e.Category == category)
                {
                    total += e.Amount;
                }
            }
            return total;
        }

        
        public string CopyReceipt(string sourcePath)
        {
            Directory.CreateDirectory(receiptsFolder);
            string newName = "receipt_" + DateTime.Now.Ticks + Path.GetExtension(sourcePath);
            File.Copy(sourcePath, Path.Combine(receiptsFolder, newName));
            return newName;
        }

        public string GetReceiptPath(string fileName)
        {
            return Path.Combine(receiptsFolder, fileName);
        }

        public void LoadFromFile()
        {
            expenses.Clear();

            if (!File.Exists(filePath))
            {
                return;   
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');

                
                if (parts.Length != 6)
                {
                    continue;
                }

                Expense e = new Expense();
                e.Id = int.Parse(parts[0]);
                e.Date = DateTime.Parse(parts[1]);
                e.Category = parts[2];
                e.Description = parts[3];
                e.Amount = decimal.Parse(parts[4], CultureInfo.InvariantCulture);
                e.ReceiptFile = parts[5];

                expenses.Add(e);
            }
        }

        public void SaveToFile()
        {
            List<string> lines = new List<string>();
            foreach (Expense e in expenses)
            {
                lines.Add(e.ToFileLine());
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}
