using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace BookShops
{
    public partial class Functions : Form
    {
        NpgsqlConnection conn = null;
        int functionsCount = 10;
        public Functions(NpgsqlConnection conn, string fileName)
        {
            InitializeComponent();
            this.conn = conn;
            if (MainForm.shop_id != 0)
            {
                functionsCount = 6;
            }
            loadViews(fileName);
        }

        private void loadViews(string fileName)
        {
            try
            {
                string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);
                for (int i = 0; i < Math.Min(lines.Length, functionsCount * 2); i += 2)
                {
                    views_cb.Items.Add(new SelectItem(lines[i + 1],
                        lines[i]));
                }
                views_cb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Close();
            }

        }

        private void views_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            string objName = ((SelectItem)views_cb.SelectedItem).objName;
            try
            {
                var sql = $"SELECT * FROM {objName}";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    view_dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                        "Ошибка",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
        }
    }
}
