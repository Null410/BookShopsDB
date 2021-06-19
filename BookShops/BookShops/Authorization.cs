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
    public partial class Authorization : Form
    {
        string conn_param;
        string role;
        string login;

        public Authorization()
        {
            InitializeComponent();
            progressBar.Hide();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            login = login_tb.Text.Trim();
            string password = password_tb.Text.Trim();
            if(login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            progressBar.Show();
            conn_param = $"Server=127.0.0.1;Port=5433;" +
                $"User Id={login};Password={password};Database=book_shops;Pooling=false;";
            //Pooling=false;
            bool isLogin = await Task.Run(() => tryLogin());

            progressBar.Hide();
            if (!isLogin) return;
            
            this.Hide();
            login_tb.Clear();
            password_tb.Clear();
            new MainForm(conn_param, role).ShowDialog();
            this.Show();
        }

        private bool tryLogin()
        {
            var conn = new NpgsqlConnection(conn_param);
            try
            {
                conn.Open();
                //роль пользователя
                var sql = "SELECT role FROM roles WHERE id = (SELECT role_id FROM workers" +
                    $" WHERE login = '{login}');";
                var cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader rdr = cmd.ExecuteReader();
                if (!rdr.Read())
                {
                    MessageBox.Show("Пользователь не найден!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    return false;
                }
                role = rdr.GetString(0);
                rdr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте данные и повторите попытку!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Authorization_Deactivate(object sender, EventArgs e)
        {
            /*try
            {
                if (conn is null) 
                    return;
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            catch (Exception ex)
            {
            }*/
        }
    }
}
