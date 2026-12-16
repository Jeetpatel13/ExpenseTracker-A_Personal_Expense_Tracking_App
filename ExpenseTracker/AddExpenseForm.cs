
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using IronOcr;

namespace ExpenseTracker
{
    public partial class AddExpenseForm : Form
    {
        private ExpenseManager expenseManager;
        private string receiptPath = "";
        private string scanReceiptPath = "";

        public AddExpenseForm()
        {
            InitializeComponent();

            expenseManager = new ExpenseManager();
            expenseManager.LoadFromFile();

            SetupForm();

        }

        public AddExpenseForm(ExpenseManager manager)
        {
            InitializeComponent();

            expenseManager = manager;

            SetupForm();
        }

        private void SetupForm()
        {

            //btnSaveScannedExpense.Click += btnSaveScannedExpense_Click;
            // Add expense categories
            cmbCategory.Items.AddRange(ExpenseManager.Categories);

            cmbCategory.SelectedIndex = -1;



            // Connect button events
            btnBrowse.Click += btnBrowse_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            btnUploadReceipt.Click += btnUploadReceipt_Click;
            btnExtractText.Click += btnExtractText_Click;
            btnClearScan.Click += btnClearScan_Click;

            lblReceiptPath.Text = "No receipt selected";
            lblScanStatus.Text = "No receipt uploaded";
        }

        // MANUAL ENTRY: Upload receipt
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Title = "Select Expense Receipt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    receiptPath = dialog.FileName;
                    lblReceiptPath.Text = Path.GetFileName(receiptPath);
                }
            }
        }

        // MANUAL ENTRY: Save expense
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please enter a description.");
                return;
            }

            if (!decimal.TryParse(
                txtAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            string savedReceipt = "";

            try
            {
                if (!string.IsNullOrEmpty(receiptPath))
                {
                    savedReceipt = expenseManager.CopyReceipt(receiptPath);
                }

                Expense expense = new Expense
                {
                    Date = dtpDate.Value.Date,
                    Category = cmbCategory.SelectedItem.ToString(),
                    Description = txtDescription.Text.Trim(),
                    Amount = amount,
                    ReceiptFile = savedReceipt
                };

                expenseManager.Add(expense);

                MessageBox.Show(
                    "Expense added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save expense: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CANCEL
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OCR: Upload receipt
        private void btnUploadReceipt_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Title = "Upload Receipt for Scanning";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Save receipt inside the Receipts folder
                        string savedReceipt = expenseManager.CopyReceipt(dialog.FileName);

                        // Get the saved receipt location
                        scanReceiptPath = expenseManager.GetReceiptPath(savedReceipt);

                        // Display receipt image
                        using (Image image = Image.FromFile(scanReceiptPath))
                        {
                            picReceipt.Image?.Dispose();
                            picReceipt.Image = new Bitmap(image);
                        }

                        txtExtractedText.Clear();

                        lblScanStatus.Text =
                            "Receipt uploaded and saved successfully.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to upload receipt: " + ex.Message,
                            "Upload Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // OCR: Detect text using IronOCR
        private void btnExtractText_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(scanReceiptPath))
            {
                MessageBox.Show("Please upload a receipt first.");
                return;
            }

            try
            {
                lblScanStatus.Text = "Detecting text...";
                btnExtractText.Enabled = false;

                IronTesseract ocr = new IronTesseract();

                OcrResult result = ocr.Read(scanReceiptPath);

                txtExtractedText.Text = result.Text;

                if (string.IsNullOrWhiteSpace(result.Text))
                {
                    lblScanStatus.Text = "No text detected.";

                    MessageBox.Show(
                        "No text could be detected. Try a clearer receipt image.");
                }
                else
                {
                    lblScanStatus.Text = "Text detected successfully.";
                }
            }
            catch (Exception ex)
            {
                lblScanStatus.Text = "OCR failed.";

                MessageBox.Show(
                    "Unable to scan receipt: " + ex.Message,
                    "OCR Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnExtractText.Enabled = true;
            }
        }

        // OCR: Clear receipt
        private void btnClearScan_Click(object sender, EventArgs e)
        {
            scanReceiptPath = "";

            picReceipt.Image?.Dispose();
            picReceipt.Image = null;

            txtExtractedText.Clear();

            lblScanStatus.Text = "No receipt uploaded";
        }

        private void btnSaveScannedExpense_Click(object sender, EventArgs e)
        {
            {
                if (string.IsNullOrEmpty(scanReceiptPath))
                {
                    MessageBox.Show("Please upload a receipt first.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtExtractedText.Text))
                {
                    MessageBox.Show("Please detect receipt text first.");
                    return;
                }

                // Prevent multiple clicks while saving
                btnSaveScannedExpense.Enabled = false;

                try
                {
                    Expense expense = new Expense
                    {
                        Date = DateTime.Today,
                        Category = "Other",
                        Description = "Scanned receipt",
                        Amount = 0,
                        ReceiptFile = Path.GetFileName(scanReceiptPath),
                        ExtractedText = txtExtractedText.Text.Trim()
                    };

                    expenseManager.Add(expense);

                    MessageBox.Show("Scanned receipt saved successfully!");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    btnSaveScannedExpense.Enabled = true;
                    MessageBox.Show("Unable to save receipt: " + ex.Message);
                }
            }
        }
    }
}
