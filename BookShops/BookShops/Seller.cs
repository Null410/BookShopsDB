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
        SBFilterParams sbFilter = null;
        int selected_publish_book_id;
        public Seller(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            updateBooks();            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //параметры фильтра
            if (sbFilter != null)
            {
                button7.Text = "Фильтр";
                sbFilter = null;
                updateBooks();
                return;
            }
            //выбор параметров
            using (var Filter = new ShopBooksFilter(conn))
            {
                if (Filter.ShowDialog() != DialogResult.OK)
                    return;
                sbFilter = Filter.SBFilter;
            }
            button7.Text = "Сбросить";
            updateBooks();
        }

        private void clearInfo()
        {
            selected_publish_book_id = 0;
            name_tb.Clear();
            publish_tb.Clear();
            year_publish_tb.Clear();
            language_tb.Clear();
            authors_lb.Items.Clear();
            come_info_dgv.DataSource = null;
            panel1.Enabled = false;
        }

        private void updateBooks(bool isClearInfo = true)
        {
            if (isClearInfo) clearInfo();
            try
            {
                conn.Open();
                string sql = "SELECT DISTINCT(pb.id) \"№\", b.name \"Книга\" FROM shop_books sb" +
                    " JOIN publish_books pb ON pb.id = publish_book_id" +
                    " JOIN books b ON b.id = pb.book_id ";
                if (sbFilter != null)
                {
                    //добавить параметры фильтра
                    sql += " WHERE true";
                    if (sbFilter.Name != null)
                        sql += $" AND b.name = '{sbFilter.Name}'";
                    if (sbFilter.Language_id != -1)
                        sql += $" AND b.language_id = {sbFilter.Language_id}";
                    if (sbFilter.Author_id != -1)
                    {
                        if (sbFilter.Author_id == 0)
                        {
                            sql += $" AND array_length(b.authors, 1) = 0";
                        }
                        else
                        {
                            sql += $" AND {sbFilter.Author_id} = any(b.authors)";
                        }
                    }
                    if (sbFilter.Publish_id != -1)
                        sql += $" AND pb.publish_id = {sbFilter.Publish_id}";
                    if (sbFilter.Year_publish != -1)
                        sql += $" AND pb.year_publish = {sbFilter.Year_publish}";
                    if (sbFilter.Price != -1)
                        sql += $" AND sb.price = {sbFilter.Price.ToString().Replace(',', '.')}";
                    if (sbFilter.Count != -1)
                        sql += $" AND sb.count = {sbFilter.Count}";
                    if (sbFilter.Date_come != null)
                        sql += $" AND date_come = '{sbFilter.Date_come}'";
                }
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
            }
            
        }

        private void shop_books_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //информация
            if (e.RowIndex < 0) return;
            //string pb_id = shop_books_dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            selected_publish_book_id = (int)shop_books_dgv.Rows[e.RowIndex].Cells[0].Value;
            UpdateBookInfo();
        }

        private void UpdateBookInfo()
        {
            try
            {
                conn.Open();
                //основная информация
                string sql = "SELECT b.name, p.name, l.language, pb.year_publish," +
                    " b.authors FROM publish_books pb" +
                    " JOIN books b ON b.id = pb.book_id" +
                    " JOIN publishes p ON p.id = pb.publish_id" +
                    " JOIN languages l ON l.id = b.language_id" +
                   $" WHERE pb.id = {selected_publish_book_id};";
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
                    sql = "SELECT surname, name, patronymic, birthday FROM authors" +
                        $" WHERE id = any(ARRAY[{arrayToString(authors)}]);";
                    cmd = new NpgsqlCommand(sql, conn);
                    using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                    {
                        authors_lb.Items.Clear();
                        while (rdr.Read())
                        {
                            string birthday = rdr.GetDateTime(3).ToString("dd.MM.yyy");
                            authors_lb.Items.Add($"{rdr.GetString(0)} {rdr.GetString(1)}" +
                                $" {rdr.GetString(2)} ({birthday})");
                        }

                        rdr.Close();
                    }
                }
                //поступление
                sql = "SELECT id \"№\", date_come \"Дата поступления\"," +
                    " count \"Количество\", price \"Цена\" FROM shop_books" +
                        $" WHERE publish_book_id = {selected_publish_book_id};";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    come_info_dgv.Columns.Clear();

                    come_info_dgv.DataSource = ds.Tables[0];
                    come_info_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                panel1.Enabled = true;
                come_info_dgv.Enabled = true;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }
       
        static public string arrayToString(int[] array)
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
            using (var ShopBookAdd = new ShopBooksAdd(conn))
            {
                if (ShopBookAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            updateBooks();
            MessageBox.Show("Книга добавлена в магазин!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Удаление книги из магазина
            var answer = MessageBox.Show("Продолжить удаление?",
                "Удаление книг из магазина", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int selectedCount = shop_books_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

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
                conn.Close();
                updateBooks();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int selectedCount = come_info_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            if (selectedCount == come_info_dgv.Rows.Count)
            {
                MessageBox.Show("Для удаление всей информации о поступлении удалите книгу из магазина.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                foreach (DataGridViewRow row in come_info_dgv.SelectedRows)
                {

                    //удаляем
                    string sb_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM shop_books WHERE id = {sb_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                if (sbFilter != null)
                    if (sbFilter.Count != -1 ||
                        sbFilter.Date_come != null ||
                        sbFilter.Price != -1)
                    {
                        updateBooks(false);
                    }
                UpdateBookInfo();
                MessageBox.Show("Выбранные данные удалены из поступления книг!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show("Что-то пошло не так! Обновление данных...",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                updateBooks();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //добавление поступления
            using (var ShopBookAdd = new ShopBooksAdd(conn, selected_publish_book_id))
            {
                if (ShopBookAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            UpdateBookInfo();
            MessageBox.Show("Данные о поступлении книги добавлены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int selectedCount = come_info_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            var selectedRow = come_info_dgv.SelectedRows[0];
            ComeInfo comeInfo = new ComeInfo()
            {
                shop_book_id = (int)selectedRow.Cells[0].Value,
                date_come = (DateTime)selectedRow.Cells[1].Value,
                count = (int)selectedRow.Cells[2].Value,
                price = (decimal)selectedRow.Cells[3].Value
            };           

            using (var ShopBookChange = new ShopBooksAdd(conn, selected_publish_book_id, comeInfo))
            {
                if (ShopBookChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            if (sbFilter != null)
            if (sbFilter.Count != -1 ||
                sbFilter.Date_come != null ||
                sbFilter.Price != -1)
            {
                updateBooks(false);
            }
            
            UpdateBookInfo();
            MessageBox.Show("Данные о поступлении книги изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
    }

    public struct ComeInfo
    {
        public int shop_book_id;
        public decimal price;
        public int count;
        public DateTime date_come;
        public ComeInfo(int shop_book_id, decimal price, int count,
            DateTime date_come)
        {
            this.shop_book_id = shop_book_id;
            this.price = price;
            this.count = count;
            this.date_come = date_come;
        }
    }
}
