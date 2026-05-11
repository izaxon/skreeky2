namespace SkreekyBeep
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.audioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.beepModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.languageFilterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.channelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aLLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aLLenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.timerReconnect = new System.Windows.Forms.Timer(this.components);
            this.aLLkoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "SkreekyBeep";
            this.notifyIcon1.Visible = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.audioToolStripMenuItem,
            this.beepModeToolStripMenuItem,
            this.languageFilterToolStripMenuItem,
            this.channelToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(156, 164);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.aboutToolStripMenuItem.Text = "About...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // audioToolStripMenuItem
            // 
            this.audioToolStripMenuItem.CheckOnClick = true;
            this.audioToolStripMenuItem.Name = "audioToolStripMenuItem";
            this.audioToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.audioToolStripMenuItem.Text = "&Audio";
            // 
            // beepModeToolStripMenuItem
            // 
            this.beepModeToolStripMenuItem.Checked = true;
            this.beepModeToolStripMenuItem.CheckOnClick = true;
            this.beepModeToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.beepModeToolStripMenuItem.Name = "beepModeToolStripMenuItem";
            this.beepModeToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.beepModeToolStripMenuItem.Text = "&Beep";
            // 
            // languageFilterToolStripMenuItem
            // 
            this.languageFilterToolStripMenuItem.Checked = true;
            this.languageFilterToolStripMenuItem.CheckOnClick = true;
            this.languageFilterToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.languageFilterToolStripMenuItem.Name = "languageFilterToolStripMenuItem";
            this.languageFilterToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.languageFilterToolStripMenuItem.Text = "Language Filter";
            this.languageFilterToolStripMenuItem.CheckedChanged += new System.EventHandler(this.languageFilterToolStripMenuItem_CheckedChanged);
            // 
            // channelToolStripMenuItem
            // 
            this.channelToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aLLToolStripMenuItem,
            this.cH1ToolStripMenuItem,
            this.cH2ToolStripMenuItem,
            this.cH3ToolStripMenuItem,
            this.cH4ToolStripMenuItem,
            this.cH5ToolStripMenuItem,
            this.aLLenToolStripMenuItem,
            this.aLLkoToolStripMenuItem});
            this.channelToolStripMenuItem.Name = "channelToolStripMenuItem";
            this.channelToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.channelToolStripMenuItem.Text = "Channel";
            // 
            // aLLToolStripMenuItem
            // 
            this.aLLToolStripMenuItem.Checked = true;
            this.aLLToolStripMenuItem.CheckOnClick = true;
            this.aLLToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.aLLToolStripMenuItem.Name = "aLLToolStripMenuItem";
            this.aLLToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.aLLToolStripMenuItem.Text = "ALL";
            this.aLLToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // cH1ToolStripMenuItem
            // 
            this.cH1ToolStripMenuItem.CheckOnClick = true;
            this.cH1ToolStripMenuItem.Name = "cH1ToolStripMenuItem";
            this.cH1ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH1ToolStripMenuItem.Text = "CH1";
            this.cH1ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // cH2ToolStripMenuItem
            // 
            this.cH2ToolStripMenuItem.CheckOnClick = true;
            this.cH2ToolStripMenuItem.Name = "cH2ToolStripMenuItem";
            this.cH2ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH2ToolStripMenuItem.Text = "CH2";
            this.cH2ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // cH3ToolStripMenuItem
            // 
            this.cH3ToolStripMenuItem.CheckOnClick = true;
            this.cH3ToolStripMenuItem.Name = "cH3ToolStripMenuItem";
            this.cH3ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH3ToolStripMenuItem.Text = "CH3";
            this.cH3ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // cH4ToolStripMenuItem
            // 
            this.cH4ToolStripMenuItem.CheckOnClick = true;
            this.cH4ToolStripMenuItem.Name = "cH4ToolStripMenuItem";
            this.cH4ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH4ToolStripMenuItem.Text = "CH4";
            this.cH4ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // cH5ToolStripMenuItem
            // 
            this.cH5ToolStripMenuItem.CheckOnClick = true;
            this.cH5ToolStripMenuItem.Name = "cH5ToolStripMenuItem";
            this.cH5ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH5ToolStripMenuItem.Text = "CH5";
            this.cH5ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // aLLenToolStripMenuItem
            // 
            this.aLLenToolStripMenuItem.CheckOnClick = true;
            this.aLLenToolStripMenuItem.Name = "aLLenToolStripMenuItem";
            this.aLLenToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.aLLenToolStripMenuItem.Text = "ALL-en";
            this.aLLenToolStripMenuItem.CheckedChanged += new System.EventHandler(this.aLLToolStripMenuItem_CheckedChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(152, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(22, 40);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(75, 23);
            this.axWindowsMediaPlayer1.TabIndex = 1;
            // 
            // timerReconnect
            // 
            this.timerReconnect.Enabled = true;
            this.timerReconnect.Interval = 10000;
            this.timerReconnect.Tick += new System.EventHandler(this.timerReconnect_Tick);
            // 
            // aLLkoToolStripMenuItem
            // 
            this.aLLkoToolStripMenuItem.Name = "aLLkoToolStripMenuItem";
            this.aLLkoToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.aLLkoToolStripMenuItem.Text = "ALL-ko";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.Location = new System.Drawing.Point(-10000, -10000);
            this.Name = "Form1";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem beepModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem audioToolStripMenuItem;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.ToolStripMenuItem languageFilterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem channelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aLLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH5ToolStripMenuItem;
        private System.Windows.Forms.Timer timerReconnect;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aLLenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aLLkoToolStripMenuItem;
    }
}

