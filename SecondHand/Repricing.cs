using Npgsql;

namespace SecondHand
{
    // Автоматична переоцінка: для кожного товару в продажу береться правило знижки
    // його категорії з найбільшим discount_duration, яке вже спрацювало і діє сьогодні.
    // Нова ціна = більше з (ціна зі знижкою від initial_price, мінімально допустима ціна).
    // Переоцінюються лише ті товари, у яких нова ціна нижча за поточну.
    public static class Repricing
    {
        // Підзапит t: по одному рядку на товар (DISTINCT ON + найбільший discount_duration)
        private const string NewPrices = @"
            SELECT DISTINCT ON (item.item_id)
                   item.item_id,
                   discount_rule.discount_rule_id AS rule_id,
                   item.current_price,
                   ROUND(GREATEST(
                       item.initial_price * (1 - discount_rule.discount_percent * 0.01),
                       item.initial_price * (discount_rule.min_price_percent * 0.01)
                   ), 2) AS new_price
            FROM item
            JOIN discount_rule ON item.category_id = discount_rule.category_id
            WHERE item.item_status = 'в продажу'
              AND CURRENT_DATE - item.listing_date >= discount_rule.discount_duration
              AND discount_rule.start_date <= CURRENT_DATE
              AND (discount_rule.end_date IS NULL OR discount_rule.end_date >= CURRENT_DATE)
            ORDER BY item.item_id, discount_rule.discount_duration DESC";

        // Спочатку INSERT у журнал (бере стару ціну з current_price), потім UPDATE цін.
        // Порядок важливий: після UPDATE стара ціна вже втрачена.
        private const string InsertSql = @"
            INSERT INTO repricing (repricing_date, old_price, new_price, repricing_type, item_id, rule_id)
            SELECT CURRENT_DATE, t.current_price, t.new_price, 'автоматична', t.item_id, t.rule_id
            FROM (" + NewPrices + @") AS t
            WHERE t.new_price < t.current_price";

        private const string UpdateSql = @"
            UPDATE item
            SET current_price = t.new_price
            FROM (" + NewPrices + @") AS t
            WHERE item.item_id = t.item_id
              AND t.new_price < item.current_price";

        // Виконує одну команду з підписом кроку, щоб у повідомленні про помилку було видно, де саме збій
        private static int Execute(NpgsqlConnection con, NpgsqlTransaction tx, string sql, string step)
        {
            try
            {
                using var cmd = new NpgsqlCommand(sql, con, tx);
                cmd.CommandTimeout = 10;
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Крок: " + step + "\n" + Snapshot(), ex);
            }
        }

        // Знімок стану бази на момент збою (окреме з'єднання): хто що виконує і хто кого блокує
        private static string Snapshot()
        {
            try
            {
                using var con = new NpgsqlConnection(Db.ConnectionString);
                con.Open();
                using var cmd = new NpgsqlCommand(@"
                    SELECT pid, state, wait_event_type, wait_event,
                           pg_blocking_pids(pid)::text, left(query, 60)
                    FROM pg_stat_activity
                    WHERE datname = current_database() AND pid <> pg_backend_pid()", con);
                cmd.CommandTimeout = 5;
                using var r = cmd.ExecuteReader();
                var sb = new System.Text.StringBuilder("Сесії бази:\n");
                while (r.Read())
                    sb.AppendLine($"pid {r[0]} | {r[1]} | {r[2]}/{r[3]} | блокує: {r[4]} | {r[5]}");
                return sb.ToString();
            }
            catch (Exception e)
            {
                return "Знімок недоступний: " + e.Message;
            }
        }

        // Повертає кількість переоцінених товарів. Усе або нічого: одна транзакція.
        public static int Run()
        {
            using var con = new NpgsqlConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                int logged = Execute(con, tx, InsertSql, "INSERT у журнал repricing");
                int updated = Execute(con, tx, UpdateSql, "UPDATE цін у item");

                if (logged != updated)
                    throw new InvalidOperationException(
                        $"Журнал ({logged}) і оновлення цін ({updated}) не збігаються.");

                tx.Commit();
                return updated;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
