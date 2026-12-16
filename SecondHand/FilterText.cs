using System;
using System.Collections.Generic;
using System.Globalization;

namespace SecondHand
{
    // Допоміжні методи, які перетворюють значення на текст для BindingSource.Filter.
    public static class FilterText
    {
        // category_name IN ('Взуття','Верхній одяг')
        public static string InList(string column, List<string> values)
        {
            List<string> quoted = new List<string>();
            foreach (string value in values)
            {
                // апостроф усередині тексту подвоюється, інакше він закриє рядок
                quoted.Add("'" + value.Replace("'", "''") + "'");
            }
            return column + " IN (" + string.Join(",", quoted) + ")";
        }

        // дата у фільтрі пишеться між решітками: #2026-10-01#
        public static string Date(DateTime date)
        {
            return "#" + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "#";
        }
    }
}
