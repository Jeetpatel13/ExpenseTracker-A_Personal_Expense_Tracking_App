using System.Drawing;
using System.Windows.Forms;

namespace ExpenseTracker
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblTotal;
        private Label lblCount;
        private Label lblCategory;

        private ComboBox cmbCategory;
        private DataGridView dgvExpenses;

        private Button btnAddExpense;
        private Button btnDeleteExpense;
        private Button btnViewReceipt;
        private Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblTotal = new Label();
            lblCount = new Label();
            lblCategory = new Label();

            cmbCategory = new ComboBox();
            dgvExpenses = new DataGridView();

            btnAddExpense = new Button();
            btnDeleteExpense = new Button();
            btnViewReceipt = new Button();
            btnRefresh = new Button();

            SuspendLayout();

            // Main Form
            Text = "Personal Expense Tracker";
            ClientSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(1018, 697);

            // Title
            lblTitle.Text = "Personal Expense Tracker";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;

            // Subtitle
            lblSubtitle.Text = "Manage and monitor your daily expenses";
            lblSubtitle.Location = new Point(30, 70);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.AutoSize = true;

            // Total expenses
            lblTotal.Text = "Total Expenses: $0.00";
            lblTotal.Location = new Point(30, 110);
            lblTotal.Size = new Size(450, 65);
            lblTotal.BackColor = Color.FromArgb(219, 234, 254);
            lblTotal.ForeColor = Color.FromArgb(30, 64, 175);
            lblTotal.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;

            // Transaction count
            lblCount.Text = "Total Transactions: 0";
            lblCount.Location = new Point(500, 110);
            lblCount.Size = new Size(470, 65);
            lblCount.BackColor = Color.FromArgb(220, 252, 231);
            lblCount.ForeColor = Color.FromArgb(22, 101, 52);
            lblCount.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblCount.TextAlign = ContentAlignment.MiddleCenter;

            // Category label
            lblCategory.Text = "Filter by Category:";
            lblCategory.Location = new Point(30, 200);
            lblCategory.AutoSize = true;

            // Category dropdown
            cmbCategory.Location = new Point(180, 195);
            cmbCategory.Size = new Size(220, 35);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // Expense table
            dgvExpenses.Location = new Point(30, 245);
            dgvExpenses.Size = new Size(940, 310);
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.FixedSingle;
            dgvExpenses.ReadOnly = true;
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.MultiSelect = false;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvExpenses.RowTemplate.Height = 35;

            dgvExpenses.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);
            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvExpenses.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvExpenses.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);

            // Add Expense button
            btnAddExpense.Text = "+ Add Expense";
            btnAddExpense.Location = new Point(30, 580);
            btnAddExpense.Size = new Size(220, 45);
            btnAddExpense.BackColor = Color.FromArgb(37, 99, 235);
            btnAddExpense.ForeColor = Color.White;
            btnAddExpense.FlatStyle = FlatStyle.Flat;
            btnAddExpense.FlatAppearance.BorderSize = 0;

            // Delete Expense button
            btnDeleteExpense.Text = "Delete Expense";
            btnDeleteExpense.Location = new Point(270, 580);
            btnDeleteExpense.Size = new Size(220, 45);
            btnDeleteExpense.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteExpense.ForeColor = Color.White;
            btnDeleteExpense.FlatStyle = FlatStyle.Flat;
            btnDeleteExpense.FlatAppearance.BorderSize = 0;

            // View Receipt button
            btnViewReceipt.Text = "View Receipt";
            btnViewReceipt.Location = new Point(510, 580);
            btnViewReceipt.Size = new Size(220, 45);
            btnViewReceipt.BackColor = Color.FromArgb(15, 118, 110);
            btnViewReceipt.ForeColor = Color.White;
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.FlatAppearance.BorderSize = 0;

            // Refresh button
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(750, 580);
            btnRefresh.Size = new Size(220, 45);
            btnRefresh.BackColor = Color.FromArgb(71, 85, 105);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;

            btnAddExpense.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteExpense.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnViewReceipt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Add controls to form
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTotal);
            Controls.Add(lblCount);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(dgvExpenses);
            Controls.Add(btnAddExpense);
            Controls.Add(btnDeleteExpense);
            Controls.Add(btnViewReceipt);
            Controls.Add(btnRefresh);

            Name = "MainForm";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}