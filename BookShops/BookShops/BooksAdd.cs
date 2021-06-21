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
    public partial class BooksAdd : Form
    {
        NpgsqlConnection conn = null;
        int book_id = 0;
        List<int> authors;
        public BooksAdd(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            //button5.Text = "Добавить";
            Text = "Добавить новую книгу";
            //загрузить данные
            fillParams();
        }

        public BooksAdd(NpgsqlConnection conn, int book_id)
        {
            InitializeComponent();
            this.book_id = book_id;
            this.conn = conn;
            this.button5.Click +=
                    new EventHandler(button5_Click_Change);
            button5.Text = "Изменить";
            Text = "Изменить книгу";
            fillParams();
            //загрузить данные книги по id
            loadBooksInfo();
        }
        
        private void loadBooksInfo()
        {
            if (book_id == 0) return;
            try
            {
                conn.Open();
                string sql = "SELECT name, language_id, authors" +
                    $" FROM books WHERE id = {book_id} ";
                var cmd = new NpgsqlCommand(sql, conn);
                var language_id = 0;
                int[] authors_arr;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //удалена книга, вероятно
                        throw (new Exception("Книга не найдена!"));
                    }
                    var name = rdr.GetString(0);
                    language_id = rdr.GetInt32(1);
                    authors_arr = (int[])rdr.GetValue(2);
                    name_tb.Text = name;
                    rdr.Close();
                }
                foreach (var item in language_cb.Items)
                {
                    if (language_id != ((IndexItem)item).id) continue;
                    language_cb.SelectedItem = item;
                }
                if (authors_arr.Length == 0)
                {
                    conn.Close();
                    return;
                }
                sql = "SELECT a.id, a.surname, a.name, a.patronymic," +
                    " (SELECT country FROM countries WHERE id = a.country_id), " +
                    " a.birthday, a.death FROM authors a " +
                    $" WHERE a.id = any(ARRAY[{Seller.arrayToString(authors_arr)}]) ";
                cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var death = rdr.GetValue(6);
                        if (death != null)
                        {
                            death = rdr.GetDateTime(6);
                        }
                        authors_dgv.Rows.Add(rdr.GetInt32(0),
                            $"{rdr.GetString(1)} {rdr.GetString(2)} {rdr.GetString(3)}",
                            rdr.GetString(4), rdr.GetDateTime(5).ToString("dd.MM.yyyy"),
                            ((DateTime)death).ToString("dd.MM.yyyy"));
                        authors.Add(rdr.GetInt32(0));
                    }
                    rdr.Close();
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
                Close();
            }
        }
        private void fillParams()
        {
            authors = new List<int>();
            language_cb.Items.Add(new IndexItem(-1, "не выбран"));
            language_cb.SelectedIndex = 0;
            try
            {
                conn.Open();
                //авторы
                string sql = "SELECT a.id, a.surname, a.name, a.patronymic," +
                    " a.birthday FROM authors a " + 
                    " ORDER BY 2,3,4; ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var info = $"{rdr.GetString(1)} {rdr.GetString(2)} {rdr.GetString(3)}" +
                            $" ({rdr.GetDateTime(4):dd.MM.yyyy})";
                        IndexItem author = new IndexItem(rdr.GetInt32(0), info);
                        authors_cb.Items.Add(author);
                    }
                    rdr.Close();
                    if (authors_cb.Items.Count != 0) authors_cb.SelectedIndex = 0;
                }
                //языки
                sql = "SELECT id, language FROM languages; ";
                cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem author = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        language_cb.Items.Add(author);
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

        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (book_id == 0) return;
            var name = getName();
            if (name == null) return;
            var language_id = getLanguageId();
            if (language_id == 0) return;
            int[] authors_arr = authors.ToArray();
            try
            {
                conn.Open();
                string sql = $"UPDATE books SET" +
                    $" name= '{name}'," +
                    $" language_id = {language_id}," +
                    $" authors = ";
                if (authors_arr.Length == 0)
                {
                    sql += "null";
                }
                else
                {
                    sql += $"ARRAY[{Seller.arrayToString(authors_arr)}]";
                }

                    sql += $" WHERE id = {book_id}";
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
                Close();
            }

        }

        private void button5_Click_Add(object sender, EventArgs e)
        {
            var name = getName();
            if ( name == null) return;
            var language_id = getLanguageId();
            if (language_id == 0) return;
            int[] authors_arr = authors.ToArray();
            try
            {
                conn.Open();
                string sql = $"INSERT INTO books(name," +
                    $" language_id, authors) " +
                    $" VALUES('{name}', {language_id},";
                if (authors_arr.Length == 0)
                {
                    sql += "null)";
                }
                else
                {
                    sql +=$" ARRAY[{Seller.arrayToString(authors_arr)}])";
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
        private string getName()
        {
            string name = name_tb.Text.Trim();
            if (name.Length == 0)
            {
                //книга не выбрана
                MessageBox.Show("Введие название!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
            return name;
        }
        private int getLanguageId()
        {
            if (language_cb.SelectedIndex > 0)
                return ((IndexItem)language_cb.SelectedItem).id;
            MessageBox.Show("Язык не выбран!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            return 0;
        }
        private void authors_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            foreach (DataGridViewRow row in authors_dgv.SelectedRows)
            {
                authors_dgv.Rows.RemoveAt(row.Index);
                authors.Remove((int)row.Cells[0].Value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //добавить автора
            if (authors_cb.Items.Count == 0) return;
            var id = ((IndexItem)authors_cb.SelectedItem).id;
            if (authors.Contains(id)) return;
            try
            {
                conn.Open();
                //авторы
                string sql = "SELECT a.id, a.surname, a.name, a.patronymic," +
                    " (SELECT country FROM countries WHERE id = a.country_id), " +
                    " a.birthday, a.death FROM authors a " +
                    $" WHERE a.id = {id} ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var death = rdr.GetValue(6);
                        if (death != null)
                        {
                            death = rdr.GetDateTime(6);
                        }
                        authors_dgv.Rows.Add(rdr.GetInt32(0),
                            $"{rdr.GetString(1)} {rdr.GetString(2)} {rdr.GetString(3)}",
                            rdr.GetString(4), rdr.GetDateTime(5).ToString("dd.MM.yyyy"),
                            ((DateTime)death).ToString("dd.MM.yyyy"));
                        authors.Add(id);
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

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }


}
