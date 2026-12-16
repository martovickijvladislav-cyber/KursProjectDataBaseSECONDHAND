namespace SecondHand
{
    partial class FilterItemForm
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
            checkedListBoxCategories = new CheckedListBox();
            groupBox2 = new GroupBox();
            checkedListBoxConditions = new CheckedListBox();
            groupBox3 = new GroupBox();
            label1 = new Label();
            numPriceFrom = new NumericUpDown();
            label2 = new Label();
            numPriceTo = new NumericUpDown();
            groupBox4 = new GroupBox();
            label3 = new Label();
            numDaysFrom = new NumericUpDown();
            label4 = new Label();
            numDaysTo = new NumericUpDown();
            groupBox5 = new GroupBox();
            label5 = new Label();
            dateReceiptFrom = new DateTimePicker();
            label6 = new Label();
            dateReceiptTo = new DateTimePicker();
            buttonOK = new Button();
            buttonCancel = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPriceFrom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPriceTo).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysFrom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDaysTo).BeginInit();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkedListBoxCategories);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(210, 166);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Категорії";
            // 
            // checkedListBoxCategories
            // 
            checkedListBoxCategories.CheckOnClick = true;
            checkedListBoxCategories.FormattingEnabled = true;
            checkedListBoxCategories.Location = new Point(10, 26);
            checkedListBoxCategories.Name = "checkedListBoxCategories";
            checkedListBoxCategories.Size = new Size(190, 114);
            checkedListBoxCategories.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkedListBoxConditions);
            groupBox2.Location = new Point(238, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(210, 166);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Стан";
            // 
            // checkedListBoxConditions
            // 
            checkedListBoxConditions.CheckOnClick = true;
            checkedListBoxConditions.FormattingEnabled = true;
            checkedListBoxConditions.Items.AddRange(new object[] { "новий", "відмінний", "добрий", "задовільний" });
            checkedListBoxConditions.Location = new Point(10, 26);
            checkedListBoxConditions.Name = "checkedListBoxConditions";
            checkedListBoxConditions.Size = new Size(190, 114);
            checkedListBoxConditions.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(numPriceFrom);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(numPriceTo);
            groupBox3.Location = new Point(12, 186);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(436, 64);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Поточна ціна, грн";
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
            // numPriceFrom
            // 
            numPriceFrom.DecimalPlaces = 2;
            numPriceFrom.Location = new Point(50, 26);
            numPriceFrom.Name = "numPriceFrom";
            numPriceFrom.Size = new Size(150, 27);
            numPriceFrom.TabIndex = 1;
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
            // numPriceTo
            // 
            numPriceTo.DecimalPlaces = 2;
            numPriceTo.Location = new Point(266, 26);
            numPriceTo.Name = "numPriceTo";
            numPriceTo.Size = new Size(150, 27);
            numPriceTo.TabIndex = 3;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(numDaysFrom);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(numDaysTo);
            groupBox4.Location = new Point(12, 256);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(436, 64);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Днів у продажу";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 28);
            label3.Name = "label3";
            label3.Size = new Size(30, 20);
            label3.TabIndex = 0;
            label3.Text = "Від";
            // 
            // numDaysFrom
            // 
            numDaysFrom.Location = new Point(50, 26);
            numDaysFrom.Name = "numDaysFrom";
            numDaysFrom.Size = new Size(150, 27);
            numDaysFrom.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(226, 28);
            label4.Name = "label4";
            label4.Size = new Size(30, 20);
            label4.TabIndex = 2;
            label4.Text = "До";
            // 
            // numDaysTo
            // 
            numDaysTo.Location = new Point(266, 26);
            numDaysTo.Name = "numDaysTo";
            numDaysTo.Size = new Size(150, 27);
            numDaysTo.TabIndex = 3;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label5);
            groupBox5.Controls.Add(dateReceiptFrom);
            groupBox5.Controls.Add(label6);
            groupBox5.Controls.Add(dateReceiptTo);
            groupBox5.Location = new Point(12, 326);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(436, 64);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Дата надходження";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 28);
            label5.Name = "label5";
            label5.Size = new Size(30, 20);
            label5.TabIndex = 0;
            label5.Text = "Від";
            // 
            // dateReceiptFrom
            // 
            dateReceiptFrom.Format = DateTimePickerFormat.Short;
            dateReceiptFrom.Location = new Point(50, 26);
            dateReceiptFrom.Name = "dateReceiptFrom";
            dateReceiptFrom.Size = new Size(150, 27);
            dateReceiptFrom.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(226, 28);
            label6.Name = "label6";
            label6.Size = new Size(30, 20);
            label6.TabIndex = 2;
            label6.Text = "До";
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
            buttonOK.Location = new Point(248, 399);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(94, 29);
            buttonOK.TabIndex = 5;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(354, 399);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Скасувати";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FilterItemForm
            // 
            AcceptButton = buttonOK;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 438);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FilterItemForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фільтр товарів";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPriceFrom).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPriceTo).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysFrom).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDaysTo).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckedListBox checkedListBoxCategories;
        private GroupBox groupBox2;
        private CheckedListBox checkedListBoxConditions;
        private GroupBox groupBox3;
        private Label label1;
        private NumericUpDown numPriceFrom;
        private Label label2;
        private NumericUpDown numPriceTo;
        private GroupBox groupBox4;
        private Label label3;
        private NumericUpDown numDaysFrom;
        private Label label4;
        private NumericUpDown numDaysTo;
        private GroupBox groupBox5;
        private Label label5;
        private DateTimePicker dateReceiptFrom;
        private Label label6;
        private DateTimePicker dateReceiptTo;
        private Button buttonOK;
        private Button buttonCancel;
    }
}
