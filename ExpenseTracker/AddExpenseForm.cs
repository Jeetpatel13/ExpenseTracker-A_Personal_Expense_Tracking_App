using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
                string cleanedText = CleanOcrText(result.Text);
                MessageBox.Show(cleanedText, "OCR Result");

                txtExtractedText.Text = cleanedText;

                if (string.IsNullOrWhiteSpace(cleanedText))
                {
                    lblScanStatus.Text = "No text detected.";

                    MessageBox.Show(
                        "No text could be detected. Try a clearer receipt image.");
                }
                else
                {
                    string merchant = ExtractMerchant(cleanedText);
                    decimal parsedAmount = ExtractAmount(cleanedText);

                    if (!string.IsNullOrWhiteSpace(merchant))
                    {
                        txtDescription.Text = merchant;
                    }

                    if (parsedAmount > 0)
                    {
                        txtAmount.Text = parsedAmount.ToString("0.00", CultureInfo.CurrentCulture);
                    }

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

            try
            {
                string cleanedText = CleanOcrText(txtExtractedText.Text);
                string merchant = ExtractMerchant(cleanedText);
                decimal parsedAmount = ExtractAmount(cleanedText);

                string description = !string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? txtDescription.Text.Trim()
                    : (!string.IsNullOrWhiteSpace(merchant) ? merchant : "Scanned receipt");

                decimal amountToSave = parsedAmount;
                if (decimal.TryParse(
                    txtAmount.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal manualAmount) && manualAmount > 0)
                {
                    amountToSave = manualAmount;
                }

                string category = cmbCategory.SelectedIndex != -1
                    ? cmbCategory.SelectedItem.ToString()
                    : "Other";

                Expense expense = new Expense
                {
                    Date = dtpDate.Value.Date,
                    Category = category,
                    Description = description,
                    Amount = amountToSave,
                    ReceiptFile = Path.GetFileName(scanReceiptPath),
                    ExtractedText = ExtractSummaryItems(cleanedText)
                };

                expenseManager.Add(expense);

                MessageBox.Show("Scanned receipt saved successfully!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save receipt: " + ex.Message);
            }
        }

        private string CleanOcrText(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return "";
            }

            string[] lines = rawText
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                .Where(line =>
                    !line.Contains("Unlock full functionality") &&
                    !line.Contains("ironsoftware.com/csharp/ocr"))
                .ToArray();

            return string.Join(Environment.NewLine, lines).Trim();
        }

        private string ExtractMerchant(string text)
        {
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                int letterCount = line.Count(char.IsLetter);

                if (letterCount >= 3 && !line.ToLowerInvariant().StartsWith("store "))
                {
                    return line.Length > 40 ? line.Substring(0, 40).Trim() : line;
                }
            }

            return "";
        }

        private decimal ExtractAmount(string text)
        {
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines.Reverse())
            {
                string lower = line.ToLowerInvariant();
                if (lower.Contains("total") && !lower.Contains("subtotal"))
                {
                    Match totalMatch = Regex.Match(line, @"(\d+\.\d{2})");
                    if (totalMatch.Success &&
                        decimal.TryParse(totalMatch.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal totalVal))
                    {
                        return totalVal;
                    }
                }
            }

            decimal itemSum = 0m;
            foreach (string rawLine in lines)
            {
                string line = Regex.Replace(rawLine.Trim(), @"\s+", " ");
                string lower = line.ToLowerInvariant();

                if (lower.Contains("subtotal") || lower.Contains("tax") ||
                    lower.Contains("change") || lower.Contains("cash") ||
                    lower.Contains("debit") || lower.Contains("credit") ||
                    lower.Contains("visa") || lower.Contains("mastercard"))
                {
                    continue;
                }

                Match priceMatch = Regex.Match(line, @"(\d+\.\d{2})\s*,?$");
                if (priceMatch.Success &&
                    decimal.TryParse(priceMatch.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal priceVal))
                {
                    itemSum += priceVal;
                }
            }

            return itemSum;
        }

        private string ExtractSummaryItems(string text)
        {
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            List<string> items = new List<string>();

            foreach (string rawLine in lines)
            {
                string line = Regex.Replace(rawLine.Trim(), @"\s+", " ");
                if (string.IsNullOrWhiteSpace(line) || !line.Any(char.IsLetterOrDigit))
                {
                    continue;
                }

                Match priceMatch = Regex.Match(line, @"(\d+\.\d{2})\s*,?$");
                if (priceMatch.Success)
                {
                    string price = priceMatch.Groups[1].Value;
                    string itemName = line.Substring(0, priceMatch.Index).Trim();
                    itemName = Regex.Replace(itemName, @"\(\d+\)\s*\d+\.\d{2}$", "").Trim();

                    if (!string.IsNullOrWhiteSpace(itemName))
                    {
                        items.Add($"{itemName} (${price})");
                    }
                    else
                    {
                        items.Add($"${price}");
                    }
                }
                else
                {
                    items.Add(line);
                }
            }

            return items.Count > 0 ? string.Join(" | ", items) : "No text detected";
        }
    }
}