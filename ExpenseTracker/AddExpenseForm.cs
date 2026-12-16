
using System;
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
            cmbCategory.Items.AddRange(ExpenseManager.Categories);

            btnBrowse.Click += btnBrowse_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            btnUploadReceipt.Click += btnUploadReceipt_Click;
            btnExtractText.Click += btnExtractText_Click;
            btnClearScan.Click += btnClearScan_Click;

            lblReceiptPath.Text = "No receipt selected";
            lblScanStatus.Text = "No receipt uploaded";
        }

 
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Title = "Select Expense Receipt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    receiptPath = dialog.FileName;
                    lblReceiptPath.Text = Path.GetFileName(receiptPath);
                }
            }
        }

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

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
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
                    Category = cmbCategory.Text,
                    Description = txtDescription.Text.Trim(),
                    Amount = amount,
                    ReceiptFile = savedReceipt
                };

                expenseManager.Add(expense);

                MessageBox.Show("Expense added successfully!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save expense: " + ex.Message);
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
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Title = "Upload Receipt for Scanning";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string savedReceipt = expenseManager.CopyReceipt(dialog.FileName);

                        scanReceiptPath = expenseManager.GetReceiptPath(savedReceipt);

                        using (Image image = Image.FromFile(scanReceiptPath))
                        {
                            picReceipt.Image?.Dispose();
                            picReceipt.Image = new Bitmap(image);
                        }

                        txtExtractedText.Clear();
                        txtAmount.Clear();

                        lblScanStatus.Text = "Receipt uploaded successfully.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Unable to upload receipt: " + ex.Message);
                    }
                }
            }
        }

        // OCR: Extract receipt text
        private void btnExtractText_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(scanReceiptPath))
            {
                MessageBox.Show("Please upload a receipt first.");
                return;
            }

            string tempPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString() + ".png");

            try
            {
                btnExtractText.Enabled = false;
                lblScanStatus.Text = "Detecting text...";

                IronTesseract ocr = new IronTesseract();

                
                OcrResult fullResult = ocr.Read(scanReceiptPath);

              
                using (Bitmap original = new Bitmap(scanReceiptPath))
                {
                    int x = (int)(original.Width * 0.25);
                    int y = (int)(original.Height * 0.58);
                    int width = (int)(original.Width * 0.70);
                    int height = (int)(original.Height * 0.10);

                    Rectangle area = new Rectangle(x, y, width, height);

                    using (Bitmap cropped = original.Clone(
                        area,
                        System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                    {
                        using (Bitmap enlarged = new Bitmap(
                            cropped.Width * 6,
                            cropped.Height * 6))
                        {
                            using (Graphics graphics = Graphics.FromImage(enlarged))
                            {
                                graphics.InterpolationMode =
                                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                                graphics.DrawImage(
                                    cropped, 0, 0,
                                    enlarged.Width, enlarged.Height);
                            }

                            enlarged.Save(
                                tempPath,
                                System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                }

                // Scan bottom section
                OcrResult bottomResult = ocr.Read(tempPath);

                string fullText = fullResult.Text;
                string bottomText = bottomResult.Text;

                txtExtractedText.Text =
                    CleanOcrText(fullText + Environment.NewLine + bottomText);

             
                string merchant = ExtractMerchant(fullText);

                if (!string.IsNullOrWhiteSpace(merchant))
                {
                    txtDescription.Text = merchant;
                }

           
                decimal amount = ExtractAmount(bottomText);

                if (amount == 0)
                {
                    amount = ExtractAmount(fullText);
                }

                if (amount > 0)
                {
                    txtAmount.Text = amount.ToString(
                        "0.00",
                        CultureInfo.CurrentCulture);

                    lblScanStatus.Text = "Receipt scanned successfully.";
                }
                else
                {
                    lblScanStatus.Text = "Total not detected.";

                    MessageBox.Show(
                        "Could not detect the total. Please enter it manually.");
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
            txtAmount.Clear();

            lblScanStatus.Text = "No receipt uploaded";
        }

        // SAVE SCANNED EXPENSE
        private void btnSaveScannedExpense_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(scanReceiptPath))
            {
                MessageBox.Show("Please upload a receipt first.");
                return;
            }

            if (!decimal.TryParse(
                txtAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid receipt total.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtExtractedText.Text))
            {
                MessageBox.Show("Please detect receipt text first.");
                return;
            }

            try
            {
                Expense expense = new Expense
                {
                    Date = dtpDate.Value.Date,
                    Category = cmbCategory.SelectedIndex != -1
                        ? cmbCategory.Text
                        : "Other",
                    Description = !string.IsNullOrWhiteSpace(txtDescription.Text)
                        ? txtDescription.Text.Trim()
                        : "Scanned receipt",
                    Amount = amount,
                    ReceiptFile = Path.GetFileName(scanReceiptPath),
                    ExtractedText = txtExtractedText.Text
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

        // Remove unnecessary OCR text
        private string CleanOcrText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "";
            }

            return string.Join(
                Environment.NewLine,
                text.Split('\n')
                    .Where(line =>
                        !line.Contains("Unlock full functionality") &&
                        !line.Contains("ironsoftware.com/csharp/ocr"))
            ).Trim();
        }

        // Detect merchant
        private string ExtractMerchant(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                string value = line.Trim();

                if (value.Equals("STAPLES", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("WALMART", StringComparison.OrdinalIgnoreCase))
                {
                    return value;
                }
            }

            return "Scanned receipt";
        }

        // Detect receipt total
        private decimal ExtractAmount(string text)
        {
            string[] lines = text.Split('\n');

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                string line = lines[i].Trim();

                if (line.ToLower().Contains("subtotal"))
                {
                    continue;
                }

                if (Regex.IsMatch(line, @"\b(total|grand\s+total|amount\s+due)\b",
                    RegexOptions.IgnoreCase))
                {
                    for (int j = i; j <= Math.Min(i + 2, lines.Length - 1); j++)
                    {
                        Match match = Regex.Match(
                            lines[j],
                            @"\$?\s*(\d+(?:,\d{3})*\.\d{2})");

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

            return 0;
        }
    }
}
