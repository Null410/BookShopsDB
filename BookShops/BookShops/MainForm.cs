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
    public partial class MainForm : Form
    {
        // NpgsqlConnection conn;
        UserControl user = null;
        string conn_param;
        NpgsqlConnection conn = null;
        string role;
        static public int shop_id;
        public MainForm(string conn_param, string role, int shop_id = 0)
        {
            InitializeComponent();
            //this.conn = conn;
            this.role = role;
            this.conn_param = conn_param;
            MainForm.shop_id = shop_id;
            conn = new NpgsqlConnection(conn_param);
            //conn.Open();
            setUserForm();
        }

        private void setUserForm()
        {
            switch (role)
            {
                case "admin":
                    user = new Admin(conn);
                    Text = "Администратор";
                    break;
                case "seller":
                    user = new Seller(conn);
                    Text = "Продавец";
                    break;
                case "librarian":
                    user = new Librarian(conn);
                    Text = "Библиотекарь";
                    break;
                default:
                    Close();
                    break;
            }
            user.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(user);
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            conn.Close();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void диаграммаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ChartForm(conn, role).ShowDialog();
        }

        private void экспортToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
    struct IndexItem
    {
        public int id;
        public string value;
        public IndexItem(int id, string value)
        {
            this.id = id;
            this.value = value;
        }
        public override string ToString()
        {
            if (id > 0) return id + ") " + value;
            return value;
        }
        public string getValue()
        {
            return value;
        }
    }
}
