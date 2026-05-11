using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SpotCom_Server_Monitor
{
    public partial class Form1 : Form
    {
        private DateTime lastStartTimestamp = DateTime.Now;

        public Form1()
        {
            InitializeComponent();
        }

        private int GetProcessCount(string executable)
        {
            int count = 0;
            System.Diagnostics.Process[] processes = System.Diagnostics.Process.GetProcesses();
            foreach (System.Diagnostics.Process process in processes)
            {
                if (process.MainModule.ModuleName == executable)
                {
                    count++;
                }
            }
            return count;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if ((System.Diagnostics.Process.GetProcessesByName("Skreeky").Length > 1)/* || 
                    (lastStartTimestamp.AddMinutes(30) < DateTime.Now)*/)
                //if(GetProcessCount("Skreeky.exe") > 1)
                {
                    // Kill
                    System.Diagnostics.Process[] processes = System.Diagnostics.Process.GetProcessesByName("Skreeky");
                    foreach (System.Diagnostics.Process process in processes)
                    {
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                        }
                    }
                    System.Threading.Thread.Sleep(1000);
                    richTextBox1.SelectedText = DateTime.Now.ToString() + "\tKilled multiple processes\r\n";
                }
            }
            catch (Exception ex)
            {
                richTextBox1.SelectedText = DateTime.Now.ToString() + "\tKill error: " + ex.Message + "\r\n";
            }

            try
            {
                //if (GetProcessCount("Skreeky.exe") == 0)
                if (System.Diagnostics.Process.GetProcessesByName("Skreeky").Length == 0)
                {
                    System.Diagnostics.Process.Start(Properties.Settings.Default.SkreekyPath);
                    richTextBox1.SelectedText = DateTime.Now.ToString() + "\tStarted Skreeky\r\n";
                    lastStartTimestamp = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                richTextBox1.SelectedText = DateTime.Now.ToString() + "\tStart error: " + ex.Message + "\r\n";
            }
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            new FormSettings().ShowDialog();
            Properties.Settings.Default.Save();
        }
    }
}
