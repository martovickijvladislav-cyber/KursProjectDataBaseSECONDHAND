using Npgsql;
using System.Data;
namespace SecondHand
{
    public partial class Form1 : Form
    {
        private string conString = Db.ConnectionString;
        private NpgsqlDataAdapter _adapter;
        private DataTable table;
        private BindingSource bs = new BindingSource();
        private BindingNavigator navigator;
        private string _tableName;
        private string _searchText = "";
        private ItemFilter _itemFilter = new ItemFilter();
        private BatchFilter _batchFilter = new BatchFilter();

        public Form1()
        {
            InitializeComponent();

            navigator = new BindingNavigator(true);
            navigator.Dock = DockStyle.Bottom;
            Controls.Add(navigator);
            navigator.BindingSource = bs;

        }
        private void SetReadOnlyMode(bool readOnly)
        {
            dataGridView1.ReadOnly = readOnly;
            dataGridView1.AllowUserToAddRows = !readOnly;
            bs.AllowNew = !readOnly;
            buttonЗберегтиЗміниMainForm.Enabled = !readOnly;
            navigator.DeleteItem.Visible = !readOnly;

        }
        private bool RowMatches(DataGridViewRow row)
        {
            switch (_tableName)
            {
                case "batch":
                    return (row.Cells["invoice_number"].Value.ToString().Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                        || row.Cells["supplier_name"].Value.ToString().Contains(_searchText, StringComparison.OrdinalIgnoreCase));
                case "item":
                    return (int.TryParse(_searchText, out int id) && Convert.ToInt32(row.Cells["item_id"].Value) == id)
                        || row.Cells["item_name"].Value.ToString().Contains(_searchText, StringComparison.OrdinalIgnoreCase);

                default:
                    return false;
            }
        }
        private void HighlightSearch()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (_searchText != "" && RowMatches(row))
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = Color.Empty;
            }
        }

        // накладає на грід збережений фільтр поточної таблиці
        private void ApplyCurrentFilter()
        {
            string filter = "";
            if (_tableName == "item") filter = _itemFilter.ToFilterString();
            if (_tableName == "batch") filter = _batchFilter.ToFilterString();
            bs.Filter = filter;
            buttonClearFilter.Enabled = filter != "";
        }

        private void LoadData(string TableName)
        {
            bs.RemoveFilter(); // старий фільтр посилається на стовпці попередньої таблиці
            _searchText = "";
            textBoxЗнайтиMainForm.Text = "";
            using (NpgsqlConnection connection = new NpgsqlConnection(conString))
            {
                _tableName = TableName;


                table = new DataTable();
                bs.DataSource = table;
                dataGridView1.DataSource = bs;

                string query;
                switch (_tableName)
                {
                    case "item":

                        query = @"SELECT item.item_id, item.item_name, item.item_size, item.item_condition, 
                            item.initial_price, item.current_price, item.listing_date, 
                            item.item_status, item.batch_id, item.category_id, batch.invoice_number,
                            batch.receipt_date::timestamp as receipt_date,
                            category.category_name, supplier.supplier_name, 
                            COALESCE(write_off.write_off_date - item.listing_date,
	                            sale.sale_date - item.listing_date,
	                            CURRENT_DATE - item.listing_date 
                            ) as ""днів у продажу"", 
                            ROUND((initial_price - current_price) / initial_price * 100) as ""відсоток зниження""

                            FROM public.item
                            JOIN batch ON batch.batch_id = item.batch_id
                            JOIN category on category.category_id = item.category_id
                            JOIN supplier on supplier.supplier_id = batch.supplier_id
                            LEFT JOIN public.write_off on item.item_id = write_off.item_id
                            left join public.sale on sale.item_id = item.item_id
                            ";
                        _adapter = new NpgsqlDataAdapter(query, connection);
                        _adapter.Fill(table);

                        SetReadOnlyMode(true);
                        break;
                    case "batch":
                        query = @"SELECT batch.batch_id, batch.invoice_number, 
                            batch.receipt_date::timestamp as receipt_date, batch.batch_weight, batch.purchase_cost, 
                            batch.supplier_id, supplier.supplier_name,
                            COALESCE(SUM(item.initial_price), 0) as ""загальна вартість""
                            FROM public.batch
                            join supplier on batch.supplier_id = supplier.supplier_id
                            left join item on batch.batch_id = item.batch_id
                            GROUP BY batch.batch_id, supplier.supplier_id
                            ORDER BY batch.batch_id";


                        _adapter = new NpgsqlDataAdapter(query, connection);
                        _adapter.Fill(table);
                        SetReadOnlyMode(true);
                        break;

                    default:

                        query = $"SELECT * FROM \"{TableName}\"";
                        _adapter = new NpgsqlDataAdapter(query, conString);
                        new NpgsqlCommandBuilder(_adapter);

                        _adapter.Fill(table);
                        SetReadOnlyMode(false);
                        break;
                }

                ApplyCurrentFilter();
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
                _adapter.Update(table);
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
                    DateTime receiptDateTimeBatch = Convert.ToDateTime(row.Cells["receipt_date"].Value);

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

        private void buttonЗнайтиMainForm_Click(object sender, EventArgs e)
        {
            if (_tableName != "item" && _tableName != "batch")
            {
                MessageBox.Show("Пошук працює тільки для товарів та партій");
                return;
            }
            _searchText = textBoxЗнайтиMainForm.Text.Trim();
            HighlightSearch();
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightSearch();
        }

        private void buttonApplyFilter_Click(object sender, EventArgs e)
        {
            if (_tableName != "item" && _tableName != "batch")
            {
                MessageBox.Show("Фільтр працює тільки для товарів");
                return;
            }
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Таблиця порожня, фільтрувати нічого");
                return;
            }

            if (_tableName == "item")
            {
                using var form = new FilterItemForm(_itemFilter, table);
                if (form.ShowDialog() != DialogResult.OK) return;
                _itemFilter = form.Filter;
            }
            if (_tableName == "batch")
            {
                using var form = new FilterBatchForm(_batchFilter, table);
                if (form.ShowDialog() != DialogResult.OK) return;
                _batchFilter = form.Filter;


            }
            ApplyCurrentFilter();
        }

        private void buttonClearFilter_Click(object sender, EventArgs e)
        {
            if (_tableName == "item") _itemFilter = new ItemFilter();
            if (_tableName == "batch") _batchFilter = new BatchFilter();

            ApplyCurrentFilter();
        }

        private void buttonReprice_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show(
                "Застосувати правила знижок до всіх товарів у продажу?\nЦіни буде знижено, а зміни записано в журнал переоцінки.",
                "Автопереоцінка", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                int count = Repricing.Run();
                MessageBox.Show(count == 0
                    ? "Усі ціни вже актуальні, переоцінка не потрібна."
                    : $"Переоцінено товарів: {count}.",
                    "Автопереоцінка", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_tableName != null) LoadData(_tableName);
            }
            catch (Exception ex) // видалити
            {
                // Збираємо весь ланцюжок вкладених винятків, щоб побачити справжню причину
                string details = "";
                for (Exception? inner = ex; inner != null; inner = inner.InnerException)
                    details += inner.GetType().Name + ": " + inner.Message + "\n";

                MessageBox.Show("Не вдалося виконати переоцінку, зміни скасовано.\n" + details,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new StatisticsForm();
            form.ShowDialog(this);
        }
    }
}
