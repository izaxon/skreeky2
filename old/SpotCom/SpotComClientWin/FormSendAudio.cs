using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Skreeky
{
    public partial class FormSendAudio : Form
    {
        private Form1 form;

        public FormSendAudio(Form1 form)
        {
            InitializeComponent();
            comboBoxInterval.SelectedIndex = 3;
            this.form = form;
        }

        private bool running = false;
        private void buttonStartStop_Click(object sender, EventArgs e)
        {
            if (running)
            {
                buttonStartStop.Text = "Start";
                comboBoxInterval.Enabled = true;
                timer1.Stop();
                running = false;
            }
            else
            {
                buttonStartStop.Text = "Stop";
                comboBoxInterval.Enabled = false;
                timer1_Tick(sender, e);
                running = true;
                timer1.Interval = new int[] { 60000 * 10, 60000 * 15, 60000 * 30, 60000 * 60, 60000 * 120 }[comboBoxInterval.SelectedIndex];
                timer1.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                labelLastSent.Text = DateTime.Now.ToShortTimeString();
                form.UploadFile(textBox1.Text.Trim());
            }
            catch (Exception ex)
            {
                labelLastSent.Text = ex.Message;
            }
        }

        private void FormSendAudio_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (running)
            {
                buttonStartStop_Click(sender, e);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
