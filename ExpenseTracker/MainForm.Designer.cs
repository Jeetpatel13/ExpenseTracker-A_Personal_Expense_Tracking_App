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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(792, 86);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Personal Expense Tracker";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(30, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(506, 37);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and monitor your daily expenses";
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.FromArgb(219, 234, 254);
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(30, 64, 175);
            lblTotal.Location = new Point(30, 110);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(497, 65);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total Expenses: $0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            lblCount.BackColor = Color.FromArgb(220, 252, 231);
            lblCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(22, 101, 52);
            lblCount.Location = new Point(515, 110);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(473, 65);
            lblCount.TabIndex = 3;
            lblCount.Text = "Total Transactions: 0";
            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(30, 200);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(233, 37);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Filter by Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(269, 197);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(220, 45);
            cmbCategory.TabIndex = 5;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dgvExpenses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvExpenses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvExpenses.ColumnHeadersHeight = 46;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Location = new Point(30, 245);
            dgvExpenses.MultiSelect = false;
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowHeadersWidth = 82;
            dgvExpenses.RowTemplate.Height = 35;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(940, 310);
            dgvExpenses.TabIndex = 6;
            // 
            // btnAddExpense
            // 
            btnAddExpense.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddExpense.BackColor = Color.FromArgb(37, 99, 235);
            btnAddExpense.FlatAppearance.BorderSize = 0;
            btnAddExpense.FlatStyle = FlatStyle.Flat;
            btnAddExpense.ForeColor = Color.White;
            btnAddExpense.Location = new Point(30, 580);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(220, 45);
            btnAddExpense.TabIndex = 7;
            btnAddExpense.Text = "+ Add Expense";
            btnAddExpense.UseVisualStyleBackColor = false;
            // 
            // btnDeleteExpense
            // 
            btnDeleteExpense.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteExpense.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteExpense.FlatAppearance.BorderSize = 0;
            btnDeleteExpense.FlatStyle = FlatStyle.Flat;
            btnDeleteExpense.ForeColor = Color.White;
            btnDeleteExpense.Location = new Point(270, 580);
            btnDeleteExpense.Name = "btnDeleteExpense";
            btnDeleteExpense.Size = new Size(220, 45);
            btnDeleteExpense.TabIndex = 8;
            btnDeleteExpense.Text = "Delete Expense";
            btnDeleteExpense.UseVisualStyleBackColor = false;
            // 
            // btnViewReceipt
            // 
            btnViewReceipt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnViewReceipt.BackColor = Color.FromArgb(15, 118, 110);
            btnViewReceipt.FlatAppearance.BorderSize = 0;
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.ForeColor = Color.White;
            btnViewReceipt.Location = new Point(510, 580);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Size = new Size(220, 45);
            btnViewReceipt.TabIndex = 9;
            btnViewReceipt.Text = "View Receipt";
            btnViewReceipt.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.BackColor = Color.FromArgb(71, 85, 105);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(750, 580);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(220, 45);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1000, 650);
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
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1018, 697);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Expense Tracker";
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}