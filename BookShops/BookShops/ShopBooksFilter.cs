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
    public partial class ShopBooksFilter : Form
    {
        NpgsqlConnection conn = null;
        public SBFilterParams SBFilter {get; set; }
        
        public ShopBooksFilter(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            fillParams();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            date_come_dtp.Enabled = checkBox4.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            count_nud.Enabled = checkBox3.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            price_nud.Enabled = checkBox2.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            year_publish_nud.Enabled = checkBox1.Checked;
        }


        private void fillParams()
        {
            publish_cb.Items.Add(new IndexItem(-1, "не выбрано"));
            language_cb.Items.Add(new IndexItem(-1, "не выбран"));
            author_cb.Items.Add(new IndexItem(-1, "не выбран"));
            author_cb.Items.Add(new IndexItem(0, "отсутствует"));
            publish_cb.SelectedIndex = author_cb.SelectedIndex 
                = language_cb.SelectedIndex = 0;
            try
            {
                conn.Open();
                //авторы
                string sql = "SELECT DISTINCT(a.id), a.surname, a.name, a.patronymic," +
                    " a.birthday FROM authors a " +
                    " JOIN books b ON a.id = any(b.authors)" +
                    " JOIN publish_books pb ON pb.book_id = b.id" +
                    " JOIN shop_books sb ON sb.publish_book_id = pb.id" +
                    " ORDER BY 2,3,4; ";
                var cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var info = $"{rdr.GetString(1)} {rdr.GetString(2)} {rdr.GetString(3)}" +
                            $" ({rdr.GetDateTime(4):dd.MM.yyyy})";
                        IndexItem author = new IndexItem(rdr.GetInt32(0), info);
                        author_cb.Items.Add(author);
                    }
                    rdr.Close();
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
                //издательства
                sql = "SELECT DISTINCT(p.id), p.name, p.year_open FROM publishes p" +
                    " JOIN publish_books pb ON pb.publish_id = p.id" +
                    " JOIN shop_books sb ON sb.publish_book_id = pb.id" +
                    " ORDER BY p.name; ";
                cmd = new NpgsqlCommand(sql, conn);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem publish = new IndexItem(rdr.GetInt32(0), 
                           $"{rdr.GetString(1)},  {rdr.GetInt32(2)} г.о.");
                        publish_cb.Items.Add(publish);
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
            SBFilter = new SBFilterParams();
            string name = name_tb.Text.Trim();
            if (name.Length != 0)
            {
                SBFilter.Name = name;
            }
            //-1 любой
            //0 отсутсвует
            var p_id = ((IndexItem)publish_cb.SelectedItem).id;
            if (p_id != -1)
            {
                SBFilter.Publish_id = p_id;
            }
            var l_id = ((IndexItem)language_cb.SelectedItem).id;
            if (l_id != -1)
            {
                SBFilter.Language_id = l_id;
            }
            var a_id = ((IndexItem)author_cb.SelectedItem).id;
            if (a_id != -1)
            {
                SBFilter.Author_id = a_id;
            }
            if (checkBox1.Checked)
            {
                SBFilter.Year_publish = (int)year_publish_nud.Value;
            }
            if (checkBox2.Checked)
            {
                SBFilter.Price = price_nud.Value;
            }
            if (checkBox3.Checked)
            {
                SBFilter.Count = (int)count_nud.Value;
            }
            if (checkBox4.Checked)
            {
                SBFilter.Date_come = date_come_dtp.Value.
                    Date.ToString("yyyy-MM-dd");
            }
            if (SBFilter.isEqual(new SBFilterParams()))
            {
                SBFilter = null;
                DialogResult = DialogResult.Cancel;
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
