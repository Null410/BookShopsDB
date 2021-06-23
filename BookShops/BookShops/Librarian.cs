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
    public partial class Librarian : UserControl
    {
        NpgsqlConnection conn = null;
        int selected_book_id = 0;
        BFilterParams bFilter = null;
        public Librarian(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            updateBooks();
        }

        private void clearInfo()
        {
            selected_book_id = 0;
            name_tb.Clear();
            language_tb.Clear();
            authors_dgv.DataSource = null;
            authors_dgv.Rows.Clear();
            authors_dgv.Enabled = false;
            publishes_dgv.DataSource = null;
            publishes_dgv.Rows.Clear();
            publishes_dgv.Enabled = false;
            panel1.Enabled = false;
        }

        private void updateBooks(bool isClearInto = true)
        {
            if (isClearInto) clearInfo();
            try
            {
                conn.Open();
                string sql = "SELECT id \"№\", name \"Книга\" FROM books b";
                if (bFilter != null)
                {
                    if (bFilter.Publish_id != -1 || bFilter.Year_publish != -1)
                    {
                        sql = "SELECT DISTINCT(b.id) \"№\", name \"Книга\" FROM books b" +
                            " JOIN publish_books pb ON b.id = pb.book_id";
                    }
                        //добавить параметры фильтра
                        sql += " WHERE true";
                    if (bFilter.Name != null)
                        sql += $" AND b.name = '{bFilter.Name}'";
                    if (bFilter.Language_id != -1)
                        sql += $" AND b.language_id = {bFilter.Language_id}";
                    if (bFilter.Author_id != -1)
                    {
                        if (bFilter.Author_id == 0)
                        {
                            sql += $" AND array_length(b.authors, 1) = 0";
                        }
                        else
                        {
                            sql += $" AND {bFilter.Author_id} = any(b.authors)";
                        }
                    }
                    if (bFilter.Publish_id != -1)
                        sql += $" AND pb.publish_id = {bFilter.Publish_id}";
                    if (bFilter.Year_publish != -1)
                        sql += $" AND pb.year_publish = {bFilter.Year_publish}";
                    
                }
                //sql += " LIMIT 100";
                var cmd = new NpgsqlCommand(sql, conn);
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    books_dgv.Columns.Clear();
                    books_dgv.DataSource = ds.Tables[0];
                    books_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
            }

        }

        private void UpdateBookInfo()
        {
            authors_dgv.DataSource = null;
            authors_dgv.Rows.Clear();
            try
            {
                conn.Open();
                //основная информация
                string sql = "SELECT name, (SELECT language FROM languages " +
                    " WHERE id = language_id)," +
                    " b.authors FROM books b" +
                   $" WHERE b.id = {selected_book_id};";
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
                    language_tb.Text = rdr.GetString(1);
                    authors = (int[])rdr.GetValue(2);
                    rdr.Close();
                }
                //авторы
                if (authors.Length != 0)
                {
                    sql = "SELECT id \"№\", surname \"Фамилия\", name \"Имя\", patronymic \"Отчество\"," +
                        " birthday \"Дата рождения\", death \"Дата смерти\" FROM authors" +
                        $" WHERE id = any(ARRAY[{Seller.arrayToString(authors)}]);";
                    cmd = new NpgsqlCommand(sql, conn);
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        authors_dgv.Columns.Clear();
                        authors_dgv.DataSource = ds.Tables[0];
                        authors_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                }
                //издательства
                sql = "SELECT pb.id \"№\", p.name \"Издательство\"," +
                    " pb.year_publish \"Год издания\" " +
                    " FROM publish_books pb" +
                    " JOIN publishes p ON p.id = pb.publish_id " +
                   $" WHERE book_id = {selected_book_id};";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    publishes_dgv.Columns.Clear();

                    publishes_dgv.DataSource = ds.Tables[0];
                    publishes_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                panel1.Enabled = true;
                publishes_dgv.Enabled = true;
                authors_dgv.Enabled = true;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                updateBooks();
            }
        }

        private void books_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //информация
            if (e.RowIndex < 0) return;
            //string pb_id = shop_books_dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            selected_book_id = (int)books_dgv.Rows[e.RowIndex].Cells[0].Value;
            UpdateBookInfo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Удаление книги
            var answer = MessageBox.Show("Продолжить удаление?",
                "Удаление книг", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int selectedCount = books_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                foreach (DataGridViewRow row in books_dgv.SelectedRows)
                {
                    //удаляем
                    string b_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM books WHERE id = {b_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                updateBooks();
                MessageBox.Show("Выбранные книги удалены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                updateBooks();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //параметры фильтра
            if (bFilter != null)
            {
                button7.Text = "Фильтр";
                bFilter = null;
                updateBooks();
                return;
            }
            //выбор параметров
            using (var Filter = new BooksFilter(conn))
            {
                if (Filter.ShowDialog() != DialogResult.OK)
                    return;
                bFilter = Filter.BFilter;
            }
            button7.Text = "Сбросить";
            updateBooks();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int selectedCount = publishes_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            NpgsqlTransaction trans = null;
            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                foreach (DataGridViewRow row in publishes_dgv.SelectedRows)
                {

                    //удаляем
                    string pb_id = row.Cells[0].Value.ToString();
                    var sql = $"DELETE FROM publish_books WHERE id = {pb_id};";
                    //shop_books_dgv.Rows.RemoveAt(row.Index);
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Transaction = trans;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
                conn.Close();
                
                if (bFilter != null)
                    if (bFilter.Publish_id != -1 ||
                        bFilter.Year_publish != -1)
                    {
                        updateBooks(false);
                    }
                UpdateBookInfo();
                MessageBox.Show("Выбранные издательства книги удалены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (trans != null)
                    trans.Rollback();
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                conn.Close();
                //updateBooks();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Добавление книги
            using (var BookAdd = new BooksAdd(conn))
            {
                if (BookAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            updateBooks();
            MessageBox.Show("Книга добавлена!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (selected_book_id == 0) return;

            using (var BookChange = new BooksAdd(conn, selected_book_id))
            {
                if (BookChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            if (bFilter != null)
                if (bFilter.Name != null ||
                    bFilter.Language_id != -1 ||
                    bFilter.Author_id != -1)
                {
                    updateBooks(false);
                }
            UpdateBookInfo();
            MessageBox.Show("Данные книги изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //добавление поступления
            using (var PublishBookAdd = new PublishBooksAdd(conn, selected_book_id))
            {
                if (PublishBookAdd.ShowDialog() != DialogResult.OK)
                    return;
            }
            UpdateBookInfo();
            MessageBox.Show("Данные об издательстве книги добавлены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int selectedCount = publishes_dgv.SelectedRows.Count;
            if (selectedCount == 0) return;
            int publish_book_id = (int)publishes_dgv.SelectedRows[0].Cells[0].Value;
            
            using (var PublishBookChange = new PublishBooksAdd(conn,
                selected_book_id, publish_book_id))
            {
                if (PublishBookChange.ShowDialog() != DialogResult.OK)
                    return;
            }
            if (bFilter != null)
                if (bFilter.Publish_id != -1 ||
                    bFilter.Year_publish != -1)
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
}
