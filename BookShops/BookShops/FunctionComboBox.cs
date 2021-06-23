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
    public partial class FunctionComboBox : UserControl
    {
        DataGridView table_dgv = null;
        NpgsqlConnection conn = null;
        public FunctionComboBox(DataGridView table, NpgsqlConnection conn)
        {
            InitializeComponent();
            this.table_dgv = table;
            this.conn = conn;
            loadItems();
        }
        private void loadItems()
        {
            var table = Functions.selectedFunction.items_table;
            try
            {
                conn.Open();
                var sql = $"SELECT * FROM {table}; ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        item_cb.Items.Add(item);
                    }
                    rdr.Close();
                }
                conn.Close();
                item_cb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //задать параметры
            if (item_cb.SelectedIndex < 0) return;
            try
            {
                conn.Open();
                var sql = $"SELECT * FROM {Functions.selectedFunction.objName}" +
                    $"({((IndexItem)item_cb.SelectedItem).id}); ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    table_dgv.Columns.Clear();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    table_dgv.DataSource = dt;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }
    }
}
