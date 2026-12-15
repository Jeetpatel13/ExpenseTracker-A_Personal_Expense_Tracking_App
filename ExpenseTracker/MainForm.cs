namespace ExpenseTracker
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            btnTestAddExpense.Click += btnTestAddExpense_Click;
        }


        private void btnTestAddExpense_Click(object sender, EventArgs e)
        {
            ExpenseManager manager = new ExpenseManager();

            using (AddExpenseForm form = new AddExpenseForm(manager))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Expense added successfully!");
                }
            }
        }
    }
}
