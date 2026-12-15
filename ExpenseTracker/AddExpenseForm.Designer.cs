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
            lblScanInstructions = new Label();
            lblUploadTitle = new Label();
            btnUploadReceipt = new Button();
            lblPreviewTitle = new Label();
            picReceipt = new PictureBox();
            lblExtractedTitle = new Label();
            txtExtractedText = new TextBox();
            btnExtractText = new Button();
            btnClearScan = new Button();
            lblScanStatus = new Label();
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
            // btnCancel
            // 
            btnCancel.Location = new Point(675, 352);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(564, 352);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblReceiptPath
            // 
            lblReceiptPath.AutoSize = true;
            lblReceiptPath.Location = new Point(151, 334);
            lblReceiptPath.Name = "lblReceiptPath";
            lblReceiptPath.Size = new Size(138, 20);
            lblReceiptPath.TabIndex = 23;
            lblReceiptPath.Text = "No receipt selected";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(34, 330);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(94, 29);
            btnBrowse.TabIndex = 22;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // lblReceipt
            // 
            lblReceipt.AutoSize = true;
            lblReceipt.Location = new Point(23, 291);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(178, 20);
            lblReceipt.TabIndex = 21;
            lblReceipt.Text = "Attach Receipt (Optional)";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(23, 240);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 20;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(23, 206);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(62, 20);
            lblAmount.TabIndex = 19;
            lblAmount.Text = "Amount";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(23, 156);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(149, 34);
            txtDescription.TabIndex = 18;
            txtDescription.Text = "Enter description";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(23, 119);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "Description";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(470, 66);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 16;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(470, 33);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(69, 20);
            lblCategory.TabIndex = 15;
            lblCategory.Text = "Category";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(23, 66);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 14;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(23, 33);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 20);
            lblDate.TabIndex = 13;
            lblDate.Text = "Date";
            // 
            // tabScan
            // 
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
            tabScan.UseVisualStyleBackColor = true;
            // 
            // lblScanInstructions
            // 
            lblScanInstructions.AutoSize = true;
            lblScanInstructions.Location = new Point(30, 33);
            lblScanInstructions.Name = "lblScanInstructions";
            lblScanInstructions.Size = new Size(435, 20);
            lblScanInstructions.TabIndex = 0;
            lblScanInstructions.Text = "Upload a receipt and automatically extract expense information.";
            // 
            // lblUploadTitle
            // 
            lblUploadTitle.AutoSize = true;
            lblUploadTitle.Location = new Point(39, 83);
            lblUploadTitle.Name = "lblUploadTitle";
            lblUploadTitle.Size = new Size(112, 20);
            lblUploadTitle.TabIndex = 1;
            lblUploadTitle.Text = "Upload Receipt";
            // 
            // btnUploadReceipt
            // 
            btnUploadReceipt.Location = new Point(199, 79);
            btnUploadReceipt.Name = "btnUploadReceipt";
            btnUploadReceipt.Size = new Size(94, 29);
            btnUploadReceipt.TabIndex = 2;
            btnUploadReceipt.Text = "Browse";
            btnUploadReceipt.UseVisualStyleBackColor = true;
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.AutoSize = true;
            lblPreviewTitle.Location = new Point(49, 129);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(129, 20);
            lblPreviewTitle.TabIndex = 3;
            lblPreviewTitle.Text = "2. Receipt Preview";
            // 
            // picReceipt
            // 
            picReceipt.BackColor = Color.White;
            picReceipt.BorderStyle = BorderStyle.FixedSingle;
            picReceipt.Location = new Point(65, 178);
            picReceipt.Name = "picReceipt";
            picReceipt.Size = new Size(209, 157);
            picReceipt.SizeMode = PictureBoxSizeMode.Zoom;
            picReceipt.TabIndex = 4;
            picReceipt.TabStop = false;
            // 
            // lblExtractedTitle
            // 
            lblExtractedTitle.AutoSize = true;
            lblExtractedTitle.Location = new Point(542, 83);
            lblExtractedTitle.Name = "lblExtractedTitle";
            lblExtractedTitle.Size = new Size(116, 20);
            lblExtractedTitle.TabIndex = 5;
            lblExtractedTitle.Text = "3. Detected Text";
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
            // btnExtractText
            // 
            btnExtractText.Location = new Point(491, 367);
            btnExtractText.Name = "btnExtractText";
            btnExtractText.Size = new Size(94, 29);
            btnExtractText.TabIndex = 7;
            btnExtractText.Text = "Detect Text";
            btnExtractText.UseVisualStyleBackColor = true;
            // 
            // btnClearScan
            // 
            btnClearScan.Location = new Point(635, 367);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(94, 29);
            btnClearScan.TabIndex = 8;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = true;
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
            // AddExpenseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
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
    }
}