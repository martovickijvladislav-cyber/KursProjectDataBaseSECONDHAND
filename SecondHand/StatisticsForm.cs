using Npgsql;
using System.Data;
using System.Drawing.Printing;

namespace SecondHand
{
    // Вікно статистики: вибір одного з чотирьох запитів, результат у таблиці, друк з попереднім переглядом
    public partial class StatisticsForm : Form
    {
        // Назва в списку + SQL-запит (запити з лабораторної 3)
        private static readonly (string Title, string Sql)[] Stats =
        {
            ("Залишок товарів за категоріями", @"
                SELECT category.category_name AS ""категорія"",
                       COUNT(item.item_id) AS ""кількість нерозпроданих товарів"",
                       SUM(item.current_price) AS ""загальна поточна вартість залишку"",
                       ROUND(AVG(CURRENT_DATE - item.listing_date)) AS ""середній термін, днів""
                FROM item
                JOIN category ON item.category_id = category.category_id
                WHERE item.item_status = 'в продажу'
                GROUP BY category.category_name"),

            ("Ефективність правил знижок", @"
                SELECT discount_rule.rule_name AS ""правило"", discount_rule.discount_percent AS ""знижка, %"",
                       COUNT(DISTINCT repricing.item_id) AS ""кількість переоцінених товарів"",
                       COUNT(sale.item_id) AS ""продано після переоцінки"",
                       COALESCE(SUM(sale.sale_price), 0) AS ""сума виручки""
                FROM discount_rule
                JOIN repricing ON discount_rule.discount_rule_id = repricing.rule_id
                LEFT JOIN sale ON repricing.item_id = sale.item_id
                              AND sale.sale_date >= repricing.repricing_date
                WHERE discount_rule.end_date IS NULL OR discount_rule.end_date >= CURRENT_DATE
                GROUP BY discount_rule.rule_name, discount_rule.discount_percent"),

            ("Результативність партій", @"
                SELECT batch.invoice_number AS ""номер накладної"", supplier.supplier_name AS ""постачальник"",
                       batch.receipt_date AS ""дата надходження"", batch.purchase_cost AS ""вартість закупівлі"",
                       COALESCE(SUM(sale.sale_price), 0) AS ""виручка"",
                       ROUND(COUNT(sale.item_id) * 100.0 / COUNT(item.item_id), 1) AS ""відсоток проданих""
                FROM batch
                JOIN supplier ON batch.supplier_id = supplier.supplier_id
                JOIN item ON batch.batch_id = item.batch_id
                LEFT JOIN sale ON item.item_id = sale.item_id
                GROUP BY batch.invoice_number, supplier.supplier_name, batch.receipt_date, batch.purchase_cost"),

            ("Найдовше непродані товари в категорії", @"
                SELECT category.category_name AS ""категорія"", i1.item_name AS ""товар"",
                       CURRENT_DATE - i1.listing_date AS ""кількість днів"",
                       i1.initial_price AS ""початкова ціна"", i1.current_price AS ""поточна ціна""
                FROM item i1
                JOIN category ON i1.category_id = category.category_id
                WHERE i1.item_status = 'в продажу'
                  AND CURRENT_DATE - i1.listing_date = (
                      SELECT MAX(CURRENT_DATE - i2.listing_date)
                      FROM item i2
                      WHERE i2.item_status = 'в продажу' AND i2.category_id = i1.category_id)")
        };

        private string _shownTitle = "";   // назва статистики, яка зараз у таблиці (для друку)
        private int _printRow;             // з якого рядка продовжувати друк
        private float[] _colWidths = Array.Empty<float>();

        public StatisticsForm()
        {
            InitializeComponent();

            foreach (var stat in Stats) comboBoxStat.Items.Add(stat.Title);
            comboBoxStat.SelectedIndex = 0;
            ShowSelected();
        }

        private void buttonShow_Click(object sender, EventArgs e) => ShowSelected();

        private void comboBoxStat_SelectedIndexChanged(object sender, EventArgs e) => ShowSelected();

        private void ShowSelected()
        {
            int index = comboBoxStat.SelectedIndex;
            if (index < 0) return;

            try
            {
                var table = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(Stats[index].Sql, Db.ConnectionString))
                    adapter.Fill(table);

                dataGridView1.DataSource = table;
                _shownTitle = Stats[index].Title;
                labelCount.Text = "Рядків: " + table.Rows.Count;
                buttonPrint.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося отримати статистику:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Друк ----------

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Columns.Count == 0)
            {
                MessageBox.Show("Спочатку виберіть статистику.");
                return;
            }

            printDocument1.DocumentName = _shownTitle;
            printDocument1.DefaultPageSettings.Landscape = true;   // таблиця широка, тому альбомна орієнтація
            printPreviewDialog1.ShowDialog(this);
        }

        private void printDocument1_BeginPrint(object sender, PrintEventArgs e)
        {
            _printRow = 0;
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            Rectangle area = e.MarginBounds;

            using var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            using var headFont = new Font("Segoe UI", 9, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 9);
            using var linePen = new Pen(Color.Gray);
            var cellFormat = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            };

            float y = area.Top;
            g.DrawString(_shownTitle, titleFont, Brushes.Black, area.Left, y);
            y += titleFont.GetHeight(g) + 2;
            g.DrawString("Станом на " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), bodyFont, Brushes.Black, area.Left, y);
            y += bodyFont.GetHeight(g) + 10;

            // Ширини стовпців: пропорційно найдовшому тексту, разом рівно по ширині сторінки
            int cols = dataGridView1.Columns.Count;
            _colWidths = new float[cols];
            float total = 0;
            for (int c = 0; c < cols; c++)
            {
                float w = g.MeasureString(dataGridView1.Columns[c].HeaderText, headFont).Width / 2.2f;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                    w = Math.Max(w, g.MeasureString(row.Cells[c].FormattedValue?.ToString() ?? "", bodyFont).Width);
                _colWidths[c] = w + 8;
                total += _colWidths[c];
            }
            for (int c = 0; c < cols; c++) _colWidths[c] *= area.Width / total;

            float rowHeight = bodyFont.GetHeight(g) + 8;
            float headHeight = headFont.GetHeight(g) * 2 + 8;   // заголовок може займати два рядки

            // Шапка таблиці
            float x = area.Left;
            var headFormat = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, LineAlignment = StringAlignment.Center };
            for (int c = 0; c < cols; c++)
            {
                var rect = new RectangleF(x, y, _colWidths[c], headHeight);
                g.FillRectangle(Brushes.LightGray, rect);
                g.DrawRectangle(linePen, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(dataGridView1.Columns[c].HeaderText, headFont, Brushes.Black,
                    new RectangleF(rect.X + 3, rect.Y, rect.Width - 6, rect.Height), headFormat);
                x += _colWidths[c];
            }
            y += headHeight;

            // Рядки; якщо не вміщаються, продовжуємо на наступній сторінці
            while (_printRow < dataGridView1.Rows.Count)
            {
                if (y + rowHeight > area.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                x = area.Left;
                for (int c = 0; c < cols; c++)
                {
                    var rect = new RectangleF(x, y, _colWidths[c], rowHeight);
                    g.DrawRectangle(linePen, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString(dataGridView1.Rows[_printRow].Cells[c].FormattedValue?.ToString() ?? "",
                        bodyFont, Brushes.Black,
                        new RectangleF(rect.X + 3, rect.Y, rect.Width - 6, rect.Height), cellFormat);
                    x += _colWidths[c];
                }
                y += rowHeight;
                _printRow++;
            }

            e.HasMorePages = false;
        }
    }
}
