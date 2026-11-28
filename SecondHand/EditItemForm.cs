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
 
        private string _conString = "Host=localhost;Port=5432;Database=secondhand;Username=postgres;Password=4sdr3423#22";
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

                NpgsqlDataAdapter adapterItem = new NpgsqlDataAdapter("SELECT DISTINCT item_size " + 
                    "FROM item;" +
                    "SELECT DISTINCT item_condition FROM ITEM;" +
                    "SELECT DISTINCT item_status FROM ITEM;", sqlconn);

                DataSet dtSet = new DataSet();
                    
                adapterItem.Fill(dtSet);

                
                comboBoxItemCondition.DataSource = dtSet.Tables[1];
                comboBoxItemSize.DataSource = dtSet.Tables[0];
                comboBoxItemStatusEditItemForm.DataSource = dtSet.Tables[2];

                comboBoxItemCondition.ValueMember = "item_condition";
                comboBoxItemCondition.DisplayMember = "item_condition";

                comboBoxItemSize.ValueMember = "item_size";
                comboBoxItemSize.DisplayMember = "item_size";

                comboBoxItemStatusEditItemForm.ValueMember = "item_status";
                comboBoxItemStatusEditItemForm.DisplayMember = "item_status";
            }
            
        }
        public EditItemForm(int item_id, string item_condition, string item_size, int initial_price, int current_price, DateTime listing_date, string item_status, int batch_id) // update
        {
            _edit = true;
            _batchId = batch_id;
            _itemId = item_id;
            
            
            InitializeComponent();

            using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
            {
                NpgsqlDataAdapter adapterBatch = new NpgsqlDataAdapter("SELECT batch_id " +
                    "FROM batch", sqlconn);

                DataTable dtBatch = new DataTable();

                adapterBatch.Fill(dtBatch);
                comboBoxBatchNameEditItemForm.DataSource = dtBatch;
                comboBoxBatchNameEditItemForm.ValueMember = "batch_id";
                comboBoxBatchNameEditItemForm.SelectedValue = _batchId;

                NpgsqlDataAdapter adapterItem = new NpgsqlDataAdapter("SELECT DISTINCT item_size " +
                    "FROM item;" +
                    "SELECT DISTINCT item_condition FROM ITEM;" +
                    "SELECT DISTINCT item_status FROM ITEM;", sqlconn);

                DataSet dtSet = new DataSet();

                adapterItem.Fill(dtSet);


                comboBoxItemCondition.DataSource = dtSet.Tables[1];
                comboBoxItemSize.DataSource = dtSet.Tables[0];
                comboBoxItemStatusEditItemForm.DataSource = dtSet.Tables[2];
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


            }
        }

        private void buttonOKEditItemForm_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxInitialPrice.Text, out int initialPrice))
            {
                MessageBox.Show("Введіть число до \"initialPrice\"");
                return;
            }
            if (!int.TryParse(textBoxCurrentPrice.Text, out int currentPrice))
            {
                MessageBox.Show("Введіть число до \"currentPrice\"");
                return;
            }
            if (_edit)
            {
                using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("UPDATE item " +
                        "SET item_condition = @condition, item_size = @size, initial_price = @initial_price, current_price = @current_price, listing_date = @listing_date, item_status = @item_status, batch_id = @batch_id " +
                        "WHERE item_id = @item_id;",
                        sqlconn);

                    command.Parameters.AddWithValue("condition", comboBoxItemCondition.SelectedValue);
                    command.Parameters.AddWithValue("size", comboBoxItemSize.SelectedValue);
                    command.Parameters.AddWithValue("initial_price", initialPrice);
                    command.Parameters.AddWithValue("current_price", currentPrice);
                    command.Parameters.AddWithValue("listing_date", dateTimePickerListingDate.Value);
                    command.Parameters.AddWithValue("item_status", comboBoxItemStatusEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("batch_id", comboBoxBatchNameEditItemForm.SelectedValue);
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
                        "(item_condition, item_size, initial_price, current_price, listing_date, item_status, batch_id)" +
                        "VALUES (@condition, @size, @initial_price, @current_price, @listing_date, @item_status, @batch_id);",
                        sqlconn);

                    command.Parameters.AddWithValue("condition", comboBoxItemCondition.SelectedValue);
                    command.Parameters.AddWithValue("size", comboBoxItemSize.SelectedValue);
                    command.Parameters.AddWithValue("initial_price", initialPrice);
                    command.Parameters.AddWithValue("current_price", currentPrice);
                    command.Parameters.AddWithValue("listing_date", dateTimePickerListingDate.Value);
                    command.Parameters.AddWithValue("item_status", comboBoxItemStatusEditItemForm.SelectedValue);
                    command.Parameters.AddWithValue("batch_id", comboBoxBatchNameEditItemForm.SelectedValue);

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
