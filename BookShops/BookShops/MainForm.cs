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
        string conn_param;
        string role;
        public MainForm(string conn_param, string role)
        {
            InitializeComponent();
            //this.conn = conn;
            this.role = role;
            this.conn_param = conn_param;
            setUserForm();
        }

        private void setUserForm()
        {
            UserControl user = null;
            
            switch (role)
            {
                case "admin":
                    //user = new Admin();
                    break;
                case "seller":
                    user = new Seller(conn_param);
                    break;
                case "librarian":
                    user = new Librarian();
                    break;
                default:
                    Close();
                    break;
            }
            user.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(user);
        }
    }
}
