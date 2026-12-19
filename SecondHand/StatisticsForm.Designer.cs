namespace SecondHand
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelStat = new Label();
            comboBoxStat = new ComboBox();
            buttonShow = new Button();
            buttonPrint = new Button();
            dataGridView1 = new DataGridView();
            labelCount = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelStat
            // 
            labelStat.AutoSize = true;
            labelStat.Location = new Point(12, 17);
            labelStat.Name = "labelStat";
            labelStat.Size = new Size(79, 20);
            labelStat.TabIndex = 0;
            labelStat.Text = "Статистика:";
            // 
            // comboBoxStat
            // 
            comboBoxStat.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStat.FormattingEnabled = true;
            comboBoxStat.Location = new Point(100, 14);
            comboBoxStat.Name = "comboBoxStat";
            comboBoxStat.Size = new Size(400, 28);
            comboBoxStat.TabIndex = 1;
            comboBoxStat.SelectedIndexChanged += comboBoxStat_SelectedIndexChanged;
            // 
            // buttonShow
            // 
            buttonShow.Location = new Point(510, 12);
            buttonShow.Name = "buttonShow";
            buttonShow.Size = new Size(110, 30);
            buttonShow.TabIndex = 2;
            buttonShow.Text = "Оновити";
            buttonShow.UseVisualStyleBackColor = true;
            buttonShow.Click += buttonShow_Click;
            // 
            // buttonPrint
            // 
            buttonPrint.Enabled = false;
            buttonPrint.Location = new Point(630, 12);
            buttonPrint.Name = "buttonPrint";
            buttonPrint.Size = new Size(110, 30);
            buttonPrint.TabIndex = 3;
            buttonPrint.Text = "Друк...";
            buttonPrint.UseVisualStyleBackColor = true;
            buttonPrint.Click += buttonPrint_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True, Alignment = DataGridViewContentAlignment.MiddleLeft };
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 52);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(860, 380);
            dataGridView1.TabIndex = 4;
            // 
            // labelCount
            // 
            labelCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelCount.AutoSize = true;
            labelCount.Location = new Point(12, 440);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(70, 20);
            labelCount.TabIndex = 5;
            labelCount.Text = "Рядків: 0";
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 471);
            Controls.Add(labelCount);
            Controls.Add(dataGridView1);
            Controls.Add(buttonPrint);
            Controls.Add(buttonShow);
            Controls.Add(comboBoxStat);
            Controls.Add(labelStat);
            Name = "StatisticsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Статистика";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStat;
        private ComboBox comboBoxStat;
        private Button buttonShow;
        private Button buttonPrint;
        private DataGridView dataGridView1;
        private Label labelCount;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
