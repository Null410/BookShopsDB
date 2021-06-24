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
    public partial class PublishesAdd : Form
    {
        NpgsqlConnection conn = null;
        int publish_id = 0;

        public PublishesAdd(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            button5.Text = "Добавить";
            Text = "Добавить издательство";
            //загрузить данные
            loadParams();
        }

        public PublishesAdd(NpgsqlConnection conn, int publish_id)
        {
            InitializeComponent();
            this.publish_id = publish_id;
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Change);
            button5.Text = "Изменить";
            Text = "Изменить издательство";
            loadParams();
            //загрузить данные издательства по id
            fillParams();
        }

        private void fillParams()
        {
            if (publish_id == 0) return;
            try
            {
                conn.Open();
                string sql = "SELECT name, city_id, year_open, phone FROM publishes" +
                    $" WHERE id = {publish_id} ";
                var cmd = new NpgsqlCommand(sql, conn);
                var city_id = 0;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //издательство удалено, вероятно
                        throw (new Exception("Издательство не найдено!"));
                    }
                    name_tb.Text = rdr.GetString(0);
                    city_id = rdr.GetInt32(1);
                    year_open_nud.Value = rdr.GetInt32(2);
                    phone_tb.Text = rdr.GetString(3);
                    rdr.Close();
                }
                foreach (var item in city_cb.Items)
                {
                    if (city_id != ((IndexItem)item).id) continue;
                    city_cb.SelectedItem = item;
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
                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private void loadParams()
        {
            city_cb.Items.Add(new IndexItem(0, "не выбран"));
            city_cb.SelectedIndex  = 0;
            try
            {
                conn.Open();
                //страны
                string sql = "SELECT ci.id, ci.city, c.country FROM cities ci" +
                    " JOIN countries c ON c.id = ci.country_id;";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new IndexItem(rdr.GetInt32(0), 
                            $"г.{rdr.GetString(1)} ({rdr.GetString(2)})");
                        city_cb.Items.Add(item);
                    }
                    rdr.Close();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
            }
        }
        private void button5_Click_Add(object sender, EventArgs e)
        {
            var name = getName();
            if (name == null) return;

            var city_id = getCityId();
            if (city_id == 0) return;
            try
            {
                conn.Open();
                string sql = "INSERT INTO publishes(name, city_id," +
                    " year_open, phone)" +
                    $" VALUES('{name}',{city_id}, {(int)year_open_nud.Value}," +
                    $" '{phone_tb.Text}');";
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
                MessageBox.Show("Введие название!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
            return name;
        }

        private int getCityId()
        {
            if (city_cb.SelectedIndex > 0)
                return ((IndexItem)city_cb.SelectedItem).id;
            MessageBox.Show("Город не выбран!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            return 0;
        }

        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (publish_id == 0) return;
            var name = getName();
            if (name == null) return;
            var city_id = getCityId();
            if (city_id == 0) return;
            try
            {
                conn.Open();
                string sql = $"UPDATE publishes SET" +
                    $" name = '{name}'," +
                    $" city_id = {city_id}," +
                    $" year_open = {(int)year_open_nud.Value}," +
                    $" phone= '{phone_tb.Text}'" + 
                    $" WHERE id = {publish_id};";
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
                DialogResult = DialogResult.Abort;
                Close();
            }

        }
    }
}
