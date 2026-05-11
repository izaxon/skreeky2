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
    public partial class FormOptions : Form
    {
        public FormOptions()
        {
            InitializeComponent();
        }

        public string TwitterUsername
        {
            get
            {
                return textBoxTwitterUsername.Text;
            }
            set
            {
                textBoxTwitterUsername.Text = value;
            }
        }

        public string TwitterPassword
        {
            get
            {
                return textBoxTwitterPassword.Text;
            }
            set
            {
                textBoxTwitterPassword.Text = value;
            }
        }
    }
}