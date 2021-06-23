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
    public partial class FunctionText : UserControl
    {
        public FunctionText()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var mask = textBox1.Text.Trim();
            if (String.IsNullOrEmpty(mask)) return;
            Functions.setTable($"'{mask}'");
        }
    }
}
