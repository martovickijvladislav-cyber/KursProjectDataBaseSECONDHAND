namespace SecondHand
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            вихідToolStripMenuItem = new ToolStripMenuItem();
            таблиціToolStripMenuItem = new ToolStripMenuItem();
            поставщикиToolStripMenuItem = new ToolStripMenuItem();
            партіїToolStripMenuItem = new ToolStripMenuItem();
            товариToolStripMenuItem = new ToolStripMenuItem();
            категоріяToolStripMenuItem = new ToolStripMenuItem();
            працівникиToolStripMenuItem = new ToolStripMenuItem();
            переоцінкаToolStripMenuItem = new ToolStripMenuItem();
            списанняToolStripMenuItem = new ToolStripMenuItem();
            правилаСкидокToolStripMenuItem = new ToolStripMenuItem();
            продажіToolStripMenuItem = new ToolStripMenuItem();
            партіїПостачальниківToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            статистикаToolStripMenuItem = new ToolStripMenuItem();
            queryEditToolStripMenuItem = new ToolStripMenuItem();
            editFormToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            updateToolStripMenuItem = new ToolStripMenuItem();
            buttonЗберегтиЗміниMainForm = new Button();
            dataGridView1 = new DataGridView();
            button2 = new Button();
            textBox1 = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textBoxЗнайтиMainForm = new TextBox();
            buttonЗнайтиMainForm = new Button();
            buttonApplyFilter = new Button();
            buttonClearFilter = new Button();
            buttonReprice = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { вихідToolStripMenuItem, таблиціToolStripMenuItem, партіїПостачальниківToolStripMenuItem, статистикаToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // вихідToolStripMenuItem
            // 
            вихідToolStripMenuItem.Name = "вихідToolStripMenuItem";
            вихідToolStripMenuItem.Size = new Size(60, 24);
            вихідToolStripMenuItem.Text = "Вихід";
            вихідToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // таблиціToolStripMenuItem
            // 
            таблиціToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поставщикиToolStripMenuItem, партіїToolStripMenuItem, товариToolStripMenuItem, категоріяToolStripMenuItem, працівникиToolStripMenuItem, переоцінкаToolStripMenuItem, списанняToolStripMenuItem, правилаСкидокToolStripMenuItem, продажіToolStripMenuItem });
            таблиціToolStripMenuItem.Name = "таблиціToolStripMenuItem";
            таблиціToolStripMenuItem.Size = new Size(90, 24);
            таблиціToolStripMenuItem.Text = "елементи";
            таблиціToolStripMenuItem.Click += таблиціToolStripMenuItem_Click;
            // 
            // поставщикиToolStripMenuItem
            // 
            поставщикиToolStripMenuItem.Name = "поставщикиToolStripMenuItem";
            поставщикиToolStripMenuItem.Size = new Size(206, 26);
            поставщикиToolStripMenuItem.Text = "Поставщики";
            поставщикиToolStripMenuItem.Click += поставщикиToolStripMenuItem_Click;
            // 
            // партіїToolStripMenuItem
            // 
            партіїToolStripMenuItem.Name = "партіїToolStripMenuItem";
            партіїToolStripMenuItem.Size = new Size(206, 26);
            партіїToolStripMenuItem.Text = "Партії";
            партіїToolStripMenuItem.Click += партіїToolStripMenuItem_Click;
            // 
            // товариToolStripMenuItem
            // 
            товариToolStripMenuItem.Name = "товариToolStripMenuItem";
            товариToolStripMenuItem.Size = new Size(206, 26);
            товариToolStripMenuItem.Text = "Товари";
            товариToolStripMenuItem.Click += товариToolStripMenuItem_Click;
            // 
            // категоріяToolStripMenuItem
            // 
            категоріяToolStripMenuItem.Name = "категоріяToolStripMenuItem";
            категоріяToolStripMenuItem.Size = new Size(206, 26);
            категоріяToolStripMenuItem.Text = "Категорії";
            категоріяToolStripMenuItem.Click += категоріяToolStripMenuItem_Click;
            // 
            // працівникиToolStripMenuItem
            // 
            працівникиToolStripMenuItem.Name = "працівникиToolStripMenuItem";
            працівникиToolStripMenuItem.Size = new Size(206, 26);
            працівникиToolStripMenuItem.Text = "Працівники";
            працівникиToolStripMenuItem.Click += працівникиToolStripMenuItem_Click;
            // 
            // переоцінкаToolStripMenuItem
            // 
            переоцінкаToolStripMenuItem.Name = "переоцінкаToolStripMenuItem";
            переоцінкаToolStripMenuItem.Size = new Size(206, 26);
            переоцінкаToolStripMenuItem.Text = "Переоцінка";
            переоцінкаToolStripMenuItem.Click += переоцінкаToolStripMenuItem_Click;
            // 
            // списанняToolStripMenuItem
            // 
            списанняToolStripMenuItem.Name = "списанняToolStripMenuItem";
            списанняToolStripMenuItem.Size = new Size(206, 26);
            списанняToolStripMenuItem.Text = "Списання";
            списанняToolStripMenuItem.Click += списанняToolStripMenuItem_Click;
            // 
            // правилаСкидокToolStripMenuItem
            // 
            правилаСкидокToolStripMenuItem.Name = "правилаСкидокToolStripMenuItem";
            правилаСкидокToolStripMenuItem.Size = new Size(206, 26);
            правилаСкидокToolStripMenuItem.Text = "Правила Скидок";
            правилаСкидокToolStripMenuItem.Click += правилаСкидокToolStripMenuItem_Click;
            // 
            // продажіToolStripMenuItem
            // 
            продажіToolStripMenuItem.Name = "продажіToolStripMenuItem";
            продажіToolStripMenuItem.Size = new Size(206, 26);
            продажіToolStripMenuItem.Text = "продажі";
            продажіToolStripMenuItem.Click += продажіToolStripMenuItem_Click;
            // 
            // партіїПостачальниківToolStripMenuItem
            // 
            партіїПостачальниківToolStripMenuItem.Name = "партіїПостачальниківToolStripMenuItem";
            партіїПостачальниківToolStripMenuItem.Size = new Size(175, 24);
            партіїПостачальниківToolStripMenuItem.Text = "партії постачальників";
            партіїПостачальниківToolStripMenuItem.Click += партіїПостачальниківToolStripMenuItem_Click;
            // 
            // статистикаToolStripMenuItem
            // 
            статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            статистикаToolStripMenuItem.Size = new Size(95, 24);
            статистикаToolStripMenuItem.Text = "Статистика";
            статистикаToolStripMenuItem.Click += статистикаToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { queryEditToolStripMenuItem, editFormToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(55, 24);
            viewToolStripMenuItem.Text = "View";
            // 
            // queryEditToolStripMenuItem
            // 
            queryEditToolStripMenuItem.Name = "queryEditToolStripMenuItem";
            queryEditToolStripMenuItem.Size = new Size(157, 26);
            queryEditToolStripMenuItem.Text = "QueryEdit";
            queryEditToolStripMenuItem.Click += queryEditToolStripMenuItem_Click;
            // 
            // editFormToolStripMenuItem
            // 
            editFormToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem, deleteToolStripMenuItem, updateToolStripMenuItem });
            editFormToolStripMenuItem.Name = "editFormToolStripMenuItem";
            editFormToolStripMenuItem.Size = new Size(157, 26);
            editFormToolStripMenuItem.Text = "EditForm";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(141, 26);
            addToolStripMenuItem.Text = "Add";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(141, 26);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new Size(141, 26);
            updateToolStripMenuItem.Text = "Update";
            updateToolStripMenuItem.Click += updateToolStripMenuItem_Click;
            // 
            // buttonЗберегтиЗміниMainForm
            // 
            buttonЗберегтиЗміниMainForm.Location = new Point(618, 377);
            buttonЗберегтиЗміниMainForm.Name = "buttonЗберегтиЗміниMainForm";
            buttonЗберегтиЗміниMainForm.Size = new Size(170, 41);
            buttonЗберегтиЗміниMainForm.TabIndex = 1;
            buttonЗберегтиЗміниMainForm.Text = "Зберегти зміни";
            buttonЗберегтиЗміниMainForm.UseVisualStyleBackColor = true;
            buttonЗберегтиЗміниMainForm.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 53);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(776, 318);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            // 
            // button2
            // 
            button2.Location = new Point(186, 377);
            button2.Name = "button2";
            button2.Size = new Size(126, 41);
            button2.TabIndex = 3;
            button2.Text = "Вперед";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(36, 384);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textBoxЗнайтиMainForm
            // 
            textBoxЗнайтиMainForm.Location = new Point(663, 20);
            textBoxЗнайтиMainForm.Name = "textBoxЗнайтиMainForm";
            textBoxЗнайтиMainForm.Size = new Size(125, 27);
            textBoxЗнайтиMainForm.TabIndex = 6;
            // 
            // buttonЗнайтиMainForm
            // 
            buttonЗнайтиMainForm.Location = new Point(554, 20);
            buttonЗнайтиMainForm.Name = "buttonЗнайтиMainForm";
            buttonЗнайтиMainForm.Size = new Size(94, 29);
            buttonЗнайтиMainForm.TabIndex = 7;
            buttonЗнайтиMainForm.Text = "Знайти";
            buttonЗнайтиMainForm.UseVisualStyleBackColor = true;
            buttonЗнайтиMainForm.Click += buttonЗнайтиMainForm_Click;
            // 
            // buttonApplyFilter
            // 
            buttonApplyFilter.Location = new Point(318, 377);
            buttonApplyFilter.Name = "buttonApplyFilter";
            buttonApplyFilter.Size = new Size(193, 29);
            buttonApplyFilter.TabIndex = 8;
            buttonApplyFilter.Text = "Накласти фільтр";
            buttonApplyFilter.UseVisualStyleBackColor = true;
            buttonApplyFilter.Click += buttonApplyFilter_Click;
            // 
            // buttonClearFilter
            // 
            buttonClearFilter.Enabled = false;
            buttonClearFilter.Location = new Point(318, 409);
            buttonClearFilter.Name = "buttonClearFilter";
            buttonClearFilter.Size = new Size(193, 29);
            buttonClearFilter.TabIndex = 9;
            buttonClearFilter.Text = "Зняти фільтр";
            buttonClearFilter.UseVisualStyleBackColor = true;
            buttonClearFilter.Click += buttonClearFilter_Click;
            // 
            // buttonReprice
            // 
            buttonReprice.Location = new Point(517, 377);
            buttonReprice.Name = "buttonReprice";
            buttonReprice.Size = new Size(95, 61);
            buttonReprice.TabIndex = 10;
            buttonReprice.Text = "Авто-переоцінка";
            buttonReprice.UseVisualStyleBackColor = true;
            buttonReprice.Click += buttonReprice_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonReprice);
            Controls.Add(buttonClearFilter);
            Controls.Add(buttonApplyFilter);
            Controls.Add(buttonЗнайтиMainForm);
            Controls.Add(textBoxЗнайтиMainForm);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Controls.Add(buttonЗберегтиЗміниMainForm);
            Controls.Add(menuStrip1);
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem вихідToolStripMenuItem;
        private ToolStripMenuItem таблиціToolStripMenuItem;
        private ToolStripMenuItem поставщикиToolStripMenuItem;
        private ToolStripMenuItem партіїToolStripMenuItem;
        private ToolStripMenuItem товариToolStripMenuItem;
        private Button buttonЗберегтиЗміниMainForm;
        private DataGridView dataGridView1;
        private ToolStripMenuItem партіїПостачальниківToolStripMenuItem;
        private Button button2;
        private TextBox textBox1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem статистикаToolStripMenuItem;
        private ToolStripMenuItem queryEditToolStripMenuItem;
        private ToolStripMenuItem editFormToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem updateToolStripMenuItem;
        private ToolStripMenuItem категоріяToolStripMenuItem;
        private ToolStripMenuItem працівникиToolStripMenuItem;
        private ToolStripMenuItem переоцінкаToolStripMenuItem;
        private ToolStripMenuItem списанняToolStripMenuItem;
        private ToolStripMenuItem правилаСкидокToolStripMenuItem;
        private ToolStripMenuItem продажіToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBoxЗнайтиMainForm;
        private Button buttonЗнайтиMainForm;
        private Button buttonApplyFilter;
        private Button buttonClearFilter;
        private Button buttonReprice;
    }
}
