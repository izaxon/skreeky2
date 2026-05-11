namespace SkreekyListener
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
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.channelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aLLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cH5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.languageFilterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.kmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kmToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.kmToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.kmToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.infinityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Skreeky Listener";
            this.notifyIcon1.Visible = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.channelToolStripMenuItem,
            this.rangeToolStripMenuItem,
            this.languageFilterToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(154, 120);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // channelToolStripMenuItem
            // 
            this.channelToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aLLToolStripMenuItem,
            this.cH1ToolStripMenuItem,
            this.cH2ToolStripMenuItem,
            this.cH3ToolStripMenuItem,
            this.cH4ToolStripMenuItem,
            this.cH5ToolStripMenuItem});
            this.channelToolStripMenuItem.Name = "channelToolStripMenuItem";
            this.channelToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.channelToolStripMenuItem.Text = "&Channel";
            // 
            // aLLToolStripMenuItem
            // 
            this.aLLToolStripMenuItem.Checked = true;
            this.aLLToolStripMenuItem.CheckOnClick = true;
            this.aLLToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.aLLToolStripMenuItem.Name = "aLLToolStripMenuItem";
            this.aLLToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.aLLToolStripMenuItem.Text = "ALL";
            this.aLLToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // cH1ToolStripMenuItem
            // 
            this.cH1ToolStripMenuItem.CheckOnClick = true;
            this.cH1ToolStripMenuItem.Name = "cH1ToolStripMenuItem";
            this.cH1ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH1ToolStripMenuItem.Text = "CH1";
            this.cH1ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // cH2ToolStripMenuItem
            // 
            this.cH2ToolStripMenuItem.CheckOnClick = true;
            this.cH2ToolStripMenuItem.Name = "cH2ToolStripMenuItem";
            this.cH2ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH2ToolStripMenuItem.Text = "CH2";
            this.cH2ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // cH3ToolStripMenuItem
            // 
            this.cH3ToolStripMenuItem.CheckOnClick = true;
            this.cH3ToolStripMenuItem.Name = "cH3ToolStripMenuItem";
            this.cH3ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH3ToolStripMenuItem.Text = "CH3";
            this.cH3ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // cH4ToolStripMenuItem
            // 
            this.cH4ToolStripMenuItem.CheckOnClick = true;
            this.cH4ToolStripMenuItem.Name = "cH4ToolStripMenuItem";
            this.cH4ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH4ToolStripMenuItem.Text = "CH4";
            this.cH4ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // cH5ToolStripMenuItem
            // 
            this.cH5ToolStripMenuItem.CheckOnClick = true;
            this.cH5ToolStripMenuItem.Name = "cH5ToolStripMenuItem";
            this.cH5ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cH5ToolStripMenuItem.Text = "CH5";
            this.cH5ToolStripMenuItem.CheckedChanged += new System.EventHandler(this.cH1ToolStripMenuItem_CheckedChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(150, 6);
            // 
            // languageFilterToolStripMenuItem
            // 
            this.languageFilterToolStripMenuItem.Checked = true;
            this.languageFilterToolStripMenuItem.CheckOnClick = true;
            this.languageFilterToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.languageFilterToolStripMenuItem.Name = "languageFilterToolStripMenuItem";
            this.languageFilterToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.languageFilterToolStripMenuItem.Text = "&Language filter";
            // 
            // rangeToolStripMenuItem
            // 
            this.rangeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mToolStripMenuItem,
            this.mToolStripMenuItem1,
            this.mToolStripMenuItem2,
            this.kmToolStripMenuItem,
            this.kmToolStripMenuItem1,
            this.kmToolStripMenuItem2,
            this.kmToolStripMenuItem3,
            this.infinityToolStripMenuItem});
            this.rangeToolStripMenuItem.Name = "rangeToolStripMenuItem";
            this.rangeToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.rangeToolStripMenuItem.Text = "&Range";
            this.rangeToolStripMenuItem.Visible = false;
            // 
            // mToolStripMenuItem
            // 
            this.mToolStripMenuItem.Name = "mToolStripMenuItem";
            this.mToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.mToolStripMenuItem.Text = "30 m";
            // 
            // mToolStripMenuItem1
            // 
            this.mToolStripMenuItem1.Name = "mToolStripMenuItem1";
            this.mToolStripMenuItem1.Size = new System.Drawing.Size(152, 22);
            this.mToolStripMenuItem1.Text = "100 m";
            // 
            // mToolStripMenuItem2
            // 
            this.mToolStripMenuItem2.Name = "mToolStripMenuItem2";
            this.mToolStripMenuItem2.Size = new System.Drawing.Size(152, 22);
            this.mToolStripMenuItem2.Text = "1 000 m";
            // 
            // kmToolStripMenuItem
            // 
            this.kmToolStripMenuItem.Name = "kmToolStripMenuItem";
            this.kmToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.kmToolStripMenuItem.Text = "10 km";
            // 
            // kmToolStripMenuItem1
            // 
            this.kmToolStripMenuItem1.Name = "kmToolStripMenuItem1";
            this.kmToolStripMenuItem1.Size = new System.Drawing.Size(152, 22);
            this.kmToolStripMenuItem1.Text = "100 km";
            // 
            // kmToolStripMenuItem2
            // 
            this.kmToolStripMenuItem2.Name = "kmToolStripMenuItem2";
            this.kmToolStripMenuItem2.Size = new System.Drawing.Size(152, 22);
            this.kmToolStripMenuItem2.Text = "2 000 km";
            // 
            // kmToolStripMenuItem3
            // 
            this.kmToolStripMenuItem3.Name = "kmToolStripMenuItem3";
            this.kmToolStripMenuItem3.Size = new System.Drawing.Size(152, 22);
            this.kmToolStripMenuItem3.Text = "20 000 km";
            // 
            // infinityToolStripMenuItem
            // 
            this.infinityToolStripMenuItem.Name = "infinityToolStripMenuItem";
            this.infinityToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.infinityToolStripMenuItem.Text = "Infinity";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Location = new System.Drawing.Point(-1000, -1000);
            this.Name = "Form1";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Skreeky Listener";
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem channelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aLLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cH5ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem languageFilterToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem rangeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem kmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kmToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem kmToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem kmToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem infinityToolStripMenuItem;
    }
}

