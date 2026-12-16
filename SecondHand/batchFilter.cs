using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SecondHand
{

    public class BatchFilter
    {
        public List<string> Suppliers = new List<string>();
        public DateTime? ReceiptFrom;
        public DateTime? ReceiptTo;

        public string ToFilterString()
        {
            List<string> parts = new List<string>();
            if (Suppliers.Count > 0)
            {
                parts.Add(FilterText.InList("supplier_name", Suppliers));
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
