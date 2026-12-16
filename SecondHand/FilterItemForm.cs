using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SecondHand
{
    public partial class FilterItemForm : Form
    {
        // крайні значення з таблиці: якщо межа стоїть на них, обмеження немає
        private decimal _priceMin, _priceMax;
        private int _daysMin, _daysMax;
        private DateTime _dateMin, _dateMax;

        // результат роботи вікна, Form1 забирає його після натискання OK
        public ItemFilter Filter { get; private set; }

        public FilterItemForm(ItemFilter current, DataTable table)
        {
            InitializeComponent();
            Filter = current;

            // new DataView(table) бачить усі рядки, навіть якщо на гріді вже є фільтр
            DataTable categories = new DataView(table).ToTable(true, "category_name");
            foreach (DataRow row in categories.Select("", "category_name"))
            {
                string name = row["category_name"].ToString()!;
                checkedListBoxCategories.Items.Add(name, current.Categories.Contains(name));
            }
            for (int i = 0; i < checkedListBoxConditions.Items.Count; i++)
            {
                string condition = checkedListBoxConditions.Items[i].ToString()!;
                checkedListBoxConditions.SetItemChecked(i, current.Conditions.Contains(condition));
            }

            _priceMin = Convert.ToDecimal(table.Compute("MIN(current_price)", ""));
            _priceMax = Convert.ToDecimal(table.Compute("MAX(current_price)", ""));
            SetNumber(numPriceFrom, current.PriceFrom ?? _priceMin, _priceMin, _priceMax);
            SetNumber(numPriceTo, current.PriceTo ?? _priceMax, _priceMin, _priceMax);

            _daysMin = Convert.ToInt32(table.Compute("MIN([днів у продажу])", ""));
            _daysMax = Convert.ToInt32(table.Compute("MAX([днів у продажу])", ""));
            SetNumber(numDaysFrom, current.DaysFrom ?? _daysMin, _daysMin, _daysMax);
            SetNumber(numDaysTo, current.DaysTo ?? _daysMax, _daysMin, _daysMax);

            _dateMin = Convert.ToDateTime(table.Compute("MIN(receipt_date)", ""));
            _dateMax = Convert.ToDateTime(table.Compute("MAX(receipt_date)", ""));
            dateReceiptFrom.MinDate = _dateMin;
            dateReceiptFrom.MaxDate = _dateMax;
            dateReceiptTo.MinDate = _dateMin;
            dateReceiptTo.MaxDate = _dateMax;
            dateReceiptFrom.Value = current.ReceiptFrom ?? _dateMin;
            dateReceiptTo.Value = current.ReceiptTo ?? _dateMax;
        }

        private void SetNumber(NumericUpDown control, decimal value, decimal min, decimal max)
        {
            control.Minimum = min;
            control.Maximum = max;
            // Clamp: після переоцінки збережене значення могло вийти за нові межі
            control.Value = Math.Clamp(value, min, max);
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (numPriceFrom.Value > numPriceTo.Value
                || numDaysFrom.Value > numDaysTo.Value
                || dateReceiptFrom.Value.Date > dateReceiptTo.Value.Date)
            {
                MessageBox.Show("Значення «Від» не може бути більшим за «До»");
                DialogResult = DialogResult.None; // вікно залишається відкритим
                return;
            }

            ItemFilter result = new ItemFilter();
            foreach (object item in checkedListBoxCategories.CheckedItems)
            {
                result.Categories.Add(item.ToString()!);
            }
            foreach (object item in checkedListBoxConditions.CheckedItems)
            {
                result.Conditions.Add(item.ToString()!);
            }
            if (numPriceFrom.Value > _priceMin) result.PriceFrom = numPriceFrom.Value;
            if (numPriceTo.Value < _priceMax) result.PriceTo = numPriceTo.Value;
            if (numDaysFrom.Value > _daysMin) result.DaysFrom = (int)numDaysFrom.Value;
            if (numDaysTo.Value < _daysMax) result.DaysTo = (int)numDaysTo.Value;
            if (dateReceiptFrom.Value.Date > _dateMin) result.ReceiptFrom = dateReceiptFrom.Value.Date;
            if (dateReceiptTo.Value.Date < _dateMax) result.ReceiptTo = dateReceiptTo.Value.Date;
            Filter = result;
        }
    }
}
