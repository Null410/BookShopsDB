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
    public partial class PublishBooksAdd : Form
    {
        NpgsqlConnection conn = null;
        int publish_book_id = 0;
        int publish_id = 0;
        int book_id = 0;
        public SBFilterParams SBFilter {get; set; }
        
        public PublishBooksAdd(NpgsqlConnection conn, int book_id)
        {
            InitializeComponent();
            this.conn = conn;
            this.button5.Click += new EventHandler(button5_Click_Add);
            //button5.Text = "Добавить";
            this.book_id = book_id;
            Text = "Добавить издательство книги";
            //загрузить данные
            loadPublishes();
        }

        public PublishBooksAdd(NpgsqlConnection conn,int book_id, int publish_book_id)
        {
            InitializeComponent();
            this.publish_book_id = publish_book_id;
            this.conn = conn;
            this.button5.Click +=
                    new EventHandler(button5_Click_Change);
            this.book_id = book_id;
            button5.Text = "Изменить";
            Text = "Изменить издательство книги";
            loadPublishes();
            //загрузить данные книги по publish_book_id
            fillParams();
        }



        private void fillParams()
        {
            if (publish_book_id == 0) return;
            try
            {
                conn.Open();
                //авторы
                string sql = "SELECT publish_id, year_publish FROM publish_books" +
                    $" WHERE id = {publish_book_id}";
                var cmd = new NpgsqlCommand(sql, conn);

                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //издательство книги удалено
                        throw (new Exception("Издательство книги не найдено!"));
                    }
                    publish_id = rdr.GetInt32(0);
                    year_publish_nud.Value = rdr.GetInt32(1);
                    rdr.Close();
                }
                conn.Close();
                //установить 
                foreach (var item in publish_cb.Items)
                {
                    if (publish_id != ((IndexItem)item).id) continue;
                    publish_cb.SelectedItem = item;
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
        private void loadPublishes()
        {
            publish_cb.Items.Clear();
            publish_cb.Items.Add(new IndexItem(0, "не выбрано"));
            try
            {
                conn.Open();
                //издательства книги
                string sql = "SELECT p.id, p.name, p.year_open FROM publishes p";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        publish_cb.Items.Add(new IndexItem(rdr.GetInt32(0),
                           $" {rdr.GetString(1)} - {rdr.GetInt32(2)} г."));
                    }
                    
                    rdr.Close();
                }
                conn.Close();
                if (publish_book_id == 0) publish_cb.SelectedIndex = 0;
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


        private void clearPublishInfo()
        {
            year_open_l.Text = city_l.Text = phone_l.Text = "";
        }
        private void loadPublishInfo()
        {
            if (publish_id == 0)
            {
                clearPublishInfo();
                return;
            }
            
            try
            {
                conn.Open();
                //издательства книги
                string sql = "SELECT ci.city, c.country, p.year_open, p.phone, p.id FROM publishes p" +
                    " JOIN cities ci ON ci.id = p.city_id" +
                    " JOIN countries c ON c.id = ci.country_id" +
                    $" WHERE p.id = {publish_id};";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        publish_cb.Items.Add(new IndexItem(rdr.GetInt32(4),
                           $" {rdr.GetString(1)} - {rdr.GetInt32(2)} г."));

                        city_l.Text = $"г. {rdr.GetString(0)} ({rdr.GetString(1)})";
                        year_open_l.Text = rdr.GetInt32(2).ToString();
                        phone_l.Text = rdr.GetString(3);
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
                DialogResult = DialogResult.Abort;
                Close();
            }

        }

        private void button5_Click_Change(object sender, EventArgs e)
        {
            /*if (shop_book_id == 0) return;
            try
            {
                conn.Open();
                string price = price_nud.Value.ToString().Replace(',', '.');
                int count = (int)count_nud.Value;
                string date_come = date_come_dtp.Value.ToString("yyyy-MM-dd");
                string sql = $"UPDATE shop_books SET" +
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
            DialogResult = DialogResult.Abort;
                Close();
            }*/

        }
        private void button5_Click_Add(object sender, EventArgs e)
        {
            /*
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message, "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                conn.Close();
            }*/
        }
        private void publish_cb_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            publish_id = ((IndexItem)publish_cb.SelectedItem).id;
            
            loadPublishInfo();
        }
    }
}

