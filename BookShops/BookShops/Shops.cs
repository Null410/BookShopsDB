using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookShops
{
    public partial class Shops : Form
    {
        NpgsqlConnection conn = null;
        public SFilterParams SFilter {get; set;}
        int shop_id = 0;
        int district_id = 0;
        int type_id = 0;

        /// <summary>
        /// Фильтр для магазинов
        /// </summary>
        /// <param name="conn"></param>
        public Shops(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            Text = "Фильтр";
            button5.Text = "Задать";
            this.button5.Click += new 
                EventHandler(this.button5_Click_Filter);
            checkBox1.Checked = false;
            loadParams();
            
        }
        /// <summary>
        /// Изменение/добавление магазина
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="shop_id">При добавлении положить равным 0</param>
        public Shops(NpgsqlConnection conn, int shop_id)
        {
            InitializeComponent();
            this.conn = conn;
            loadParams();
            if (shop_id == 0)
            {
                //добавить
                Text = "Добавить магазин";
                button5.Text = "Добавить";
                --year_open_tlp.ColumnCount;
                year_open_nud.Enabled = true;
                this.button5.Click += new
                    EventHandler(this.button5_Click_Add);
            }
            else
            {
                //изменить
                Text = "Изменить магазин";
                button5.Text = "Изменить";
                checkBox1.Checked = false;
                this.shop_id = shop_id;
                this.button5.Click += new
                EventHandler(this.button5_Click_Change);
                fillParams();
            }
        }

        private void fillParams()
        {
            if (shop_id == 0) return;
            try
            {
                conn.Open();
                string sql = "SELECT shop_number, district_id," +
                    " type_id, year_open FROM shops" +
                   $" WHERE id = {shop_id} ";
                var cmd = new NpgsqlCommand(sql, conn);

                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //удален магазин, вероятно
                        throw (new Exception("магазин не найден!"));
                    }
                    var name = rdr.GetString(0);
                    district_id = rdr.GetInt32(1);
                    type_id = rdr.GetInt32(2);
                    year_open_nud.Value = rdr.GetInt32(3);
                    name_tb.Text = name;
                    rdr.Close();
                }
                foreach (var item in district_cb.Items)
                {
                    if (district_id != ((IndexItem)item).id) continue;
                    district_cb.SelectedItem = item;
                    break;
                }

                foreach (var item in type_cb.Items)
                {
                    if (type_id != ((IndexItem)item).id) continue;
                    type_cb.SelectedItem = item;
                    break;
                }
                
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                conn.Close();
                Close();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            year_open_nud.Enabled = checkBox1.Checked;
        }


        private void loadParams()
        {
            district_cb.Items.Add(new IndexItem(0, "не указано"));
            type_cb.Items.Add(new IndexItem(0, "не указан"));
            district_cb.SelectedIndex = type_cb.SelectedIndex = 0;
            try
            {
                conn.Open();
                //авторы
                string sql = "SELECT id, district FROM districts ORDER BY 2; ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        district_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                            rdr.GetString(1)));
                    }
                    rdr.Close();
                }
                //типы
                sql = "SELECT id, type FROM types ORDER BY 2; ";
                cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        type_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                            rdr.GetString(1)));
                    }
                    rdr.Close();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }
        private void button5_Click_Filter(object sender, EventArgs e)
        {
            SFilter = new SFilterParams();
            string name = name_tb.Text.Trim();
            if (name.Length != 0)
            {
                SFilter.Shop_number = name;
            }
            //0 любой
            var d_id = ((IndexItem)district_cb.SelectedItem).id;
            if (d_id != 0)
            {
                SFilter.District_id = d_id;
            }
            var t_id = ((IndexItem)type_cb.SelectedItem).id;
            if (t_id != 0)
            {
                SFilter.Type_id = t_id;
            }
            if (checkBox1.Checked)
            {
                SFilter.Year_open = (int)year_open_nud.Value;
            }
            
            if (SFilter.isEqual(new SFilterParams()))
            {
                SFilter = null;
                DialogResult = DialogResult.Cancel;
                return;
            }
            DialogResult = DialogResult.OK;
        }

        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (shop_id == 0) return;
            var name = getName();
            if (name == null) return;
            if (!checkParams()) return;

            try
            {
                conn.Open();
                string sql = $"UPDATE shops SET" +
                    $" shop_number = '{name}'," +
                    $" district_id = {district_id}," +
                    $" type_id = {type_id}," +
                    $" year_open = {(int)year_open_nud.Value}" +
                    $" WHERE id = {shop_id}";

                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message, "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                Close();
            }

        }
        private void button5_Click_Add(object sender, EventArgs e)
        {
            var name = getName();
            if (name == null) return;
            if (!checkParams()) return;

            try
            {
                conn.Open();
                string sql = $"INSERT INTO shops(shop_number," +
                    $" district_id, type_id, year_open) " +
                    $" VALUES('{name}', {district_id}," +
                    $" {type_id}, {(int)year_open_nud.Value})";
                
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message, "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
            }
        }
        private string getName()
        {
            string name = name_tb.Text.Trim();
            if (name.Length == 0)
            {
                //книга не выбрана
                MessageBox.Show("Введие номер магазина!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
            return name;
        }
        private bool checkParams()
        {
            if (district_id == 0)
            {
                MessageBox.Show("Район не выбран!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            if (type_id == 0)
            {
                MessageBox.Show("Тип собственности не выбран!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void type_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            type_id = ((IndexItem)type_cb.SelectedItem).id;
        }

        private void district_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            district_id = ((IndexItem)district_cb.SelectedItem).id;
        }
    }
}
