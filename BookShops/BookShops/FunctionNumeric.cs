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
    public partial class FunctionNumeric : UserControl
    {
        public FunctionNumeric()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Functions.setTable(((int)numericUpDown1.Value).ToString());
        }
    }
}
