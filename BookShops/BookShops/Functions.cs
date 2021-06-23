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
        static NpgsqlConnection conn = null;
        int functionsCount = 10;
        public static FunctionSelectItem selectedFunction;
        static DataGridView table_dgv;
        public Functions(NpgsqlConnection conn, string fileName)
        {
            InitializeComponent();
            Functions.conn = conn;
            Functions.table_dgv = view_dgv;
            if (MainForm.shop_id != 0)
            {
                functionsCount = 5;
            }
            loadViews(fileName);

        }

        private void loadViews(string fileName)
        {
            try
            {
                string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);
                for (int i = 0; i < Math.Min(lines.Length, functionsCount * 3); i += 3)
                {
                    var item = new FunctionSelectItem(lines[i + 1],
                        lines[i], lines[i + 2]);
                    if (lines[i + 2].StartsWith("combobox"))
                    {
                        var table = lines[i + 2].Split(' ');
                        item.items_table = table[1];
                        item.type = table[0];
                    }
                    views_cb.Items.Add(item);
                }
                views_cb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                DialogResult = DialogResult.Abort;
                Close();
            }

        }

        private void views_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.FunctionPanel.Controls.Clear();
            selectedFunction = (FunctionSelectItem)views_cb.SelectedItem;
            UserControl control = new UserControl();
            view_dgv.Columns.Clear();
            switch (selectedFunction.type)
            {
                case "combobox":
                    control = new FunctionComboBox(conn);
                    break;
                case "interval":
                    control = new FunctionInterval();
                    break;
                case "numeric":
                    control = new FunctionNumeric();
                    break;
                case "text":
                    control = new FunctionText();
                    break;
                case "combobox_numeric":
                    control = new FunctionComboNumeric(conn);
                    break;
            }
            control.Dock = DockStyle.Fill;
            this.FunctionPanel.Controls.Add(control);
        }
        public static void setTable(string parameters)
        {
            try
            {
                conn.Open();
                var sql = $"SELECT * FROM {selectedFunction.objName}" +
                    $"({parameters}); ";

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
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
            }
        }
    }
    public class FunctionSelectItem : SelectItem
    {
        public string type;
        public string items_table;
        public FunctionSelectItem(string objName, string title, string type) :
            base(objName, title)
        {
            this.type = type;
            items_table = String.Empty;
        }
    }
}
