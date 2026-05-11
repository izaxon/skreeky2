using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Skreeky
{
    public partial class FormSendMessage : Form
    {
        public FormSendMessage()
        {
            InitializeComponent();
        }

        public string MessageText
        {
            get
            {
                return textBox1.Text;
            }
            set
            {
                textBox1.Text = value;
            }
        }
    }
}
