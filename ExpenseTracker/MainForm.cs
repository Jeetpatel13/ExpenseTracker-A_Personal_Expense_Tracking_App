using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public partial class MainForm : Form
    {
        private readonly ExpenseManager manager = new ExpenseManager();



        public MainForm()
        {
            InitializeComponent();

            SetupTable();

            // Add categories to dropdown
            cmbCategory.Items.Add("All");
            cmbCategory.Items.AddRange(ExpenseManager.Categories);
            cmbCategory.SelectedIndex = 0;

            // Connect events
            btnAddExpense.Click += btnAddExpense_Click;
            btnDeleteExpense.Click += btnDeleteExpense_Click;
            btnViewReceipt.Click += btnViewReceipt_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbCategory.SelectedIndexChanged +=
                cmbCategory_SelectedIndexChanged;

            LoadExpenses();
        }

        // Create table columns
        private void SetupTable()
        {
            dgvExpenses.Columns.Clear();

            dgvExpenses.Columns.Add("Id", "ID");
            dgvExpenses.Columns.Add("Date", "Date");
            dgvExpenses.Columns.Add("Category", "Category");
            dgvExpenses.Columns.Add("Description", "Description");
            dgvExpenses.Columns.Add("Amount", "Amount");
            dgvExpenses.Columns.Add("Receipt", "Receipt");

            dgvExpenses.Columns["Id"].FillWeight = 40;
            dgvExpenses.Columns["Description"].FillWeight = 180;
        }

        // Load saved expenses
        private void LoadExpenses()
        {
            try
            {
                manager.LoadFromFile();
                DisplayExpenses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load expenses: " + ex.Message);
            }
        }

        // Display expenses based on selected category
        private void DisplayExpenses()
        {
            string category =
                cmbCategory.SelectedItem?.ToString() ?? "All";

            List<Expense> expenses =
                manager.GetByCategory(category);

            dgvExpenses.Rows.Clear();

            decimal total = 0;

            foreach (Expense expense in expenses)
            {
                int rowIndex = dgvExpenses.Rows.Add(
                    expense.Id,
                    expense.Date.ToString("yyyy-MM-dd"),
                    expense.Category,
                    expense.Description,
                    expense.Amount.ToString("C2"),
                    string.IsNullOrWhiteSpace(expense.ReceiptFile)
                        ? "No"
                        : "Yes"
                );

                dgvExpenses.Rows[rowIndex].Tag = expense;

                total += expense.Amount;
            }
            lblTotal.Text = "Total Expenses:" +
                manager.TotalAll().ToString("C2");

            lblCount.Text = "Total Transactions: " +
                expenses.Count;

            dgvExpenses.ClearSelection();
        }

        // Get selected expense
        private Expense? GetSelectedExpense()
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an expense first.");
                return null;
            }

            return dgvExpenses.SelectedRows[0].Tag as Expense;
        }

        // Open Add Expense form
        private void btnAddExpense_Click(object? sender, EventArgs e)
        {
            try
            {
                using (AddExpenseForm form =
                    new AddExpenseForm(manager))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        cmbCategory.SelectedIndex = 0;
                        DisplayExpenses();

                        MessageBox.Show(
                            "Expense added successfully!");
                    }
                    else
                    {
                        DisplayExpenses();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add expense: " + ex.Message);
            }
        }

        // Delete selected expense
        private void btnDeleteExpense_Click(object? sender, EventArgs e)
        {
            Expense? selectedExpense = GetSelectedExpense();

            if (selectedExpense == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this expense?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    manager.Remove(selectedExpense);

                    DisplayExpenses();

                    MessageBox.Show(
                        "Expense deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to delete expense: " + ex.Message);
                }
            }
        }

        // View selected expense receipt
        private void btnViewReceipt_Click(object? sender, EventArgs e)
        {
            Expense? selectedExpense = GetSelectedExpense();

            if (selectedExpense == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(
                selectedExpense.ReceiptFile))
            {
                MessageBox.Show(
                    "This expense does not have a receipt.");
                return;
            }

            string receiptPath = manager.GetReceiptPath(
                selectedExpense.ReceiptFile);

            if (!File.Exists(receiptPath))
            {
                MessageBox.Show("Receipt file not found.");
                return;
            }

            try
            {
                using (ReceiptForm form =
                    new ReceiptForm(receiptPath))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open receipt: " + ex.Message);
            }
        }

        // Filter expenses
        private void cmbCategory_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            DisplayExpenses();
        }

        // Refresh expenses
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadExpenses();
        }
    }
}