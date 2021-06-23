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
    public partial class FunctionInterval : UserControl
    {
        public FunctionInterval()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var date1 = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            var date2 = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            Functions.setTable($"'{date1}','{date2}'");
        }
    }
}
