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
    public partial class AuthorsAdd : Form
    {
        NpgsqlConnection conn = null;
        int author_id = 0;
        string name, surname, patronymic;

        public AuthorsAdd(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            button5.Text = "Добавить";
            Text = "Добавить автора";
            //загрузить данные
            loadParams();
        }

        public AuthorsAdd(NpgsqlConnection conn, int author_id)
        {
            InitializeComponent();
            this.author_id = author_id;
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Change);
            button5.Text = "Изменить";
            Text = "Изменить автора";
            loadParams();
            //загрузить данные автора по id
            fillParams();
        }

        private void fillParams()
        {
            if (author_id == 0) return;
            try
            {
                conn.Open();
                string sql = "SELECT surname, name, patronymic, country_id," +
                    " birthday, death FROM authors " +
                    $" WHERE id = {author_id} ";
                var cmd = new NpgsqlCommand(sql, conn);
                var country_id = 0;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //автор удален, вероятно
                        throw (new Exception("Автор не найден!"));
                    }
                    surname_tb.Text = rdr.GetString(0);
                    name_tb.Text = rdr.GetString(1);
                    patronymic_tb.Text = rdr.GetString(2);
                    country_id = rdr.GetInt32(3);
                    birthday_dtp.Value = rdr.GetDateTime(4);
                    var death = rdr.GetValue(5);
                    if (death == DBNull.Value)
                    {
                        checkBox4.Checked = false;
                    }
                    else
                    {
                        checkBox4.Checked = true;
                        death_dtp.Value = rdr.GetDateTime(5);
                    }
                    rdr.Close();
                }
                foreach (var item in country_cb.Items)
                {
                    if (country_id != ((IndexItem)item).id) continue;
                    country_cb.SelectedItem = item;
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


        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            death_dtp.Enabled = checkBox4.Checked;
        }

        private void loadParams()
        {
            
            country_cb.Items.Add(new IndexItem(0, "не выбрана"));
            country_cb.SelectedIndex  = 0;
            try
            {
                conn.Open();
                //страны
                string sql = "SELECT id, country FROM countries;";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        country_cb.Items.Add(item);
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
        private void button5_Click_Add(object sender, EventArgs e)
        {
            if (!checkFIO()) return;
            var country_id = getCountryId();
            if (country_id == 0) return;
            try
            {
                conn.Open();
                string birthday = birthday_dtp.Value.ToString("yyyy-MM-dd");
                string sql = "INSERT INTO authors(name, surname, patronymic," +
                    " country_id, birthday, death)" +
                    $" VALUES('{name}','{surname}','{patronymic}'," +
                    $" {country_id}, '{birthday}'";
                if (checkBox4.Checked)
                {
                    string death = death_dtp.Value.ToString("yyyy-MM-dd"); ;
                    sql += $", '{death}')";
                }
                else
                {
                    sql += ", null)";
                }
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
        private bool checkFIO()
        {
            name = name_tb.Text.Trim();
            surname = surname_tb.Text.Trim();
            patronymic = patronymic_tb.Text.Trim();
            if (String.IsNullOrEmpty(name)||
                String.IsNullOrEmpty(surname) ||
                String.IsNullOrEmpty(patronymic))
            {
                MessageBox.Show("Не все поля заполнены!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private int getCountryId()
        {
            if (country_cb.SelectedIndex > 0)
                return ((IndexItem)country_cb.SelectedItem).id;
            MessageBox.Show("Страна не выбрана!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            return 0;
        }

        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (author_id == 0) return;
            if (!checkFIO()) return;
            var country_id = getCountryId();
            if (country_id == 0) return;
            var country = ((IndexItem)country_cb.SelectedItem).value;
            try
            {
                conn.Open();
                string birthday = birthday_dtp.Value.ToString("yyyy-MM-dd");
                string sql = $"UPDATE authors_view SET" +
                    $" \"Имя\"= '{name}'," +
                    $" \"Фамилия\"= '{surname}'," +
                    $" \"Отчество\"= '{patronymic}'," +
                    $" \"Страна\"= '{country}'," +

                    $" \"Дата рождения\" = '{birthday}'," +
                    $" \"Дата смерти\" = ";

                if (checkBox4.Checked)
                {
                    string death = death_dtp.Value.ToString("yyyy-MM-dd"); ;
                    sql += $"'{death}'";
                }
                else
                {
                    sql += "null";
                }

                sql += $" WHERE \"Идентификатор\" = {author_id}";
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
