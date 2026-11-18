using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace SecondHand
{
    public partial class EditBatchForm : Form
    {
        private int _batchId;
        private bool _edit;
        private int _supplierId;
        private string _conString = "Host=localhost;Port=5432;Database=secondhand;Username=postgres;Password=4sdr3423#22";
        public EditBatchForm()
        {
            InitializeComponent();
            _edit = false;

            using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
            {
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT supplier_id, supplier_name " +
                    "FROM supplier"
                    , _conString);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                supplierEditBatchFormСomboBox.DataSource = dt;
                supplierEditBatchFormСomboBox.DisplayMember = "supplier_name";
                supplierEditBatchFormСomboBox.ValueMember = "supplier_id";
                supplierEditBatchFormСomboBox.SelectedValue = _supplierId;

            }
        }

        public EditBatchForm(int batchId, int supplierIdForBatch, int purchaseCostBatch, int invoiceNumberBatch, int batchWeight, DateTime receiptDateBatch)
        {
            InitializeComponent();
            _edit = true;
            _supplierId = supplierIdForBatch;
            _batchId = batchId;

            purchaseCostEditBatchFormTextBox.Text = purchaseCostBatch.ToString();
            invoiceNumberEditBatchFormTextBox.Text = invoiceNumberBatch.ToString();
            batchWeightEditBatchFormTextBox.Text = batchWeight.ToString();
            receiptDateEditBatchFormDateTimePicker.Value = receiptDateBatch;

            using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
            {
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT supplier_id, supplier_name " +
                    "FROM supplier"
                    , _conString);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                supplierEditBatchFormСomboBox.DataSource = dt;
                supplierEditBatchFormСomboBox.DisplayMember = "supplier_name";
                supplierEditBatchFormСomboBox.ValueMember = "supplier_id";
                supplierEditBatchFormСomboBox.SelectedValue = _supplierId;

            }
        }

        private void okEditBatchFormButton_Click(object sender, EventArgs e)
        {
            if (_edit) // для змінни
            {
                if (!int.TryParse(purchaseCostEditBatchFormTextBox.Text, out int purchaseCost))
                {
                    MessageBox.Show("Введіть число до \"purchaseCost\"");
                    return;
                }
                if (!int.TryParse(batchWeightEditBatchFormTextBox.Text, out int batchWeight))
                {
                    MessageBox.Show("Введіть число до \"batchWeight\"");
                    return;
                }
                if (!int.TryParse(invoiceNumberEditBatchFormTextBox.Text, out int invoiceNumber))
                {
                    MessageBox.Show("Введіть число до \"invoiceNumber\"");
                    return;
                }
                if (supplierEditBatchFormСomboBox.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть \"supplier\"");
                    return;
                }
                using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("UPDATE batch " +
                        "SET purchase_cost = @purchase_cost, receipt_date = @receipt_date, invoice_number = @invoice_number, batch_weight = @batch_weight, supplier_id = @supplier_id " +
                        "WHERE batch_id = @batch_id;",
                        sqlconn);

                    command.Parameters.AddWithValue("purchase_cost", purchaseCost);
                    command.Parameters.AddWithValue("receipt_date", receiptDateEditBatchFormDateTimePicker.Value);
                    command.Parameters.AddWithValue("invoice_number", invoiceNumber);
                    command.Parameters.AddWithValue("batch_weight", batchWeight);
                    command.Parameters.AddWithValue("supplier_id", supplierEditBatchFormСomboBox.SelectedValue);
                    command.Parameters.AddWithValue("batch_id", _batchId);

                    command.ExecuteNonQuery();

                    Close();
                }
            }
            else // для Add
            {
                if (!int.TryParse(purchaseCostEditBatchFormTextBox.Text, out int purchaseCost))
                {
                    MessageBox.Show("Введіть число до \"purchaseCost\"");
                    return;
                }
                if (!int.TryParse(batchWeightEditBatchFormTextBox.Text, out int batchWeight))
                {
                    MessageBox.Show("Введіть число до \"batchWeight\"");
                    return;
                }
                if (!int.TryParse(invoiceNumberEditBatchFormTextBox.Text, out int invoiceNumber))
                {
                    MessageBox.Show("Введіть число до \"invoiceNumber\"");
                    return;
                }
                if (supplierEditBatchFormСomboBox.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть \"supplier\"");
                    return;
                }

                using (NpgsqlConnection sqlconn = new NpgsqlConnection(_conString))
                {
                    sqlconn.Open();
                    NpgsqlCommand command = new NpgsqlCommand("INSERT INTO batch "
                        + "(purchase_cost, receipt_date, invoice_number, batch_weight, supplier_id) " +
                        "VALUES (@purchase_cost, @receipt_date, @invoice_number, @batch_weight, @supplier_id)",
                        sqlconn);

                    command.Parameters.AddWithValue("purchase_cost", purchaseCost);
                    command.Parameters.AddWithValue("receipt_date", receiptDateEditBatchFormDateTimePicker.Value);
                    command.Parameters.AddWithValue("invoice_number", invoiceNumber);
                    command.Parameters.AddWithValue("batch_weight", batchWeight);
                    command.Parameters.AddWithValue("supplier_id", supplierEditBatchFormСomboBox.SelectedValue);

                    command.ExecuteNonQuery();

                    Close();
                }
            }
        }

        private void CancelEditBatchFormButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
