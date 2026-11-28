using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace SecondHand
{
    public partial class EditItemForm : Form
    {
        private bool _edit;
        private int _batchId;
        private int _itemId;
        private int _categoryId; 
 
        private string _conString = Db.ConnectionString;
        private DateTime _listingDate;


        public EditItemForm() // add
        {
            _edit = false;
            InitializeComponent();

            using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
            {
                NpgsqlDataAdapter adapterBatch = new NpgsqlDataAdapter("SELECT batch_id, invoice_number " +
                    "FROM batch", sqlconn);

                DataTable dtBatch = new DataTable();

                adapterBatch.Fill(dtBatch);
                comboBoxBatchNameEditItemForm.DataSource = dtBatch;
                comboBoxBatchNameEditItemForm.ValueMember = "batch_id";
                comboBoxBatchNameEditItemForm.DisplayMember = "invoice_number";
                comboBoxBatchNameEditItemForm.SelectedValue = _batchId;

                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT DISTINCT item_size " +
                    "FROM item;" +
                    "SELECT DISTINCT item_condition FROM ITEM;" +
                    "SELECT DISTINCT item_status FROM ITEM;" +
                    "select category_id, category_name from category;" +
                    "select batch_id, invoice_number from batch", sqlconn);

                DataSet dtSet = new DataSet();

                adapter.Fill(dtSet);


                comboBoxItemCondition.DataSource = dtSet.Tables[1];
                comboBoxItemSize.DataSource = dtSet.Tables[0];
                comboBoxItemStatusEditItemForm.DataSource = dtSet.Tables[2];
                comboBoxItemCategoryEditItemForm.DataSource = dtSet.Tables[3];

                comboBoxItemCondition.ValueMember = "item_condition";
                comboBoxItemCondition.DisplayMember = "item_condition";

                comboBoxItemSize.ValueMember = "item_size";
                comboBoxItemSize.DisplayMember = "item_size";

                comboBoxItemStatusEditItemForm.ValueMember = "item_status";
                comboBoxItemStatusEditItemForm.DisplayMember = "item_status";

                comboBoxItemCategoryEditItemForm.ValueMember = "category_id";
                comboBoxItemCategoryEditItemForm.DisplayMember = "category_name";

            }

        }
        public EditItemForm(int item_id, string item_condition, string item_size, decimal initial_price, decimal current_price, DateTime listing_date, string item_status, int batch_id, int category_id, string item_name) // update
        {
            _edit = true;
            _batchId = batch_id;
            _itemId = item_id;
            _categoryId = category_id;
            
            InitializeComponent();

            using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
            {
                NpgsqlDataAdapter adapterBatch = new NpgsqlDataAdapter("SELECT batch_id, invoice_number " +
                    "FROM batch", sqlconn);

                DataTable dtBatch = new DataTable();

                adapterBatch.Fill(dtBatch);
                comboBoxBatchNameEditItemForm.DataSource = dtBatch;
                comboBoxBatchNameEditItemForm.ValueMember = "batch_id";
                comboBoxBatchNameEditItemForm.DisplayMember = "invoice_number";
                comboBoxBatchNameEditItemForm.SelectedValue = _batchId;

                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT DISTINCT item_size " +
                    "FROM item;" +
                    "SELECT DISTINCT item_condition FROM ITEM;" +
                    "SELECT DISTINCT item_status FROM ITEM;" +
                    "select category_id, category_name from category;" +
                    "select batch_id, invoice_number from batch", sqlconn);

                DataSet dtSet = new DataSet();

                adapter.Fill(dtSet);


                comboBoxItemCondition.DataSource = dtSet.Tables[1];
                comboBoxItemSize.DataSource = dtSet.Tables[0];
                comboBoxItemStatusEditItemForm.DataSource = dtSet.Tables[2];
                comboBoxItemCategoryEditItemForm.DataSource = dtSet.Tables[3];

                textBoxCurrentPrice.Text = current_price.ToString();
                textBoxInitialPrice.Text = initial_price.ToString();
                dateTimePickerListingDate.Value = listing_date;


                comboBoxItemCondition.ValueMember = "item_condition";
                comboBoxItemCondition.DisplayMember = "item_condition";
                comboBoxItemCondition.SelectedValue = item_condition;

                comboBoxItemSize.ValueMember = "item_size";
                comboBoxItemSize.DisplayMember = "item_size";
                comboBoxItemSize.SelectedValue = item_size;

                comboBoxItemStatusEditItemForm.ValueMember = "item_status";
                comboBoxItemStatusEditItemForm.DisplayMember = "item_status";
                comboBoxItemStatusEditItemForm.SelectedValue = item_status;

                comboBoxItemCategoryEditItemForm.ValueMember = "category_id";
                comboBoxItemCategoryEditItemForm.DisplayMember = "category_name";
                comboBoxItemCategoryEditItemForm.SelectedValue = category_id;

               
                textBoxItemNameEditItemForm.Text = item_name;
            }
        }

        private void buttonOKEditItemForm_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(textBoxInitialPrice.Text, out decimal initialPrice))
            {
                MessageBox.Show("Введіть число до \"initialPrice\"");
                return;
            }
            if (!decimal.TryParse(textBoxCurrentPrice.Text, out decimal currentPrice))
            {
                MessageBox.Show("Введіть число до \"currentPrice\"");
                return;
            }
            if (textBoxItemNameEditItemForm.Text == "")
            {
                MessageBox.Show("Заповніть \"ItemName\"");
                return;
            }
            if (_edit)
            {
                using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("UPDATE item " +
                        "SET item_condition = @condition, item_size = @size, " +
                        "initial_price = @initial_price, current_price = @current_price, " +
                        "listing_date = @listing_date, item_status = @item_status, batch_id = " +
                        "@batch_id, category_id = @category_id, item_name = @item_name " +
                        "WHERE item_id = @item_id;",
                        sqlconn);

                    command.Parameters.AddWithValue("condition", comboBoxItemCondition.SelectedValue);
                    command.Parameters.AddWithValue("size", comboBoxItemSize.SelectedValue);
                    command.Parameters.AddWithValue("initial_price", initialPrice);
                    command.Parameters.AddWithValue("current_price", currentPrice);
                    command.Parameters.AddWithValue("listing_date", dateTimePickerListingDate.Value);
                    command.Parameters.AddWithValue("item_status", comboBoxItemStatusEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("batch_id", comboBoxBatchNameEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("category_id", comboBoxItemCategoryEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("item_name", textBoxItemNameEditItemForm.Text.ToString());
                    command.Parameters.AddWithValue("item_id", _itemId);

                    command.ExecuteNonQuery();
                    Close();
                }
            }
            else
            {
                using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("INSERT INTO item" +
                        "(item_condition, item_size, initial_price, current_price, listing_date, item_status, batch_id, category_id, item_name)" +
                        "VALUES (@condition, @size, @initial_price, @current_price, @listing_date, @item_status, @batch_id, @category_id, @item_name);",
                        sqlconn);

                    command.Parameters.AddWithValue("condition", comboBoxItemCondition.SelectedValue);
                    command.Parameters.AddWithValue("size", comboBoxItemSize.SelectedValue);
                    command.Parameters.AddWithValue("initial_price", initialPrice);
                    command.Parameters.AddWithValue("current_price", currentPrice);
                    command.Parameters.AddWithValue("listing_date", dateTimePickerListingDate.Value);
                    command.Parameters.AddWithValue("item_status", comboBoxItemStatusEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("batch_id", comboBoxBatchNameEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("category_id", comboBoxItemCategoryEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("item_name", textBoxItemNameEditItemForm.Text.ToString());

                    command.ExecuteNonQuery();
                    Close();
                }
            }
        }

        private void buttonCancelEditItemForm_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
