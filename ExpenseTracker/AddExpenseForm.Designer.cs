namespace ExpenseTracker
{
    partial class AddExpenseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabExpense = new TabControl();
            tabManual = new TabPage();
            lblManualHeading = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            lblReceiptPath = new Label();
            btnBrowse = new Button();
            lblReceipt = new Label();
            txtAmount = new TextBox();
            lblAmount = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            tabScan = new TabPage();
            btnSaveScannedExpense = new Button();
            lblScanHeading = new Label();
            lblScanStatus = new Label();
            btnClearScan = new Button();
            btnExtractText = new Button();
            txtExtractedText = new TextBox();
            lblExtractedTitle = new Label();
            picReceipt = new PictureBox();
            lblPreviewTitle = new Label();
            btnUploadReceipt = new Button();
            lblUploadTitle = new Label();
            lblScanInstructions = new Label();
            tabExpense.SuspendLayout();
            tabManual.SuspendLayout();
            tabScan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picReceipt).BeginInit();
            SuspendLayout();
            // 
            // tabExpense
            // 
            tabExpense.Controls.Add(tabManual);
            tabExpense.Controls.Add(tabScan);
            tabExpense.Location = new Point(0, 2);
            tabExpense.Name = "tabExpense";
            tabExpense.SelectedIndex = 0;
            tabExpense.Size = new Size(800, 447);
            tabExpense.TabIndex = 0;
            // 
            // tabManual
            // 
            tabManual.Controls.Add(lblManualHeading);
            tabManual.Controls.Add(btnCancel);
            tabManual.Controls.Add(btnSave);
            tabManual.Controls.Add(lblReceiptPath);
            tabManual.Controls.Add(btnBrowse);
            tabManual.Controls.Add(lblReceipt);
            tabManual.Controls.Add(txtAmount);
            tabManual.Controls.Add(lblAmount);
            tabManual.Controls.Add(txtDescription);
            tabManual.Controls.Add(lblDescription);
            tabManual.Controls.Add(cmbCategory);
            tabManual.Controls.Add(lblCategory);
            tabManual.Controls.Add(dtpDate);
            tabManual.Controls.Add(lblDate);
            tabManual.Location = new Point(4, 29);
            tabManual.Name = "tabManual";
            tabManual.Padding = new Padding(3);
            tabManual.Size = new Size(792, 414);
            tabManual.TabIndex = 0;
            tabManual.Text = "Manual Entry";
            tabManual.UseVisualStyleBackColor = true;
            // 
            // lblManualHeading
            // 
            lblManualHeading.AutoSize = true;
            lblManualHeading.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManualHeading.Location = new Point(23, 15);
            lblManualHeading.Name = "lblManualHeading";
            lblManualHeading.Size = new Size(207, 38);
            lblManualHeading.TabIndex = 26;
            lblManualHeading.Text = "Manual receipt";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(675, 372);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(564, 372);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblReceiptPath
            // 
            lblReceiptPath.AutoSize = true;
            lblReceiptPath.Location = new Point(180, 354);
            lblReceiptPath.Name = "lblReceiptPath";
            lblReceiptPath.Size = new Size(138, 20);
            lblReceiptPath.TabIndex = 23;
            lblReceiptPath.Text = "No receipt selected";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(63, 350);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(94, 29);
            btnBrowse.TabIndex = 22;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // lblReceipt
            // 
            lblReceipt.AutoSize = true;
            lblReceipt.Location = new Point(52, 311);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(178, 20);
            lblReceipt.TabIndex = 21;
            lblReceipt.Text = "Attach Receipt (Optional)";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(52, 260);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 20;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(52, 228);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(62, 20);
            lblAmount.TabIndex = 19;
            lblAmount.Text = "Amount";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(52, 176);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(149, 34);
            txtDescription.TabIndex = 18;
            txtDescription.Text = "Enter description";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(52, 144);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "Description";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(496, 99);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 16;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(496, 66);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(69, 20);
            lblCategory.TabIndex = 15;
            lblCategory.Text = "Category";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(49, 99);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 14;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(49, 66);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 20);
            lblDate.TabIndex = 13;
            lblDate.Text = "Date";
            // 
            // tabScan
            // 
            tabScan.BackColor = Color.FromArgb(247, 246, 242);
            tabScan.Controls.Add(btnSaveScannedExpense);
            tabScan.Controls.Add(lblScanHeading);
            tabScan.Controls.Add(lblScanStatus);
            tabScan.Controls.Add(btnClearScan);
            tabScan.Controls.Add(btnExtractText);
            tabScan.Controls.Add(txtExtractedText);
            tabScan.Controls.Add(lblExtractedTitle);
            tabScan.Controls.Add(picReceipt);
            tabScan.Controls.Add(lblPreviewTitle);
            tabScan.Controls.Add(btnUploadReceipt);
            tabScan.Controls.Add(lblUploadTitle);
            tabScan.Controls.Add(lblScanInstructions);
            tabScan.Location = new Point(4, 29);
            tabScan.Name = "tabScan";
            tabScan.Padding = new Padding(3);
            tabScan.Size = new Size(792, 414);
            tabScan.TabIndex = 1;
            tabScan.Text = "Scan Receipt";
            // 
            // btnSaveScannedExpense
            // 
            btnSaveScannedExpense.Location = new Point(670, 367);
            btnSaveScannedExpense.Name = "btnSaveScannedExpense";
            btnSaveScannedExpense.Size = new Size(94, 29);
            btnSaveScannedExpense.TabIndex = 11;
            btnSaveScannedExpense.Text = "Save";
            btnSaveScannedExpense.UseVisualStyleBackColor = true;
            btnSaveScannedExpense.Click += btnSaveScannedExpense_Click;
            // 
            // lblScanHeading
            // 
            lblScanHeading.AutoSize = true;
            lblScanHeading.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScanHeading.Location = new Point(18, 13);
            lblScanHeading.Name = "lblScanHeading";
            lblScanHeading.Size = new Size(156, 38);
            lblScanHeading.TabIndex = 10;
            lblScanHeading.Text = "Scan recipt";
            // 
            // lblScanStatus
            // 
            lblScanStatus.AutoSize = true;
            lblScanStatus.Location = new Point(31, 376);
            lblScanStatus.Name = "lblScanStatus";
            lblScanStatus.Size = new Size(147, 20);
            lblScanStatus.TabIndex = 9;
            lblScanStatus.Text = "No receipt uploaded";
            // 
            // btnClearScan
            // 
            btnClearScan.Location = new Point(559, 367);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(94, 29);
            btnClearScan.TabIndex = 8;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = true;
            // 
            // btnExtractText
            // 
            btnExtractText.Location = new Point(452, 367);
            btnExtractText.Name = "btnExtractText";
            btnExtractText.Size = new Size(94, 29);
            btnExtractText.TabIndex = 7;
            btnExtractText.Text = "Detect Text";
            btnExtractText.UseVisualStyleBackColor = true;
            // 
            // txtExtractedText
            // 
            txtExtractedText.Location = new Point(542, 120);
            txtExtractedText.Multiline = true;
            txtExtractedText.Name = "txtExtractedText";
            txtExtractedText.ReadOnly = true;
            txtExtractedText.ScrollBars = ScrollBars.Vertical;
            txtExtractedText.Size = new Size(201, 170);
            txtExtractedText.TabIndex = 6;
            // 
            // lblExtractedTitle
            // 
            lblExtractedTitle.AutoSize = true;
            lblExtractedTitle.Font = new Font("Segoe UI", 12F);
            lblExtractedTitle.Location = new Point(542, 77);
            lblExtractedTitle.Name = "lblExtractedTitle";
            lblExtractedTitle.Size = new Size(150, 28);
            lblExtractedTitle.TabIndex = 5;
            lblExtractedTitle.Text = "3. Detected Text";
            // 
            // picReceipt
            // 
            picReceipt.BackColor = Color.White;
            picReceipt.BorderStyle = BorderStyle.FixedSingle;
            picReceipt.Location = new Point(73, 171);
            picReceipt.Name = "picReceipt";
            picReceipt.Size = new Size(209, 157);
            picReceipt.SizeMode = PictureBoxSizeMode.Zoom;
            picReceipt.TabIndex = 4;
            picReceipt.TabStop = false;
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.AutoSize = true;
            lblPreviewTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPreviewTitle.Location = new Point(49, 140);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(168, 28);
            lblPreviewTitle.TabIndex = 3;
            lblPreviewTitle.Text = "2. Receipt Preview";
            // 
            // btnUploadReceipt
            // 
            btnUploadReceipt.Location = new Point(199, 90);
            btnUploadReceipt.Name = "btnUploadReceipt";
            btnUploadReceipt.Size = new Size(94, 29);
            btnUploadReceipt.TabIndex = 2;
            btnUploadReceipt.Text = "Browse";
            btnUploadReceipt.UseVisualStyleBackColor = true;
            // 
            // lblUploadTitle
            // 
            lblUploadTitle.AutoSize = true;
            lblUploadTitle.Location = new Point(39, 94);
            lblUploadTitle.Name = "lblUploadTitle";
            lblUploadTitle.Size = new Size(112, 20);
            lblUploadTitle.TabIndex = 1;
            lblUploadTitle.Text = "Upload Receipt";
            // 
            // lblScanInstructions
            // 
            lblScanInstructions.AutoSize = true;
            lblScanInstructions.Location = new Point(18, 51);
            lblScanInstructions.Name = "lblScanInstructions";
            lblScanInstructions.Size = new Size(435, 20);
            lblScanInstructions.TabIndex = 0;
            lblScanInstructions.Text = "Upload a receipt and automatically extract expense information.";
            // 
            // AddExpenseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 242);
            ClientSize = new Size(800, 450);
            Controls.Add(tabExpense);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddExpenseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Expense";
            tabExpense.ResumeLayout(false);
            tabManual.ResumeLayout(false);
            tabManual.PerformLayout();
            tabScan.ResumeLayout(false);
            tabScan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picReceipt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabExpense;
        private TabPage tabManual;
        private TabPage tabScan;
        private Button btnCancel;
        private Button btnSave;
        private Label lblReceiptPath;
        private Button btnBrowse;
        private Label lblReceipt;
        private TextBox txtAmount;
        private Label lblAmount;
        private TextBox txtDescription;
        private Label lblDescription;
        private ComboBox cmbCategory;
        private Label lblCategory;
        private DateTimePicker dtpDate;
        private Label lblDate;
        private Label lblScanInstructions;
        private Label lblPreviewTitle;
        private Button btnUploadReceipt;
        private Label lblUploadTitle;
        private Label lblScanStatus;
        private Button btnClearScan;
        private Button btnExtractText;
        private TextBox txtExtractedText;
        private Label lblExtractedTitle;
        private PictureBox picReceipt;
        private Label lblManualHeading;
        private Label lblScanHeading;
        private Button btnSaveScannedExpense;
    }
}