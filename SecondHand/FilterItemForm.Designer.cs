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
            buttonOK = new Button();
            buttonCancel = new Button();
            groupBox1 = new GroupBox();
            checkedListBoxCategories = new CheckedListBox();
            groupBox2 = new GroupBox();
            checkedListBoxConditions = new CheckedListBox();
            groupBox3 = new GroupBox();
            numPriceTo = new NumericUpDown();
            numPriceFrom = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            groupBox4 = new GroupBox();
            label3 = new Label();
            numDaysTo = new NumericUpDown();
            numDaysFrom = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPriceTo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPriceFrom).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysTo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDaysFrom).BeginInit();
            SuspendLayout();
            // 
            // buttonOK
            // 
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(201, 392);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(94, 29);
            buttonOK.TabIndex = 4;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(420, 392);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkedListBoxCategories);
            groupBox1.Location = new Point(188, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(210, 170);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Категорії";
            // 
            // checkedListBoxCategories
            // 
            checkedListBoxCategories.CheckOnClick = true;
            checkedListBoxCategories.FormattingEnabled = true;
            checkedListBoxCategories.Location = new Point(10, 25);
            checkedListBoxCategories.Name = "checkedListBoxCategories";
            checkedListBoxCategories.Size = new Size(190, 114);
            checkedListBoxCategories.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkedListBoxConditions);
            groupBox2.Location = new Point(467, 27);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(210, 170);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Стан";
            // 
            // checkedListBoxConditions
            // 
            checkedListBoxConditions.CheckOnClick = true;
            checkedListBoxConditions.FormattingEnabled = true;
            checkedListBoxConditions.Items.AddRange(new object[] { "новий", "відмінний", "добрий", "задовільний" });
            checkedListBoxConditions.Location = new Point(14, 35);
            checkedListBoxConditions.Name = "checkedListBoxConditions";
            checkedListBoxConditions.Size = new Size(190, 114);
            checkedListBoxConditions.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numPriceTo);
            groupBox3.Controls.Add(numPriceFrom);
            groupBox3.Location = new Point(201, 203);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(436, 60);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ціна, грн";
            // 
            // numPriceTo
            // 
            numPriceTo.DecimalPlaces = 2;
            numPriceTo.Location = new Point(236, 26);
            numPriceTo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPriceTo.Name = "numPriceTo";
            numPriceTo.Size = new Size(150, 27);
            numPriceTo.TabIndex = 10;
            // 
            // numPriceFrom
            // 
            numPriceFrom.DecimalPlaces = 2;
            numPriceFrom.Location = new Point(10, 26);
            numPriceFrom.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPriceFrom.Name = "numPriceFrom";
            numPriceFrom.Size = new Size(150, 27);
            numPriceFrom.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(211, 259);
            label1.Name = "label1";
            label1.Size = new Size(30, 20);
            label1.TabIndex = 9;
            label1.Text = "Від";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(437, 266);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 10;
            label2.Text = "До";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(numDaysTo);
            groupBox4.Controls.Add(numDaysFrom);
            groupBox4.Location = new Point(201, 289);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(436, 60);
            groupBox4.TabIndex = 11;
            groupBox4.TabStop = false;
            groupBox4.Text = "Днів у продажу";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 56);
            label3.Name = "label3";
            label3.Size = new Size(30, 20);
            label3.TabIndex = 12;
            label3.Text = "Від";
            // 
            // numDaysTo
            // 
            numDaysTo.Location = new Point(236, 26);
            numDaysTo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numDaysTo.Name = "numDaysTo";
            numDaysTo.Size = new Size(150, 27);
            numDaysTo.TabIndex = 10;
            // 
            // numDaysFrom
            // 
            numDaysFrom.Location = new Point(10, 26);
            numDaysFrom.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numDaysFrom.Name = "numDaysFrom";
            numDaysFrom.Size = new Size(150, 27);
            numDaysFrom.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(437, 352);
            label4.Name = "label4";
            label4.Size = new Size(28, 20);
            label4.TabIndex = 12;
            label4.Text = "До";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(211, 352);
            label5.Name = "label5";
            label5.Size = new Size(30, 20);
            label5.TabIndex = 13;
            label5.Text = "Від";
            // 
            // FilterItemForm
            // 
            AcceptButton = buttonOK;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(groupBox4);
            Controls.Add(label2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FilterItemForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фільтр Товарі";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numPriceTo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPriceFrom).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysTo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDaysFrom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonOK;
        private Button buttonCancel;
        private GroupBox groupBox1;
        private CheckedListBox checkedListBoxCategories;
        private GroupBox groupBox2;
        private CheckedListBox checkedListBoxConditions;
        private GroupBox groupBox3;
        private NumericUpDown numPriceTo;
        private NumericUpDown numPriceFrom;
        private Label label1;
        private Label label2;
        private GroupBox groupBox4;
        private Label label3;
        private NumericUpDown numDaysTo;
        private NumericUpDown numDaysFrom;
        private Label label4;
        private Label label5;
    }
}