using Npgsql;
using System.Data;
namespace SecondHand
{
    public partial class Form1 : Form
    {
        private string conString = Db.ConnectionString;
        private NpgsqlDataAdapter adapter;
        private DataTable table;
        private BindingSource bs = new BindingSource();
        private BindingNavigator navigator;
        private string _tableName;


        public Form1()
        {
            InitializeComponent();

            navigator = new BindingNavigator(true);
            navigator.Dock = DockStyle.Bottom;
            Controls.Add(navigator);
            navigator.BindingSource = bs;
        }
        private void LoadData(string TableName)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(conString))
            {
                adapter = new NpgsqlDataAdapter($"SELECT * FROM \"{TableName}\"", conString);
                new NpgsqlCommandBuilder(adapter);

                table = new DataTable();
                adapter.Fill(table);

                bs.DataSource = table;
                dataGridView1.DataSource = bs;
                _tableName = TableName;
            }
        }

        private void поставщикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("supplier");
        }

        private void партіїToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("batch");
        }

        private void товариToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("item");
        }



        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bs.EndEdit();
                adapter.Update(table);
                MessageBox.Show("Зміни збережено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void партіїПостачальниківToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f2 = new Form2();
            f2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e) // button "Вперед" КЛІК ПЕРЕХІД НА N РЯДКІВ
        {
            int step = int.Parse(textBox1.Text);
            int currentIndex = bs.Position;
            int newIndex = currentIndex + step;
            if (newIndex >= bs.Count)
            {
                newIndex = bs.Count - 1;
            }
            else if (newIndex < 0)
            {
                newIndex = 0;
            }

            bs.Position = newIndex;
        }

        private void queryEditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var qe = new QueryEdit();
            qe.Show();

        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (_tableName)
            {
                case "supplier":
                    var addSupplier = new EditSupplierForm();
                    addSupplier.ShowDialog();
                    LoadData("supplier");
                    break;
                case "batch":
                    var addBatch = new EditBatchForm();
                    addBatch.ShowDialog();
                    LoadData("batch");
                    break;
                case "item":
                    var addItem = new EditItemForm();
                    addItem.ShowDialog();
                    LoadData("item");
                    break;
            }

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NpgsqlConnection sqlconn = new NpgsqlConnection(conString);
            try
            {
                var row = dataGridView1.CurrentRow;
                if (row == null)
                {
                    MessageBox.Show("Виберіть рядок");
                    return;
                }

                int id = Convert.ToInt32(row.Cells[_tableName + "_id"].Value);

                DialogResult result = MessageBox.Show(
                    "видалити?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (result == DialogResult.Yes)
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("DELETE FROM " + _tableName + 
                        " WHERE " + _tableName + "_id = @id",
                        sqlconn);
                    command.Parameters.AddWithValue("id", id);
                    command.ExecuteNonQuery();
                    LoadData(_tableName);
                }

            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.RestrictViolation || ex.SqlState == PostgresErrorCodes.ForeignKeyViolation) // заборона видалення ключів які є десь як FK
            {
                if (_tableName == "batch")
                {
                    MessageBox.Show("Партію неможливо видалити: в ній є товари");

                }
                else
                {
                    MessageBox.Show("Неможливо видалити запис: на нього посилаються інші дані");
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
            finally
            {
                sqlconn.Close();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Виберіть рядок");
                return;
            }
            switch (_tableName)
            {
                case "supplier":

                    int supplierId = Convert.ToInt32(row.Cells["supplier_id"].Value);
                    string supplierName = row.Cells["supplier_name"].Value?.ToString() ?? "";
                    string supplierType = row.Cells["supplier_type"].Value?.ToString() ?? "";
                    string supplierPhone = row.Cells["supplier_phone"].Value?.ToString() ?? "";
                    string supplierEmail = row.Cells["supplier_email"].Value?.ToString() ?? "";

                    var edit = new EditSupplierForm(supplierId, supplierName, supplierType, supplierPhone, supplierEmail);
                    edit.ShowDialog();
                    LoadData("supplier");

                    break;
                case "batch":

                    int batchId = Convert.ToInt32(row.Cells["batch_id"].Value);
                    int supplierIdForBatch = Convert.ToInt32(row.Cells["supplier_id"].Value);
                    decimal purchaseCostBatch = Convert.ToDecimal(row.Cells["purchase_cost"].Value); // TODO: в майбутньому треба змінити на decimal для цін типу 79.90
                    string invoiceNumberBatch = row.Cells["invoice_number"].Value.ToString();
                    decimal batchWeight = Convert.ToDecimal(row.Cells["batch_weight"].Value);
                    DateOnly receiptDateBatch = (DateOnly)row.Cells["receipt_date"].Value;
                    DateTime receiptDateTimeBatch = receiptDateBatch.ToDateTime(TimeOnly.MinValue); // перетворення з DateOnly в DateTime  

                    var editBatch = new EditBatchForm(batchId, supplierIdForBatch, purchaseCostBatch, invoiceNumberBatch, batchWeight, receiptDateTimeBatch);
                    editBatch.ShowDialog();
                    LoadData("batch");

                    break;
                case "item":

                    int item_id = Convert.ToInt32(row.Cells["item_id"].Value);
                    string item_condition = row.Cells["item_condition"].Value.ToString();
                    string item_size = row.Cells["item_size"].Value.ToString();
                    decimal initial_price = Convert.ToDecimal(row.Cells["initial_price"].Value);
                    decimal current_price = Convert.ToDecimal(row.Cells["current_price"].Value);
                    DateOnly listing_date = (DateOnly)row.Cells["listing_date"].Value;
                    DateTime listing_dateTime = listing_date.ToDateTime(TimeOnly.MinValue);
                    string item_status = row.Cells["item_status"].Value.ToString();
                    int batch_id = Convert.ToInt32(row.Cells["batch_id"].Value);
                    int category_id = Convert.ToInt32(row.Cells["category_id"].Value);
                    string item_name = row.Cells["item_name"].Value.ToString();


                    var editItem = new EditItemForm(item_id, item_condition, item_size, initial_price, current_price, listing_dateTime, item_status, batch_id, category_id, item_name);
                    editItem.ShowDialog();
                    LoadData("item");
                    break;
                default:
                    MessageBox.Show("Помилка при обранні рядка для \"Update\"");
                    break;
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void таблиціToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void категоріяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("category");
        }

        private void працівникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("employee");
        }

        private void переоцінкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("repricing");
        }

        private void списанняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("write_off");
        }

        private void правилаСкидокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("discount_rule");
        }

        private void продажіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData("sale");
        }
    }
}
