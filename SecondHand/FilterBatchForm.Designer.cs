namespace SecondHand
{
    partial class FilterBatchForm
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
            groupBox1 = new GroupBox();
            checkedListBoxSuppliers = new CheckedListBox();
            groupBox2 = new GroupBox();
            label1 = new Label();
            dateReceiptFrom = new DateTimePicker();
            label2 = new Label();
            dateReceiptTo = new DateTimePicker();
            buttonOK = new Button();
            buttonCancel = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkedListBoxSuppliers);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(436, 166);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Постачальники";
            // 
            // checkedListBoxSuppliers
            // 
            checkedListBoxSuppliers.CheckOnClick = true;
            checkedListBoxSuppliers.FormattingEnabled = true;
            checkedListBoxSuppliers.Location = new Point(10, 26);
            checkedListBoxSuppliers.Name = "checkedListBoxSuppliers";
            checkedListBoxSuppliers.Size = new Size(416, 114);
            checkedListBoxSuppliers.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(dateReceiptFrom);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(dateReceiptTo);
            groupBox2.Location = new Point(12, 186);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(436, 64);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Дата надходження";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 28);
            label1.Name = "label1";
            label1.Size = new Size(30, 20);
            label1.TabIndex = 0;
            label1.Text = "Від";
            // 
            // dateReceiptFrom
            // 
            dateReceiptFrom.Format = DateTimePickerFormat.Short;
            dateReceiptFrom.Location = new Point(50, 26);
            dateReceiptFrom.Name = "dateReceiptFrom";
            dateReceiptFrom.Size = new Size(150, 27);
            dateReceiptFrom.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(226, 28);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 2;
            label2.Text = "До";
            // 
            // dateReceiptTo
            // 
            dateReceiptTo.Format = DateTimePickerFormat.Short;
            dateReceiptTo.Location = new Point(266, 26);
            dateReceiptTo.Name = "dateReceiptTo";
            dateReceiptTo.Size = new Size(150, 27);
            dateReceiptTo.TabIndex = 3;
            // 
            // buttonOK
            // 
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(248, 259);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(94, 29);
            buttonOK.TabIndex = 2;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(354, 259);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Скасувати";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FilterBatchForm
            // 
            AcceptButton = buttonOK;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 298);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FilterBatchForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фільтр партій";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckedListBox checkedListBoxSuppliers;
        private GroupBox groupBox2;
        private Label label1;
        private DateTimePicker dateReceiptFrom;
        private Label label2;
        private DateTimePicker dateReceiptTo;
        private Button buttonOK;
        private Button buttonCancel;
    }
}
