using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace paintback
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Color_Click(object sender, EventArgs e)
        {
            DialogResult Window = Backedcolor.ShowDialog();
            if (Window == DialogResult.OK)
            {
                this.BackColor = Backedcolor.Color;
            }
            Colorcode.Text = Backedcolor.Color.Name;
            Colorname.Text = Backedcolor.Color.ToString();
            colorred.Text = Backedcolor.Color.R.ToString();
            colorgreen.Text = Backedcolor.Color.G.ToString();
            colorblue.Text = Backedcolor.Color.B.ToString();
        }
    }
}
