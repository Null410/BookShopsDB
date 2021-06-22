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

        public Shops(NpgsqlConnection conn, bool isAdd)
        {
            InitializeComponent();
            this.conn = conn;
            if (isAdd)
            {
                //добавить
                Text = "Добавить магазин";
                button5.Text = "Добавить";
                --year_open_tlp.ColumnCount;
                year_open_tlp.Enabled = true;
                /*this.button5.Click += new
                EventHandler(this.button5_Click_Filter);*/
            }
            else
            {
                //изменить
                Text = "Изменить магазин";
                button5.Text = "Изменить";
                checkBox1.Checked = false;
                /*this.button5.Click += new
                EventHandler(this.button5_Click_Filter);*/
            }
            loadParams();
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
    }
}
