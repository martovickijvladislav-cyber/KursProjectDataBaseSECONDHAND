using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace SecondHand
{
    public class ItemFilter
    {
        public List<string> Categories = new List<string>();
        public List<string> Conditions = new List<string>();
        public decimal? PriceFrom;
        public decimal? PriceTo;
        public int? DaysFrom;      
        public int? DaysTo;        
        // TODO: DaysFrom, DaysTo — сам, по аналогии

        public string ToFilterString()
        {
            List<string> parts = new List<string>();
            if (PriceFrom.HasValue)
            {
                parts.Add("current_price >= " + PriceFrom.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (Categories.Count > 0)
            {
                List<string> quoted = new List<string>();
                foreach (string c in Categories)
                {
                    quoted.Add("'" + c + "'");                     
                }
                parts.Add("category_name IN (" + string.Join(",", quoted) + ")");
            }
            if (Conditions.Count > 0)
            {
                List<string> quoted = new List<string>();
                foreach (string c in Conditions)
                {
                    quoted.Add("'" + c + "'");
                }
                parts.Add("item_condition IN (" + string.Join(",", quoted) + ")");
            }
            if (PriceTo.HasValue)
            {
                parts.Add("current_price <= " + PriceTo.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (DaysFrom.HasValue)
            {
                parts.Add("[днів у продажу] >= " + DaysFrom.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (DaysTo.HasValue)
            {
                parts.Add("[днів у продажу] <= " + DaysTo.Value.ToString(CultureInfo.InvariantCulture));
            }
            return string.Join(" AND ", parts); 
        }
}
}
