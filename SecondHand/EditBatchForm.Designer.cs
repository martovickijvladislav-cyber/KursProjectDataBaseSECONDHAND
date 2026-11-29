namespace SecondHand
{
    partial class EditBatchForm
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
            npgsqlCommandBuilder1 = new Npgsql.NpgsqlCommandBuilder();
            okEditBatchFormButton = new Button();
            receiptDateEditBatchFormDateTimePicker = new DateTimePicker();
            supplierEditBatchFormСomboBox = new ComboBox();
            invoiceNumberEditBatchFormTextBox = new TextBox();
            batchWeightEditBatchFormTextBox = new TextBox();
            purchaseCostEditBatchFormTextBox = new TextBox();
            CancelEditBatchFormButton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // npgsqlCommandBuilder1
            // 
            npgsqlCommandBuilder1.QuotePrefix = "\"";
            npgsqlCommandBuilder1.QuoteSuffix = "\"";
            // 
            // okEditBatchFormButton
            // 
            okEditBatchFormButton.Location = new Point(226, 383);
            okEditBatchFormButton.Name = "okEditBatchFormButton";
            okEditBatchFormButton.Size = new Size(94, 29);
            okEditBatchFormButton.TabIndex = 0;
            okEditBatchFormButton.Text = "OK";
            okEditBatchFormButton.UseVisualStyleBackColor = true;
            okEditBatchFormButton.Click += okEditBatchFormButton_Click;
            // 
            // receiptDateEditBatchFormDateTimePicker
            // 
            receiptDateEditBatchFormDateTimePicker.Location = new Point(495, 52);
            receiptDateEditBatchFormDateTimePicker.Name = "receiptDateEditBatchFormDateTimePicker";
            receiptDateEditBatchFormDateTimePicker.Size = new Size(250, 27);
            receiptDateEditBatchFormDateTimePicker.TabIndex = 1;
            // 
            // supplierEditBatchFormСomboBox
            // 
            supplierEditBatchFormСomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            supplierEditBatchFormСomboBox.FormattingEnabled = true;
            supplierEditBatchFormСomboBox.Location = new Point(495, 104);
            supplierEditBatchFormСomboBox.Name = "supplierEditBatchFormСomboBox";
            supplierEditBatchFormСomboBox.Size = new Size(151, 28);
            supplierEditBatchFormСomboBox.TabIndex = 2;
            // 
            // invoiceNumberEditBatchFormTextBox
            // 
            invoiceNumberEditBatchFormTextBox.Location = new Point(235, 66);
            invoiceNumberEditBatchFormTextBox.Name = "invoiceNumberEditBatchFormTextBox";
            invoiceNumberEditBatchFormTextBox.Size = new Size(125, 27);
            invoiceNumberEditBatchFormTextBox.TabIndex = 3;
            // 
            // batchWeightEditBatchFormTextBox
            // 
            batchWeightEditBatchFormTextBox.Location = new Point(235, 172);
            batchWeightEditBatchFormTextBox.Name = "batchWeightEditBatchFormTextBox";
            batchWeightEditBatchFormTextBox.Size = new Size(125, 27);
            batchWeightEditBatchFormTextBox.TabIndex = 4;
            // 
            // purchaseCostEditBatchFormTextBox
            // 
            purchaseCostEditBatchFormTextBox.Location = new Point(235, 120);
            purchaseCostEditBatchFormTextBox.Name = "purchaseCostEditBatchFormTextBox";
            purchaseCostEditBatchFormTextBox.Size = new Size(125, 27);
            purchaseCostEditBatchFormTextBox.TabIndex = 5;
            // 
            // CancelEditBatchFormButton
            // 
            CancelEditBatchFormButton.Location = new Point(412, 383);
            CancelEditBatchFormButton.Name = "CancelEditBatchFormButton";
            CancelEditBatchFormButton.Size = new Size(94, 29);
            CancelEditBatchFormButton.TabIndex = 6;
            CancelEditBatchFormButton.Text = "Cancel";
            CancelEditBatchFormButton.UseVisualStyleBackColor = true;
            CancelEditBatchFormButton.Click += CancelEditBatchFormButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(235, 43);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 7;
            label1.Text = "invoice number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(235, 97);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 8;
            label2.Text = "purchase cost";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(235, 150);
            label3.Name = "label3";
            label3.Size = new Size(95, 20);
            label3.TabIndex = 9;
            label3.Text = "batch weight";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(495, 29);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 10;
            label4.Text = "receipt date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(495, 82);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 11;
            label5.Text = "supplier";
            // 
            // EditBatchForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CancelEditBatchFormButton);
            Controls.Add(purchaseCostEditBatchFormTextBox);
            Controls.Add(batchWeightEditBatchFormTextBox);
            Controls.Add(invoiceNumberEditBatchFormTextBox);
            Controls.Add(supplierEditBatchFormСomboBox);
            Controls.Add(receiptDateEditBatchFormDateTimePicker);
            Controls.Add(okEditBatchFormButton);
            Name = "EditBatchForm";
            Text = "EditBatchForm";
            Load += EditBatchForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Npgsql.NpgsqlCommandBuilder npgsqlCommandBuilder1;
        private Button okEditBatchFormButton;
        private DateTimePicker receiptDateEditBatchFormDateTimePicker;
        private ComboBox supplierEditBatchFormСomboBox;
        private TextBox invoiceNumberEditBatchFormTextBox;
        private TextBox batchWeightEditBatchFormTextBox;
        private TextBox purchaseCostEditBatchFormTextBox;
        private Button CancelEditBatchFormButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}