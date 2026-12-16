using System;
using System.Data;
using System.Windows.Forms;

namespace SecondHand
{
    public partial class FilterBatchForm : Form
    {
        private DateTime _dateMin, _dateMax;
        public BatchFilter Filter { get; private set; }
        public FilterBatchForm(BatchFilter current, DataTable table)
        {
            InitializeComponent();
            Filter = current;
            DataTable suppliers = new DataView(table).ToTable(true, "supplier_name");
            foreach (DataRow row in suppliers.Select("", "supplier_name"))
            {
                string name = row["supplier_name"].ToString()!;
                checkedListBoxSuppliers.Items.Add(name, current.Suppliers.Contains(name));
            }

            _dateMin = Convert.ToDateTime(table.Compute("MIN(receipt_date)", ""));
            _dateMax = Convert.ToDateTime(table.Compute("MAX(receipt_date)", ""));
            dateReceiptFrom.MinDate = _dateMin;
            dateReceiptFrom.MaxDate = _dateMax;
            dateReceiptTo.MinDate = _dateMin;
            dateReceiptTo.MaxDate = _dateMax;
            dateReceiptFrom.Value = current.ReceiptFrom ?? _dateMin;
            dateReceiptTo.Value = current.ReceiptTo ?? _dateMax;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (dateReceiptFrom.Value.Date > dateReceiptTo.Value.Date)
            {
                MessageBox.Show("Значення «Від» не може бути більшим за «До»");
                DialogResult = DialogResult.None; // вікно залишається відкритим
                return;
            }
            BatchFilter result = new BatchFilter();

            foreach (object supplier in checkedListBoxSuppliers.CheckedItems)
            {
                result.Suppliers.Add(supplier.ToString()!);
            }
            if (dateReceiptFrom.Value.Date > _dateMin) result.ReceiptFrom = dateReceiptFrom.Value.Date;
            if (dateReceiptTo.Value.Date < _dateMax) result.ReceiptTo = dateReceiptTo.Value.Date;
            Filter = result;
        }
    }
}
