using System;
using System.Collections.Generic;
using System.Globalization;

namespace SecondHand
{
    // Зберігає значення, вибрані у вікні фільтра товарів.
    // null або порожній список означає «обмеження немає».
    public class ItemFilter
    {
        public List<string> Categories = new List<string>();
        public List<string> Conditions = new List<string>();
        public decimal? PriceFrom;
        public decimal? PriceTo;
        public int? DaysFrom;
        public int? DaysTo;
        public DateTime? ReceiptFrom;
        public DateTime? ReceiptTo;

        public string ToFilterString()
        {
            List<string> parts = new List<string>();
            if (Categories.Count > 0)
            {
                parts.Add(FilterText.InList("category_name", Categories));
            }
            if (Conditions.Count > 0)
            {
                parts.Add(FilterText.InList("item_condition", Conditions));
            }
            if (PriceFrom.HasValue)
            {
                parts.Add("current_price >= " + PriceFrom.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (PriceTo.HasValue)
            {
                parts.Add("current_price <= " + PriceTo.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (DaysFrom.HasValue)
            {
                parts.Add("[днів у продажу] >= " + DaysFrom.Value);
            }
            if (DaysTo.HasValue)
            {
                parts.Add("[днів у продажу] <= " + DaysTo.Value);
            }
            if (ReceiptFrom.HasValue)
            {
                parts.Add("receipt_date >= " + FilterText.Date(ReceiptFrom.Value));
            }
            if (ReceiptTo.HasValue)
            {
                parts.Add("receipt_date <= " + FilterText.Date(ReceiptTo.Value));
            }
            return string.Join(" AND ", parts);
        }
    }
}
