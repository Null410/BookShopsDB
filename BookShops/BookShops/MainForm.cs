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
    public partial class MainForm : Form
    {
        UserControl user = null;
        string conn_param;
        NpgsqlConnection conn = null;
        string role;
        static public int shop_id;
        string viewsFile = "views.txt";
        string functionFile = "functions.txt";
        public MainForm(string conn_param, string role, int shop_id = 0)
        {
            InitializeComponent();
            this.role = role;
            this.conn_param = conn_param;
            MainForm.shop_id = shop_id;
            conn = new NpgsqlConnection(conn_param);
            adminToolStripMenuItem.Visible = false;
            setUserForm();
        }

        private void setUserForm()
        {
            switch (role)
            {
                case "admin":
                    user = new Admin(conn);
                    Text = "Администратор";
                    adminToolStripMenuItem.Visible = true;
                    break;
                case "seller":
                    user = new Seller(conn);
                    Text = "Продавец";
                    break;
                case "librarian":
                    user = new Librarian(conn);
                    Text = "Библиотекарь";
                    break;
                default:
                    Close();
                    break;
            }
            user.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(user);
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            conn.Close();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void диаграммаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ChartForm(conn, role).ShowDialog();
        }

        private void экспортToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM shop_books_years_statistic";
            if (role == "librarian")
            {
                sql = "SELECT * FROM percent_books_languages";
            }
            try
            {
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    var saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Excel(*.xlsx)|*.xlsx";
                    if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                        return;
                    // получаем выбранный файл
                    string filename = saveFileDialog.FileName;
                    ExportToExcel(dt, filename);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                        "Ошибка",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
        }
        private void ExportToExcel(DataTable tbl, string excelFilePath = null)
        {
            try
            {
                if (tbl == null || tbl.Columns.Count == 0)
                    throw new Exception("Пустая таблица!\n");
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Workbooks.Add();
                Microsoft.Office.Interop.Excel._Worksheet workSheet = excelApp.ActiveSheet;

                // Заголовки
                for (var i = 0; i < tbl.Columns.Count; i++)
                {
                    workSheet.Cells[1, i + 1] = tbl.Columns[i].ColumnName;
                }
                // данные
                for (var i = 0; i < tbl.Rows.Count; i++)
                {
                    // ? формат даты
                    for (var j = 0; j < tbl.Columns.Count; j++)
                    {
                        workSheet.Cells[i + 2, j + 1] = tbl.Rows[i][j];
                    }
                }

                if (!string.IsNullOrEmpty(excelFilePath))
                {
                    try
                    {
                        workSheet.SaveAs(excelFilePath);
                        excelApp.Quit();
                        MessageBox.Show("Экспорт данных завершен!",
                         "Успешно",
                          MessageBoxButtons.OK,
                         MessageBoxIcon.Information);
                    }
                    catch (Exception ex) 
                    {
                        MessageBox.Show("Файл не создан!",
                         "Внимание",
                          MessageBoxButtons.OK,
                         MessageBoxIcon.Information);
                    }
                }
                else
                { 
                    //файл не указан, вывод результата
                    excelApp.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                     "Ошибка",
                      MessageBoxButtons.OK,
                     MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            MainPanel.Controls.Clear();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            MainPanel.Controls.Add(user);
        }

        private void представленияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Queries(conn, viewsFile).ShowDialog();
        }

        private void справочникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainPanel.Controls.Clear();
            var directories = new SimpleDirectories(conn);
            directories.Dock = DockStyle.Fill;
            MainPanel.Controls.Add(directories);
            directoriesToolStripMenuItem.Enabled = false;
            mainToolStripMenuItem.Enabled = true;

        }

        private void mainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainPanel.Controls.Clear();
            directoriesToolStripMenuItem.Enabled = true;
            MainPanel.Controls.Add(user);
        }

        private void выборкиСУловиемToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Functions(conn, functionFile).ShowDialog();
        }
    }

    struct IndexItem
    {
        public int id;
        public string value;
        public IndexItem(int id, string value)
        {
            this.id = id;
            this.value = value;
        }
        public override string ToString()
        {
            if (id > 0) return id + ") " + value;
            return value;
        }
        public string getValue()
        {
            return value;
        }
    }
}
