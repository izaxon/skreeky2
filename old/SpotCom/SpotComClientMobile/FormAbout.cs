using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Skreeky
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
            label1.Text = label1.Text.Replace("1.0", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://skreeky.com", "");
        }
    }
}