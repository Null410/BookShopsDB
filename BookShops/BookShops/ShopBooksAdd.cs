using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using System.Windows.Forms;

namespace BookShops
{
    public partial class ShopBooksAdd : Form
    {
        NpgsqlConnection conn = null;
        int publish_book_id = 0;
        int book_id = 0;
        int shop_book_id = 0;
        ComeInfo comeInfo;
        
        //добавление поступления для конкретной книги издательства
        public ShopBooksAdd(NpgsqlConnection conn, int publish_book_id)
        {
            InitializeComponent();
            this.conn = conn;
            this.publish_book_id = publish_book_id;
            splitContainer1.Panel1Collapsed = true;
            this.Height = 200;
            this.button5.Click += 
                    new EventHandler(button5_Click_Add);
            //button5.Text = "Добавить";
            Text = "Добавить поступление книги";
        }

        //изменение конкретного поступления книги издательства
        public ShopBooksAdd(NpgsqlConnection conn, int publish_book_id, ComeInfo comeInfo)
        {
            InitializeComponent();
            this.conn = conn;
            this.publish_book_id = publish_book_id;
            splitContainer1.Panel1Collapsed = true;
            this.Height = 200;
            this.shop_book_id = comeInfo.shop_book_id;
            this.comeInfo = comeInfo;
            this.button5.Click +=
                    new EventHandler(button5_Click_Change);
                button5.Text = "Изменить";
            Text = "Изменить поступление книги";
            loadComeInfo();
        }

        //добавление новой книги издательства в магазин
        public ShopBooksAdd(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            //button5.Text = "Добавить";
            Text = "Добавить новую книгу в магазин";
            loadBooks();
        }
        private void loadBooks()
        {
            publish_book_cb.Items.Clear();
            publish_book_cb.Items.Add(new IndexItem(0, "не выбрана"));
            publish_book_cb.SelectedIndex = 0;
            try
            {
                conn.Open();
                //основная информация
                /*string sql = "SELECT pb.id, b.name " +
                    " FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id;";
                string sql = "SELECT DISTINCT(pb.id), b.name " +
                    " FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id " +
                    " WHERE pb.id NOT IN " +
                    " (SELECT DISTINCT(publish_book_id) FROM shop_books)" +
                    " ORDER BY 2; ";//изменить*/
                string sql = "SELECT DISTINCT(b.id), b.name" +
                    " FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id" +
                    " WHERE pb.id NOT IN (SELECT DISTINCT(publish_book_id) " +
                    " FROM shop_books); ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while(rdr.Read())
                    {
                        publish_book_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                            rdr.GetString(1)));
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

        private void loadPublishes()
        {
            if (book_id == 0) return;

            publish_cb.Items.Clear();
            try
            {
                conn.Open();
                //издательства книги
                string sql = "SELECT pb.id, p.name, pb.year_publish FROM publish_books pb" +
                    " JOIN publishes p ON p.id = pb.publish_id" +
                    " WHERE pb.id NOT IN(SELECT DISTINCT(publish_book_id)" +
                    " FROM shop_books) AND"+
                   $" pb.book_id = {book_id};";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        publish_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                           $" {rdr.GetString(1)} - {rdr.GetInt32(2)} г."));
                    }
                    publish_cb.SelectedIndex = 0;
                    publish_cb.Visible = true;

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

        private void clearBookInfo()
        {
            language_l.Text = "";
            authors_lb.Items.Clear();
            authors_lb.Enabled = false;
            clearPublishes();
        }

        private void clearPublishes()
        {
            publish_cb.Items.Clear();
            publish_cb.Visible = false;
            publish_book_id = 0;
        }

        private void loadComeInfo()
        {
            

        }

        private void button5_Click_Change(object sender, EventArgs e)
        {
            if (shop_book_id == 0) return;
            try
            {
                conn.Open();
                string price = price_nud.Value.ToString().Replace(',', '.');
                int count = (int)count_nud.Value;
                string date_come = date_come_dtp.Value.ToString("yyyy-MM-dd");
                string sql = $"UDPATE shop_books SET" +
                    $" price = {price}, count = {count}," +
                    $" date_come = '{date_come}'" +
                    $" WHERE id = {shop_book_id}";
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
            if (publish_book_id == 0)
            {
                //книга не выбрана
                MessageBox.Show("Книга издательства не выбрана!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            try
            {
                conn.Open();
                string price = price_nud.Value.ToString().Replace(',', '.');
                int count = (int)count_nud.Value;
                string date_come = date_come_dtp.Value.ToString("yyyy-MM-dd");
                string sql = $"INSERT INTO shop_books(shop_id, publish_book_id," +
                    $" price, count, date_come) " +
                    $"VALUES({MainForm.shop_id}, {publish_book_id}," +
                    $" {price}," +
                    $" {count}," +
                    $" '{date_come}')";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                DialogResult = DialogResult.OK;
            }
            catch(Exception ex)
            {
                MessageBox.Show(
                    ex.Message, "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
            }
        }

        private void publish_book_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            book_id = ((IndexItem)publish_book_cb.SelectedItem).id;
            if (book_id == 0)
            {
                clearBookInfo();
                return;
            }
            //загрузка издательств
            loadPublishes();
            //загрузка информации о книге
            try
            {
                conn.Open();
                //основная информация
                string sql = "SELECT l.language, b.authors FROM books b" +
                    " JOIN languages l ON l.id = b.language_id" +
                    $" WHERE b.id = {book_id}";
                /*string sql = "SELECT p.name, l.language, pb.year_publish," +
                    " b.authors FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id" +
                    " JOIN publishes p ON p.id = pb.publish_id" +
                    " JOIN languages l ON l.id = b.language_id" +
                   $" WHERE pb.id = {publish_book_id};";*/
                var cmd = new NpgsqlCommand(sql, conn);
                int[] authors;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //книга удалена
                        MessageBox.Show("Что-то пошло не так! Обновление данных...",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        conn.Close();
                        loadBooks();
                        return;
                    }
                    language_l.Text = rdr.GetString(0);
                    authors = (int[])rdr.GetValue(1);
                    rdr.Close();
                }
                //авторы
                if (authors.Length != 0)
                {
                    sql = "SELECT surname, name, patronymic, birthday FROM authors" +
                        $" WHERE id = any(ARRAY[{Seller.arrayToString(authors)}]);";
                    cmd = new NpgsqlCommand(sql, conn);
                    using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                    {
                        authors_lb.Items.Clear();
                        authors_lb.Enabled = true;
                        while (rdr.Read())
                        {
                            string birthday = rdr.GetDateTime(3).ToString("dd.MM.yyy");
                            authors_lb.Items.Add($"{rdr.GetString(0)} {rdr.GetString(1)}" +
                                $" {rdr.GetString(2)} ({birthday})");
                        }
                        rdr.Close();
                    }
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

        private void publish_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            publish_book_id = ((IndexItem)publish_cb.SelectedItem).id;
        }
    }
}
