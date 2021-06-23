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
    public partial class Admin : UserControl
    {
        NpgsqlConnection conn = null;
        int selected_shop_id = 0;
        SFilterParams sFilter = null;
        public Admin(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            updateShops();
        }

        private void clearInfo()
        {
            selected_shop_id = 0;
            shop_number_tb.Clear();
            year_open_tb.Clear();
            district_tb.Text = type_tb.Text = "";
            workers_dgv.DataSource = null;
            workers_dgv.Rows.Clear();
            workers_dgv.Enabled = false;
            panel1.Enabled = false;
        }

        private void updateShops(bool isClearInto = true)
        {
            if (isClearInto) clearInfo();
            try
            {
                conn.Open();
                string sql = "SELECT id \"№\", shop_number \"Номер магазина\" FROM shops";
                if (sFilter != null)
                {
                    //добавить параметры фильтра
                        sql += " WHERE true";
                    if (sFilter.Shop_number != null)
                        sql += $" AND shop_number = '{sFilter.Shop_number}'";
                    if (sFilter.District_id != -1)
                        sql += $" AND district_id = {sFilter.District_id}";
                    if (sFilter.Type_id != -1)
                        sql += $" AND type_id = {sFilter.Type_id}";
                    if (sFilter.Year_open != -1)
                        sql += $" AND year_open = {sFilter.Year_open}";
                }
                var cmd = new NpgsqlCommand(sql, conn);
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    shops_dgv.Columns.Clear();
                    shops_dgv.DataSource = ds.Tables[0];
                    shops_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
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

        private void UpdateShopInfo()
        {
            try
            {
                conn.Open();
                //основная информация
                string sql = "SELECT s.shop_number, d.district, " +
                    " t.type, s.year_open FROM shops s" +
                    " JOIN districts d ON d.id = s.district_id" +
                    " JOIN types t ON t.id = s.type_id" +
                   $" WHERE s.id = {selected_shop_id};";
                var cmd = new NpgsqlCommand(sql, conn);
                int[] authors;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //магазин отсутствует
                        return;
                    }
                    shop_number_tb.Text = rdr.GetString(0);
                    district_tb.Text = rdr.GetString(1);
                    type_tb.Text = rdr.GetString(2);
                    year_open_tb.Text = rdr.GetInt32(3).ToString();
                    rdr.Close();
                }
                //работники
                sql = "SELECT w.id \"№\", w.login \"Логин\"," +
                    " w.password \"Пароль\", r.role \"Роль\"" +
                    " FROM workers w" +
                    " JOIN roles r ON r.id = w.role_id " +
                   $" WHERE shop_id = {selected_shop_id};";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    workers_dgv.Columns.Clear();

                    workers_dgv.DataSource = ds.Tables[0];
                    workers_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                panel1.Enabled = true;
                workers_dgv.Enabled = true;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                updateShops();
            }
        }

        private void books_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //информация
            if (e.RowIndex < 0) return;
            //string pb_id = shop_books_dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            selected_shop_id = (int)shops_dgv.Rows[e.RowIndex].Cells[0].Value;
            UpdateShopInfo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Удаление магазина
            int selectedCount = shops_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;

            var answer = MessageBox.Show("Продолжить удаление?",
                "Удаление магазинов", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                foreach (DataGridViewRow row in shops_dgv.SelectedRows)
                {
                    //удаляем
                    string s_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM shops WHERE id = {s_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                updateShops();
                MessageBox.Show("Выбранные магазины удалены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                updateShops();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //параметры фильтра
            if (sFilter != null)
            {
                button7.Text = "Фильтр";
                sFilter = null;
                updateShops();
                return;
            }
            //выбор параметров
            using (var Filter = new Shops(conn))
            {
                if (Filter.ShowDialog() != DialogResult.OK)
                    return;
                sFilter = Filter.SFilter;
            }
            button7.Text = "Сбросить";
            updateShops();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int selectedCount = workers_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                foreach (DataGridViewRow row in workers_dgv.SelectedRows)
                {

                    //удаляем
                    string w_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM workers WHERE id = {w_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                UpdateShopInfo();
                MessageBox.Show("Выбранные работники удалены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Добавление магазина
            using (var ShopAdd = new Shops(conn, 0))
            {
                if (ShopAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            updateShops();
            MessageBox.Show("Магазин добавлен!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (selected_shop_id == 0) return;

            using (var ShopChange = new Shops(conn, selected_shop_id))
            {
                if (ShopChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            if (sFilter != null)
                {
                    updateShops(false);
                }
            UpdateShopInfo();
            MessageBox.Show("Данные магазина изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //добавление работника
            using (var WorkerAdd = new WorkersAdd(conn, selected_shop_id))
            {
                if (WorkerAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            UpdateShopInfo();
            MessageBox.Show("Работник добавлен!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int selectedCount = workers_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            int worker_id = (int)workers_dgv.SelectedRows[0].Cells[0].Value;
            
            using (var WorkerChange = new WorkersAdd(conn,
                selected_shop_id, worker_id))
            {
                if (WorkerChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            UpdateShopInfo();
            MessageBox.Show("Данные работника изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
    }
}
