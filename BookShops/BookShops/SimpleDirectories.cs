using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace BookShops
{
    public partial class SimpleDirectories : UserControl
    {
        NpgsqlConnection conn = null;
        public SimpleDirectories(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            loadDirectories();
        }

        private void tabControl1_TabIndexChanged(object sender, EventArgs e)
        {
           // MessageBox.Show(tabControl1.TabIndex.ToString());
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDirectories();
        }
        private void loadDirectories()
        {
            int idx = tabControl1.SelectedIndex;
            //0 - страны
            //1 - города
            //2 - районы
            //3 - типы собственности
            //4 - языки
            string sql1 = String.Empty;
            string sql2 = null;
            switch (idx)
            {
                case 0:
                    sql1 = $"SELECT id \"Идентификатор\", country \"Страна\" FROM countries;";
                    break;
                case 1:
                    sql1 = $"SELECT ci.id \"Идентификатор\", ci.city \"Город\"," +
                        $" c.country \"Страна\" FROM cities ci" +
                        $" JOIN countries c ON c.id = ci.country_id;";
                    sql2 = $"SELECT id, country FROM countries;";
                    break;
                case 2:
                    sql1 = $"SELECT d.id \"Идентификатор\", d.district \"Район\"," +
                        $" ci.city \"Город\", c.country \"Страна\" FROM districts d " +
                        $" JOIN cities ci ON ci.id = d.city_id" +
                        $" JOIN countries c ON c.id = ci.country_id;";
                    sql2 = $"SELECT ci.id, ci.city, c.country FROM cities ci" +
                        $" JOIN countries c ON c.id = ci.country_id;";
                    break;
                case 3:
                    sql1 = $"SELECT id \"Идентификатор\", type \"Тип собственности\"" +
                        $" FROM types;";
                    break;
                case 4:
                    sql1 = $"SELECT id \"Идентификатор\", language \"Язык\" FROM languages;";
                    break;
                case 5:
                    sql1 = $"SELECT * FROM authors_view;";
                    break;
                case 6:
                    sql1 = $"SELECT * FROM publishes_view;";
                    break;
            }

            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand(sql1, conn);
                using (var da = new NpgsqlDataAdapter(sql1, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    directory_dgv.Columns.Clear();
                    directory_dgv.DataSource = ds.Tables[0];
                    directory_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (sql2 == null)
                {
                    conn.Close();
                    return;
                }
                cmd = new NpgsqlCommand(sql2, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    switch (idx)
                    {
                        case 1:
                            while (rdr.Read())
                            {
                                country_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                                    rdr.GetString(1)));
                            }
                            if (country_cb.Items.Count > 0)
                            {
                                country_cb.SelectedIndex = 0;
                            }
                            break;
                        case 2:
                            while (rdr.Read())
                            {
                                city_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                                    $"г.{rdr.GetString(1)} ({rdr.GetString(2)})"));
                            }
                            if (city_cb.Items.Count > 0)
                            {
                                city_cb.SelectedIndex = 0;
                            }
                            break;
                    }
                    rdr.Close();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
            }
        }

        private void deleteRecord(string table, int id)
        {
            try
            {
                conn.Open();
                var sql = $"DELETE FROM {table} WHERE id = {id}";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                return;
            }
            loadDirectories();
            MessageBox.Show("Выбранная запись удалена!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void insertRecord(string table, string colums, string values)
        {
            try
            {
                conn.Open();
                var sql = $"INSERT INTO {table} ({colums}) VALUES ({values});";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                return;
            }
            loadDirectories();
            MessageBox.Show("Запись добавлена!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var val = country_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("countries", "country", $"'{val}'");
            country_tb.Text = String.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("countries",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("cities",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("districts",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("types",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("languages",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var val = type_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("types", "type", $"'{val}'");
            type_tb.Text = String.Empty;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            var val = language_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("languages", "language", $"'{val}'");
            language_tb.Text = String.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var val = city_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            if (country_cb.SelectedIndex < 0) return;
            int id = ((IndexItem)country_cb.SelectedItem).id;
            insertRecord("cities", "city, country_id", $"'{val}', {id}");
            city_tb.Text = String.Empty;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var val = district_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            if (city_cb.SelectedIndex < 0) return;
            int id = ((IndexItem)city_cb.SelectedItem).id;
            insertRecord("districts", "district, city_id", $"'{val}', {id}");
            district_tb.Text = String.Empty;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            var answer = MessageBox.Show("Продолжить удаление?",
                "Удаление автора", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            deleteRecord("authors",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            var answer = MessageBox.Show("Продолжить удаление?",
                "Удаление издательства",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            deleteRecord("publishes",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            using (var AuthorAdd = new AuthorsAdd(conn))
            {
                if (AuthorAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            loadDirectories();
            MessageBox.Show("Автор добавлен!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            int selected_author_id = (int)directory_dgv.SelectedRows[0].Cells[0].Value;

            using (var AuthorChange = new AuthorsAdd(conn, selected_author_id))
            {
                if (AuthorChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            loadDirectories();
            MessageBox.Show("Данные автора изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            using (var PublishAdd = new PublishesAdd(conn))
            {
                if (PublishAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            loadDirectories();
            MessageBox.Show("Издательство добавлено!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            int selected_publish_id = (int)directory_dgv.SelectedRows[0].Cells[0].Value;

            using (var PublishChange = new PublishesAdd(conn, selected_publish_id))
            {
                if (PublishChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            loadDirectories();
            MessageBox.Show("Данные издательства изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
    }
}
