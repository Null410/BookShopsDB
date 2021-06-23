using Npgsql;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookShops
{
    public partial class Authorization : Form
    {
        string conn_param;
        string role;
        string login;
        int shop_id = 0;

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
            new MainForm(conn_param, role, shop_id).ShowDialog();
            shop_id = 0;
            this.Show();
        }

        private bool tryLogin()
        {
            var conn = new NpgsqlConnection(conn_param + "Pooling=false;");
            
            try
            {
                conn.Open();
                //роль пользователя и магазин
                var sql = "SELECT r.role, w.shop_id FROM workers w" +
                    " JOIN roles r ON r.id = w.role_id" +
                    $" WHERE w.login = '{login}';";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        MessageBox.Show("Пользователь не найден!",
                                "Ошибка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        return false;
                    }
                    role = rdr.GetString(0);
                    var s = rdr.GetValue(1);
                    
                    if (rdr.GetValue(1) != DBNull.Value)
                        shop_id = rdr.GetInt32(1);
                    rdr.Close();
                }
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
            finally
            {
                conn.Close();
            }
            return true;
        }
    }
}
