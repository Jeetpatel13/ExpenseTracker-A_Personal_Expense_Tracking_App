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
            if (string.IsNullOrEmpty(scanReceiptPath) ||
                !File.Exists(scanReceiptPath))
            {
                MessageBox.Show("Please upload a receipt first.");
                return;
            }

            string tempPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString() + ".png");

            try
            {
                lblScanStatus.Text = "Detecting text...";
                btnExtractText.Enabled = false;

                IronTesseract ocr = new IronTesseract();

                // Scan the complete receipt
                OcrResult fullResult = ocr.Read(scanReceiptPath);
                string fullText = fullResult.Text;

                // Crop only the TOTAL area
                using (Bitmap original = new Bitmap(scanReceiptPath))
                {
                    int x = (int)(original.Width * 0.25);
                    int y = (int)(original.Height * 0.58);
                    int width = (int)(original.Width * 0.50);
                    int height = (int)(original.Height * 0.12);

                    Rectangle cropArea = new Rectangle(
                        x, y, width, height);

                    using (Bitmap cropped = original.Clone(
                        cropArea,
                        System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                    {
                        using (Bitmap enlarged = new Bitmap(
                            cropped.Width * 8,
                            cropped.Height * 8))
                        {
                            using (Graphics graphics = Graphics.FromImage(enlarged))
                            {
                                graphics.InterpolationMode =
                                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                                graphics.DrawImage(
                                    cropped,
                                    0, 0,
                                    enlarged.Width,
                                    enlarged.Height);
                            }

                            enlarged.Save(
                                tempPath,
                                System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                }

                // Scan the enlarged TOTAL area
                OcrResult totalResult = ocr.Read(tempPath);
                string totalText = totalResult.Text;

                // Display both OCR results
                string combinedText =
                    fullText +
                    Environment.NewLine +
                    "--- TOTAL AREA OCR ---" +
                    Environment.NewLine +
                    totalText;

                txtExtractedText.Text = CleanOcrText(combinedText);

                // Extract amount from the isolated total area first
                decimal parsedAmount = ExtractAmount(totalText);

                if (parsedAmount <= 0)
                {
                    parsedAmount = ExtractAmount(fullText);
                }

                string merchant = ExtractMerchant(fullText);

                if (!string.IsNullOrWhiteSpace(merchant))
                {
                    txtDescription.Text = merchant;
                }

                if (parsedAmount > 0)
                {
                    txtAmount.Text = parsedAmount.ToString(
                        "0.00",
                        CultureInfo.CurrentCulture);

                    lblScanStatus.Text = "Receipt scanned successfully.";
                }
                else
                {
                    lblScanStatus.Text = "Total not detected.";

                    MessageBox.Show(
                        "Total area OCR detected:\n\n" + totalText,
                        "Total Detection Test");
                }
            }
            catch (Exception ex)
            {
                lblScanStatus.Text = "OCR failed.";
                MessageBox.Show("Unable to scan receipt: " + ex.Message);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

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

                if (amountToSave <= 0)
                {
                    MessageBox.Show(
                        "Receipt total was not detected. Please enter the amount manually.");
                    return;
                }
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
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0m;
            }

            string[] lines = text.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries);

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                string line = lines[i].Trim();
                string lower = line.ToLowerInvariant();

                if (lower.Contains("subtotal"))
                {
                    continue;
                }

                if (Regex.IsMatch(
                    lower,
                    @"\b(grand\s+total|amount\s+due|balance\s+due|total)\b"))
                {
                    // Check this line and the next two lines
                    for (int j = i; j <= Math.Min(i + 2, lines.Length - 1); j++)
                    {
                        Match match = Regex.Match(
                            lines[j],
                            @"(?<!\d)\$?\s*(\d+(?:,\d{3})*\.\d{2})(?!\d)");

                        if (match.Success)
                        {
                            string value = match.Groups[1].Value.Replace(",", "");

                            if (decimal.TryParse(
                                value,
                                NumberStyles.Number,
                                CultureInfo.InvariantCulture,
                                out decimal amount))
                            {
                                return amount;
                            }
                        }
                    }
                }
            }

            return 0m;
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