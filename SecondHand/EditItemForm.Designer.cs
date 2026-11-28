namespace SecondHand
{
    partial class EditItemForm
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
            comboBoxItemSize = new ComboBox();
            labelItemsize = new Label();
            comboBoxItemCondition = new ComboBox();
            labelItemCondition = new Label();
            buttonOKEditItemForm = new Button();
            buttonCancelEditItemForm = new Button();
            comboBoxItemStatusEditItemForm = new ComboBox();
            labelItemStatus = new Label();
            comboBoxBatchNameEditItemForm = new ComboBox();
            label1 = new Label();
            textBoxCurrentPrice = new TextBox();
            label3 = new Label();
            dateTimePickerListingDate = new DateTimePicker();
            label2 = new Label();
            textBoxInitialPrice = new TextBox();
            label4 = new Label();
            textBoxItemNameEditItemForm = new TextBox();
            comboBoxItemCategoryEditItemForm = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // comboBoxItemSize
            // 
            comboBoxItemSize.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItemSize.FormattingEnabled = true;
            comboBoxItemSize.Location = new Point(430, 80);
            comboBoxItemSize.Name = "comboBoxItemSize";
            comboBoxItemSize.Size = new Size(151, 28);
            comboBoxItemSize.TabIndex = 0;
            // 
            // labelItemsize
            // 
            labelItemsize.AutoSize = true;
            labelItemsize.Location = new Point(430, 57);
            labelItemsize.Name = "labelItemsize";
            labelItemsize.Size = new Size(70, 20);
            labelItemsize.TabIndex = 1;
            labelItemsize.Text = "Item Size";
            // 
            // comboBoxItemCondition
            // 
            comboBoxItemCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItemCondition.FormattingEnabled = true;
            comboBoxItemCondition.Location = new Point(430, 135);
            comboBoxItemCondition.Name = "comboBoxItemCondition";
            comboBoxItemCondition.Size = new Size(151, 28);
            comboBoxItemCondition.TabIndex = 2;
            // 
            // labelItemCondition
            // 
            labelItemCondition.AutoSize = true;
            labelItemCondition.Location = new Point(430, 111);
            labelItemCondition.Name = "labelItemCondition";
            labelItemCondition.Size = new Size(108, 20);
            labelItemCondition.TabIndex = 3;
            labelItemCondition.Text = "Item Condition";
            // 
            // buttonOKEditItemForm
            // 
            buttonOKEditItemForm.Location = new Point(208, 308);
            buttonOKEditItemForm.Name = "buttonOKEditItemForm";
            buttonOKEditItemForm.Size = new Size(94, 29);
            buttonOKEditItemForm.TabIndex = 4;
            buttonOKEditItemForm.Text = "OK";
            buttonOKEditItemForm.UseVisualStyleBackColor = true;
            buttonOKEditItemForm.Click += buttonOKEditItemForm_Click;
            // 
            // buttonCancelEditItemForm
            // 
            buttonCancelEditItemForm.Location = new Point(430, 308);
            buttonCancelEditItemForm.Name = "buttonCancelEditItemForm";
            buttonCancelEditItemForm.Size = new Size(94, 29);
            buttonCancelEditItemForm.TabIndex = 5;
            buttonCancelEditItemForm.Text = "Cancel";
            buttonCancelEditItemForm.UseVisualStyleBackColor = true;
            buttonCancelEditItemForm.Click += buttonCancelEditItemForm_Click;
            // 
            // comboBoxItemStatusEditItemForm
            // 
            comboBoxItemStatusEditItemForm.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItemStatusEditItemForm.FormattingEnabled = true;
            comboBoxItemStatusEditItemForm.Location = new Point(430, 190);
            comboBoxItemStatusEditItemForm.Name = "comboBoxItemStatusEditItemForm";
            comboBoxItemStatusEditItemForm.Size = new Size(151, 28);
            comboBoxItemStatusEditItemForm.TabIndex = 6;
            // 
            // labelItemStatus
            // 
            labelItemStatus.AutoSize = true;
            labelItemStatus.Location = new Point(430, 167);
            labelItemStatus.Name = "labelItemStatus";
            labelItemStatus.Size = new Size(83, 20);
            labelItemStatus.TabIndex = 7;
            labelItemStatus.Text = "Item Status";
            // 
            // comboBoxBatchNameEditItemForm
            // 
            comboBoxBatchNameEditItemForm.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBatchNameEditItemForm.FormattingEnabled = true;
            comboBoxBatchNameEditItemForm.Location = new Point(151, 190);
            comboBoxBatchNameEditItemForm.Name = "comboBoxBatchNameEditItemForm";
            comboBoxBatchNameEditItemForm.Size = new Size(151, 28);
            comboBoxBatchNameEditItemForm.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(191, 167);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 9;
            label1.Text = "invoice number";
            label1.Click += label1_Click;
            // 
            // textBoxCurrentPrice
            // 
            textBoxCurrentPrice.Location = new Point(177, 135);
            textBoxCurrentPrice.Name = "textBoxCurrentPrice";
            textBoxCurrentPrice.Size = new Size(125, 27);
            textBoxCurrentPrice.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(209, 112);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 12;
            label3.Text = "Current Price";
            // 
            // dateTimePickerListingDate
            // 
            dateTimePickerListingDate.Location = new Point(52, 78);
            dateTimePickerListingDate.Name = "dateTimePickerListingDate";
            dateTimePickerListingDate.Size = new Size(250, 27);
            dateTimePickerListingDate.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(214, 57);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 14;
            label2.Text = "Listing Date";
            // 
            // textBoxInitialPrice
            // 
            textBoxInitialPrice.Location = new Point(177, 248);
            textBoxInitialPrice.Name = "textBoxInitialPrice";
            textBoxInitialPrice.Size = new Size(125, 27);
            textBoxInitialPrice.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(219, 221);
            label4.Name = "label4";
            label4.Size = new Size(82, 20);
            label4.TabIndex = 16;
            label4.Text = "Initial Price";
            // 
            // textBoxItemNameEditItemForm
            // 
            textBoxItemNameEditItemForm.Location = new Point(430, 248);
            textBoxItemNameEditItemForm.Name = "textBoxItemNameEditItemForm";
            textBoxItemNameEditItemForm.Size = new Size(125, 27);
            textBoxItemNameEditItemForm.TabIndex = 17;
            // 
            // comboBoxItemCategoryEditItemForm
            // 
            comboBoxItemCategoryEditItemForm.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItemCategoryEditItemForm.FormattingEnabled = true;
            comboBoxItemCategoryEditItemForm.Location = new Point(594, 248);
            comboBoxItemCategoryEditItemForm.Name = "comboBoxItemCategoryEditItemForm";
            comboBoxItemCategoryEditItemForm.Size = new Size(151, 28);
            comboBoxItemCategoryEditItemForm.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(430, 225);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 19;
            label5.Text = "Item Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(594, 221);
            label6.Name = "label6";
            label6.Size = new Size(101, 20);
            label6.TabIndex = 20;
            label6.Text = "item category";
            // 
            // EditItemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(comboBoxItemCategoryEditItemForm);
            Controls.Add(textBoxItemNameEditItemForm);
            Controls.Add(label4);
            Controls.Add(textBoxInitialPrice);
            Controls.Add(label2);
            Controls.Add(dateTimePickerListingDate);
            Controls.Add(label3);
            Controls.Add(textBoxCurrentPrice);
            Controls.Add(label1);
            Controls.Add(comboBoxBatchNameEditItemForm);
            Controls.Add(labelItemStatus);
            Controls.Add(comboBoxItemStatusEditItemForm);
            Controls.Add(buttonCancelEditItemForm);
            Controls.Add(buttonOKEditItemForm);
            Controls.Add(labelItemCondition);
            Controls.Add(comboBoxItemCondition);
            Controls.Add(labelItemsize);
            Controls.Add(comboBoxItemSize);
            Name = "EditItemForm";
            Text = "EditItemForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxItemSize;
        private Label labelItemsize;
        private ComboBox comboBoxItemCondition;
        private Label labelItemCondition;
        private Button buttonOKEditItemForm;
        private Button buttonCancelEditItemForm;
        private ComboBox comboBoxItemStatusEditItemForm;
        private Label labelItemStatus;
        private ComboBox comboBoxBatchNameEditItemForm;
        private Label label1;
        private TextBox textBoxCurrentPrice;
        private Label label3;
        private DateTimePicker dateTimePickerListingDate;
        private Label label2;
        private TextBox textBoxInitialPrice;
        private Label label4;
        private TextBox textBoxItemNameEditItemForm;
        private ComboBox comboBoxItemCategoryEditItemForm;
        private Label label5;
        private Label label6;
    }
}