using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;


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
                    e.ExtractedText = edited.ExtractedText;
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

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            List<Expense> loadedExpenses =
                JsonSerializer.Deserialize<List<Expense>>(json);

            if (loadedExpenses != null)
            {
                expenses.AddRange(loadedExpenses);
            }
        }

        public void SaveToFile()
        {
            {
                string json = JsonSerializer.Serialize(
                    expenses,
                    new JsonSerializerOptions { WriteIndented = true }
                );

                File.WriteAllText(filePath, json);
            }
        }
    }
}
