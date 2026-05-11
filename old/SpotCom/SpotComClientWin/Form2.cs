using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Skreeky
{
    public partial class AdManager : Form
    {
        public AdManager()
        {
            InitializeComponent();
        }

        private void trackbarRadius_Scroll(object sender, EventArgs e)
        {
            //double x = trackbarRadius.Value;

            //x = x / trackbarRadius.Maximum;

            //y=42458*System.Math.Sqrt(X)*System.Math.Sqrt(X)*System.Math.Sqrt(X) - 28300*System.Math.Sqrt(X)*System.Math.Sqrt(X)+5812*System.Math.Sqrt(X) + 30;
        }
    }
}
