using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace BookShops
{
    public partial class Seller : UserControl
    {
        NpgsqlConnection conn = null;        
        public Seller(string conn_param)
        {
            InitializeComponent();
            conn = new NpgsqlConnection(conn_param);
            updateBooks();
            panel1.Enabled = false;
            come_info_dgv.Enabled = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            /*try
            {
                var sql = "DELETE FROM books;";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                return;
            }*/
        }

        private void clearInfo()
        {
            name_tb.Clear();
            publish_tb.Clear();
            year_publish_tb.Clear();
            language_tb.Clear();
            authors_lb.Items.Clear();
            come_info_dgv.DataSource = null;
            come_info_dgv.Rows.Clear();
            panel1.Enabled = false;
;       }

        private void updateBooks()
        {
           try
           {
                conn.Open();
                string sql = "SELECT DISTINCT(pb.id) \"№\", b.name \"Книга\" FROM shop_books sb" +
                    " JOIN publish_books pb ON pb.id = publish_book_id" +
                    " JOIN books b ON b.id = pb.book_id;";
                var cmd = new NpgsqlCommand(sql, conn);
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    shop_books_dgv.Columns.Clear();
                
                    shop_books_dgv.DataSource = ds.Tables[0];
                    shop_books_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                conn.Close();
           }
           catch(Exception ex)
           {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                this.ParentForm.Close();
            }
            
        }

        private void shop_books_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //MessageBox.Show("Строка: "+e.RowIndex);
            //информация
            if (e.RowIndex < 0) return;
            string pb_id = shop_books_dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            try
            {
                conn.Open();
                //основная информация
                string sql = "SELECT b.name, p.name, l.language, pb.year_publish," +
                    " b.authors FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id" +
                    " JOIN publishes p ON p.id = pb.publish_id" +
                    " JOIN languages l ON l.id = b.language_id" +
                   $" WHERE pb.id = {pb_id};";
                var cmd = new NpgsqlCommand(sql, conn);
                int[] authors;
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        //книга удалена
                        return;
                    }
                    name_tb.Text = rdr.GetString(0);
                    publish_tb.Text = rdr.GetString(1);
                    language_tb.Text = rdr.GetString(2);
                    year_publish_tb.Text = rdr.GetInt32(3).ToString();
                    authors = (int[])rdr.GetValue(4);
                    rdr.Close();
                }
                //авторы
                if (authors.Length != 0)
                {
                    /*sql = "SELECT a.surname, a.name, a.patronymic" +
                        " FROM publish_books pb" +
                        " JOIN books b ON b.id = pb.book_id" +
                        " JOIN authors a ON a.id = any(b.authors)" +
                       $" WHERE pb.id = {pb_id};";*/
                    sql = "SELECT surname, name, patronymic FROM authors" +
                        $" WHERE id = any(ARRAY[{arrayToString(authors)}]);";
                    cmd = new NpgsqlCommand(sql, conn);
                    using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                    {
                        authors_lb.Items.Clear();
                        while (rdr.Read())
                        {
                            authors_lb.Items.Add( $"{rdr.GetString(0)} {rdr.GetString(1)}" +
                                $" {rdr.GetString(2)}");
                        }

                        rdr.Close();
                    }
                }
                //поступление
                sql = "SELECT id \"№\", date_come \"Дата поступления\"," +
                    " count \"Количество\", price \"Цена\" FROM shop_books" +
                        $" WHERE publish_book_id = {pb_id};";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    come_info_dgv.Columns.Clear();

                    come_info_dgv.DataSource = ds.Tables[0];
                    come_info_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                conn.Close();
                panel1.Enabled = true;
                come_info_dgv.Enabled = true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }
       
        private string arrayToString(int[] array)
        {
            string arr = string.Empty;
            int arrayLength = array.Length;
            if (arrayLength == 0) 
                return arr;
            for (int i = 0; i < arrayLength - 1; i++)
            {
                arr += array[i] + ",";
            }
            arr += array[arrayLength - 1];
            return arr;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Добавление книги в магазин
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Удаление книги из магазина
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();
                int selectedCount = shop_books_dgv.SelectedRows.Count;
                if (selectedCount == 0) return;

                foreach (DataGridViewRow row in shop_books_dgv.SelectedRows)
                {
                    
                    //удаляем
                    string pb_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM shop_books WHERE publish_book_id = {pb_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                updateBooks();
                panel1.Enabled = false;
                come_info_dgv.Enabled = false;
                clearInfo();
                MessageBox.Show("Выбранные книги удалены из магазина!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show("Что-то пошло не так! Обновление данных...",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                updateBooks();
                panel1.Enabled = false;
                clearInfo();
            }

        }
    }
}
