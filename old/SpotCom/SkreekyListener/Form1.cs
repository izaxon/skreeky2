using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SkreekyListener
{
    public partial class Form1 : Form
    {
        private string channel = "ALL";

        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cH1ToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            ToolStripMenuItem mi = (sender as ToolStripMenuItem);
            if (mi.Checked)
            {
                if (mi != cH1ToolStripMenuItem) cH1ToolStripMenuItem.Checked = false;
                if (mi != cH2ToolStripMenuItem) cH2ToolStripMenuItem.Checked = false;
                if (mi != cH3ToolStripMenuItem) cH3ToolStripMenuItem.Checked = false;
                if (mi != cH4ToolStripMenuItem) cH4ToolStripMenuItem.Checked = false;
                if (mi != cH5ToolStripMenuItem) cH5ToolStripMenuItem.Checked = false;
                if (mi != aLLToolStripMenuItem) aLLToolStripMenuItem.Checked = false;
                channel = mi.Text;
            }
        }
    }
}
