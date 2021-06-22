using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Npgsql;

namespace BookShops
{
    public partial class ChartForm : Form
    {
        NpgsqlConnection conn = null;
        public ChartForm(NpgsqlConnection conn, string role)
        {
            InitializeComponent();
            this.conn = conn;
            if (role == "librarian")
            {
                SetLanguagesChart();
            }
            else
            {
                SetStatisticChart();
            }
            
        }

        private void SetLanguagesChart()
        {
            try
            {
                conn.Open();
                var sql = "SELECT * FROM percent_books_languages";
                var cmd = new NpgsqlCommand(sql, conn);

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    
                    da.Fill(dt);
                    
                    chart1.DataSource = dt;
                    chart1.Series[0].XValueMember = "Язык";
                    chart1.Series[0].YValueMembers = "Процент книг";
                    setLanguagesDesign();
                    chart1.DataBind();
                }

                conn.Close();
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

        private void setLanguagesDesign()
        {
            chart1.Titles.Add("Процент книг по каждому языку");
            chart1.Titles[0].Font = new Font("Utopia", 14);
            chart1.ChartAreas[0].Area3DStyle.Enable3D = true;
            chart1.Series[0].ChartType = SeriesChartType.Pie;
            chart1.Series[0].LabelBackColor = Color.White;
            chart1.Series[0].Label = "#VAL";
            chart1.Series[0].LegendText = "#VALX = #VAL%";
        }
        private void SetStatisticChart()
        {
            chart1.Series[0].Name = "Количество";
            chart1.Series.Add(new Series("Общая стоимость (тыс.)"));
            
            try
            {
                conn.Open();
                var sql = "SELECT * FROM shop_books_years_statistic;";
                var cmd = new NpgsqlCommand(sql, conn);

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    chart1.DataSource = dt;
                    setStaticticDesign();
                    chart1.Series[0].XValueMember =
                        chart1.Series[1].XValueMember = "Год";
                    chart1.Series[0].YValueMembers = "Количество";
                    chart1.Series[1].YValueMembers = "Общая стоимость (тыс.)";
                    chart1.DataBind();
                }

                conn.Close();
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

        private void setStaticticDesign()
        {
            chart1.Titles.Add("Количество и общая стоимость поступивших книг");
            chart1.Titles[0].Font = new Font("Utopia", 14);
            chart1.Series[0].Label =
                chart1.Series[1].Label = "#VAL";
            chart1.Series[0].LabelBackColor =
                chart1.Series[1].LabelBackColor = Color.White;
            chart1.Series[0].LabelBorderColor =
                chart1.Series[1].LabelBorderColor = Color.Black;
            chart1.Series[0].BorderColor =
                chart1.Series[1].BorderColor = Color.Black;
            chart1.Palette = ChartColorPalette.SeaGreen;
        }
    }
}

