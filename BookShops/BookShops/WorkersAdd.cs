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
    public partial class WorkersAdd : Form
    {
        NpgsqlConnection conn = null;
        int worker_id = 0;
        int shop_id = 0;
        int role_id = 0;
        
        public WorkersAdd(NpgsqlConnection conn, int shop_id)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            //button5.Text = "Добавить";
            this.shop_id = shop_id;
            Text = "Добавить работника";
            --password_tlp.ColumnCount;
            password_tb.Enabled = true;
            //загрузить данные
            loadRoles();
        }

        public WorkersAdd(NpgsqlConnection conn,int shop_id, int worker_id)
        {
            InitializeComponent();
            this.worker_id = worker_id;
            this.conn = conn;
            this.button5.Click +=
                    new EventHandler(button5_Click_Change);
            this.shop_id = shop_id;
            button5.Text = "Изменить";
            Text = "Изменить работника";
            checkBox1.Checked = false;
            password_tb.Enabled = false;
            loadRoles();
            //загрузить данные работника по worker_id
            fillParams();
        }



        private void fillParams()
        {
            if (worker_id == 0) return;
            try
            {
                conn.Open();
                
                string sql = "SELECT login, role_id FROM workers" +
                    $" WHERE id = {worker_id}";
                var cmd = new NpgsqlCommand(sql, conn);

                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //работник удален
                        throw (new Exception("Работник не найден!"));
                    }
                    login_tb.Text = rdr.GetString(0);
                    role_id = rdr.GetInt32(1);
                    rdr.Close();
                }
                conn.Close();
                //установить 
                foreach (var item in role_cb.Items)
                {
                    if (role_id != ((IndexItem)item).id) continue;
                    role_cb.SelectedItem = item;
                    break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
                DialogResult = DialogResult.Abort;
                Close();
            }
        }       
        private void loadRoles()
        {
            role_cb.Items.Clear();
            role_cb.Items.Add(new IndexItem(0, "не выбрана"));
            try
            {
                conn.Open();
                //издательства книги
                string sql = "SELECT id, role FROM roles WHERE role != 'admin'";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        role_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                            rdr.GetString(1)));
                    }
                    
                    rdr.Close();
                }
                conn.Close();
                if (worker_id == 0) role_cb.SelectedIndex = 0;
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
        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (worker_id == 0) return;
            var login = getLogin();
            if (login == null) return;
            string password = String.Empty;
            if (password_tb.Enabled)
            {
                password = getPassword();
                if (password == null) return;
            }
            
            try
            {
                conn.Open();

                string sql = $"UPDATE workers SET" +
                    $" role_id = {role_id}," +
                    $" login = '{login}'";
                if (password_tb.Enabled)
                {
                    sql += $", password = '{password}'";
                }
                //password
                sql += $" WHERE id = {worker_id}";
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
           /* DialogResult = DialogResult.Abort;
                Close();*/
            }

        }
        private void button5_Click_Add(object sender, EventArgs e)
        {
            if (!checkRole()) return;
            var login = getLogin(); 
            if (login == null) return;
            var password = getPassword();
            if (password == null) return;
            try
            {
                conn.Open();
                string sql = $"INSERT INTO workers(login, password," +
                    $" role_id, shop_id) " +
                    $"VALUES('{login}', '{password}'," +
                    $" {role_id}, {shop_id})";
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

        private string getLogin()
        {
            string name = login_tb.Text.Trim();
            if (name.Length == 0)
            {
                //книга не выбрана
                MessageBox.Show("Введите логин!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
            return name;
        }
        private string getPassword()
        {
            string name = password_tb.Text.Trim();
            if (name.Length == 0)
            {
                //книга не выбрана
                MessageBox.Show("Введите пароль!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
            return name;
        }
        private bool checkRole()
        {
            if (role_id == 0)
            {
                MessageBox.Show(
                    "Роль не выбрана", "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
            
        }
        private void publish_cb_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            role_id = ((IndexItem)role_cb.SelectedItem).id;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            password_tb.Enabled = checkBox1.Checked;
        }
    }
}

