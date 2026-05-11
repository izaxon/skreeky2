using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpotCom_Server_Monitor
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();
            propertyGrid1.SelectedObject = Properties.Settings.Default;
        }
    }
}
