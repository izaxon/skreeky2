namespace Skreeky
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
            this.button1 = new System.Windows.Forms.Button();
            this.checkBoxConnected = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timerRecording = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxLat = new System.Windows.Forms.TextBox();
            this.textBoxLong = new System.Windows.Forms.TextBox();
            this.timerInfo = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendAdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendAudioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendMessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendPhotoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.map = new VEarth.ucVEarth();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.webBanner = new System.Windows.Forms.WebBrowser();
            this.timerBanner = new System.Windows.Forms.Timer(this.components);
            this.timerMessage = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelOffline = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTotalClients = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelClientsNear = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.trackBarRadius = new System.Windows.Forms.TrackBar();
            this.label4 = new System.Windows.Forms.Label();
            this.labelRadius = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxChannel = new System.Windows.Forms.TextBox();
            this.comboBoxChannel = new System.Windows.Forms.ComboBox();
            this.skreekyButton = new VistaButtonTest.SkreekyButton();
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.button1.Location = new System.Drawing.Point(58, 171);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 59);
            this.button1.TabIndex = 0;
            this.button1.Text = "TALK";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // checkBoxConnected
            // 
            this.checkBoxConnected.AutoSize = true;
            this.checkBoxConnected.Enabled = false;
            this.checkBoxConnected.Location = new System.Drawing.Point(78, 38);
            this.checkBoxConnected.Name = "checkBoxConnected";
            this.checkBoxConnected.Size = new System.Drawing.Size(15, 14);
            this.checkBoxConnected.TabIndex = 3;
            this.checkBoxConnected.UseVisualStyleBackColor = true;
            this.checkBoxConnected.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Connected";
            this.label1.Visible = false;
            // 
            // timerRecording
            // 
            this.timerRecording.Tick += new System.EventHandler(this.timerRecording_Tick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Latitude:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Longitude:";
            // 
            // textBoxLat
            // 
            this.textBoxLat.Location = new System.Drawing.Point(74, 77);
            this.textBoxLat.Name = "textBoxLat";
            this.textBoxLat.Size = new System.Drawing.Size(64, 20);
            this.textBoxLat.TabIndex = 5;
            this.textBoxLat.Text = "57.1234";
            this.textBoxLat.TextChanged += new System.EventHandler(this.textBoxLat_TextChanged);
            // 
            // textBoxLong
            // 
            this.textBoxLong.Location = new System.Drawing.Point(74, 105);
            this.textBoxLong.Name = "textBoxLong";
            this.textBoxLong.Size = new System.Drawing.Size(64, 20);
            this.textBoxLong.TabIndex = 5;
            this.textBoxLong.Text = "12.3456";
            this.textBoxLong.TextChanged += new System.EventHandler(this.textBoxLat_TextChanged);
            // 
            // timerInfo
            // 
            this.timerInfo.Enabled = true;
            this.timerInfo.Interval = 10000;
            this.timerInfo.Tick += new System.EventHandler(this.timerInfo_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(526, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sendToolStripMenuItem,
            this.sendAdToolStripMenuItem,
            this.sendAudioToolStripMenuItem,
            this.sendMessageToolStripMenuItem,
            this.sendPhotoToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // sendToolStripMenuItem
            // 
            this.sendToolStripMenuItem.Name = "sendToolStripMenuItem";
            this.sendToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sendToolStripMenuItem.Text = "S&end...";
            this.sendToolStripMenuItem.Click += new System.EventHandler(this.sendToolStripMenuItem_Click);
            // 
            // sendAdToolStripMenuItem
            // 
            this.sendAdToolStripMenuItem.Name = "sendAdToolStripMenuItem";
            this.sendAdToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sendAdToolStripMenuItem.Text = "Send &Ad...";
            this.sendAdToolStripMenuItem.Click += new System.EventHandler(this.sendAdToolStripMenuItem_Click);
            // 
            // sendAudioToolStripMenuItem
            // 
            this.sendAudioToolStripMenuItem.Name = "sendAudioToolStripMenuItem";
            this.sendAudioToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sendAudioToolStripMenuItem.Text = "Send A&udio...";
            this.sendAudioToolStripMenuItem.Click += new System.EventHandler(this.sendAudioToolStripMenuItem_Click);
            // 
            // sendMessageToolStripMenuItem
            // 
            this.sendMessageToolStripMenuItem.Name = "sendMessageToolStripMenuItem";
            this.sendMessageToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sendMessageToolStripMenuItem.Text = "Send &Message...";
            this.sendMessageToolStripMenuItem.Click += new System.EventHandler(this.sendMessageToolStripMenuItem_Click);
            // 
            // sendPhotoToolStripMenuItem
            // 
            this.sendPhotoToolStripMenuItem.Name = "sendPhotoToolStripMenuItem";
            this.sendPhotoToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sendPhotoToolStripMenuItem.Text = "Send &Photo...";
            this.sendPhotoToolStripMenuItem.Click += new System.EventHandler(this.sendPhotoToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(155, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.toolsToolStripMenuItem.Text = "&Tools";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.settingsToolStripMenuItem.Text = "&Settings...";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // helToolStripMenuItem
            // 
            this.helToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helToolStripMenuItem.Name = "helToolStripMenuItem";
            this.helToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.aboutToolStripMenuItem.Text = "&About...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // map
            // 
            this.map.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.map.AutoSize = true;
            this.map.Location = new System.Drawing.Point(252, 28);
            this.map.MapLocation = "57.1,11.7";
            this.map.Name = "map";
            this.map.Size = new System.Drawing.Size(262, 279);
            this.map.TabIndex = 8;
            this.map.VE_OnMouseClick += new VEarth.MouseClick(this.map_VE_OnMouseClick);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // webBanner
            // 
            this.webBanner.Location = new System.Drawing.Point(12, 247);
            this.webBanner.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBanner.Name = "webBanner";
            this.webBanner.ScrollBarsEnabled = false;
            this.webBanner.Size = new System.Drawing.Size(234, 60);
            this.webBanner.TabIndex = 9;
            this.webBanner.Url = new System.Uri("http://www.accelerando.se/spotcom/images/logo.gif", System.UriKind.Absolute);
            // 
            // timerBanner
            // 
            this.timerBanner.Enabled = true;
            this.timerBanner.Interval = 1000;
            this.timerBanner.Tick += new System.EventHandler(this.timerBanner_Tick);
            // 
            // timerMessage
            // 
            this.timerMessage.Enabled = true;
            this.timerMessage.Interval = 5000;
            this.timerMessage.Tick += new System.EventHandler(this.timerMessage_Tick);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelOffline,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabelTotalClients,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabelClientsNear,
            this.toolStripStatusLabel3});
            this.statusStrip1.Location = new System.Drawing.Point(0, 328);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(526, 22);
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabelOffline
            // 
            this.toolStripStatusLabelOffline.Name = "toolStripStatusLabelOffline";
            this.toolStripStatusLabelOffline.Size = new System.Drawing.Size(52, 17);
            this.toolStripStatusLabelOffline.Text = "OFFLINE";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(67, 17);
            this.toolStripStatusLabel1.Text = "Total users:";
            // 
            // toolStripStatusLabelTotalClients
            // 
            this.toolStripStatusLabelTotalClients.Name = "toolStripStatusLabelTotalClients";
            this.toolStripStatusLabelTotalClients.Size = new System.Drawing.Size(12, 17);
            this.toolStripStatusLabelTotalClients.Text = "-";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(63, 17);
            this.toolStripStatusLabel2.Text = "Peer users:";
            // 
            // toolStripStatusLabelClientsNear
            // 
            this.toolStripStatusLabelClientsNear.Name = "toolStripStatusLabelClientsNear";
            this.toolStripStatusLabelClientsNear.Size = new System.Drawing.Size(12, 17);
            this.toolStripStatusLabelClientsNear.Text = "-";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(62, 17);
            this.toolStripStatusLabel3.Text = "Latency:  -";
            // 
            // trackBarRadius
            // 
            this.trackBarRadius.AutoSize = false;
            this.trackBarRadius.LargeChange = 1000;
            this.trackBarRadius.Location = new System.Drawing.Point(81, 38);
            this.trackBarRadius.Maximum = 20000000;
            this.trackBarRadius.Name = "trackBarRadius";
            this.trackBarRadius.Size = new System.Drawing.Size(138, 33);
            this.trackBarRadius.SmallChange = 10;
            this.trackBarRadius.TabIndex = 11;
            this.trackBarRadius.TickFrequency = 1000000;
            this.trackBarRadius.Value = 100;
            this.trackBarRadius.Scroll += new System.EventHandler(this.trackBarRadius_Scroll);
            this.trackBarRadius.ValueChanged += new System.EventHandler(this.trackBarRadius_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Radius:";
            // 
            // labelRadius
            // 
            this.labelRadius.AutoSize = true;
            this.labelRadius.Location = new System.Drawing.Point(12, 51);
            this.labelRadius.Name = "labelRadius";
            this.labelRadius.Size = new System.Drawing.Size(27, 13);
            this.labelRadius.TabIndex = 2;
            this.labelRadius.Text = "(- m)";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(143, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 58);
            this.label5.TabIndex = 2;
            this.label5.Text = "Your current or wanted positition in decimal format.";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 140);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Channel:";
            // 
            // textBoxChannel
            // 
            this.textBoxChannel.Location = new System.Drawing.Point(74, 137);
            this.textBoxChannel.Name = "textBoxChannel";
            this.textBoxChannel.Size = new System.Drawing.Size(128, 20);
            this.textBoxChannel.TabIndex = 5;
            this.textBoxChannel.Text = "*";
            this.textBoxChannel.Visible = false;
            this.textBoxChannel.TextChanged += new System.EventHandler(this.textBoxChannel_TextChanged);
            // 
            // comboBoxChannel
            // 
            this.comboBoxChannel.FormattingEnabled = true;
            this.comboBoxChannel.Items.AddRange(new object[] {
            "ALL",
            "CH1",
            "CH2",
            "CH3",
            "CH4",
            "CH5"});
            this.comboBoxChannel.Location = new System.Drawing.Point(74, 136);
            this.comboBoxChannel.Name = "comboBoxChannel";
            this.comboBoxChannel.Size = new System.Drawing.Size(121, 21);
            this.comboBoxChannel.TabIndex = 12;
            this.comboBoxChannel.SelectedIndexChanged += new System.EventHandler(this.comboBoxChannel_SelectedIndexChanged);
            this.comboBoxChannel.TextChanged += new System.EventHandler(this.comboBoxChannel_TextChanged);
            // 
            // skreekyButton
            // 
            this.skreekyButton.BackColor = System.Drawing.Color.Transparent;
            this.skreekyButton.BaseColor = System.Drawing.Color.RoyalBlue;
            this.skreekyButton.ButtonText = "TALK";
            this.skreekyButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skreekyButton.Location = new System.Drawing.Point(58, 171);
            this.skreekyButton.Name = "skreekyButton";
            this.skreekyButton.Size = new System.Drawing.Size(128, 59);
            this.skreekyButton.TabIndex = 13;
            this.skreekyButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.skreekyButton_MouseDown);
            this.skreekyButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.skreekyButton_MouseUp);
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(193, 171);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(75, 23);
            this.axWindowsMediaPlayer1.TabIndex = 14;
            this.axWindowsMediaPlayer1.Visible = false;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.ClientSize = new System.Drawing.Size(526, 350);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.Controls.Add(this.skreekyButton);
            this.Controls.Add(this.comboBoxChannel);
            this.Controls.Add(this.trackBarRadius);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.webBanner);
            this.Controls.Add(this.map);
            this.Controls.Add(this.textBoxChannel);
            this.Controls.Add(this.textBoxLong);
            this.Controls.Add(this.textBoxLat);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.checkBoxConnected);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.labelRadius);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Skreeky";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.Form1_DragDrop);
            this.DragOver += new System.Windows.Forms.DragEventHandler(this.Form1_DragOver);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRadius)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox checkBoxConnected;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timerRecording;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxLat;
        private System.Windows.Forms.TextBox textBoxLong;
        private System.Windows.Forms.Timer timerInfo;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendToolStripMenuItem;
        private VEarth.ucVEarth map;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.WebBrowser webBanner;
        private System.Windows.Forms.Timer timerBanner;
        private System.Windows.Forms.ToolStripMenuItem sendAdToolStripMenuItem;
        private System.Windows.Forms.Timer timerMessage;
        private System.Windows.Forms.ToolStripMenuItem sendMessageToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTotalClients;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelClientsNear;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelOffline;
        private System.Windows.Forms.TrackBar trackBarRadius;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelRadius;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolStripMenuItem helToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxChannel;
        private System.Windows.Forms.ComboBox comboBoxChannel;
        private VistaButtonTest.SkreekyButton skreekyButton;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.ToolStripMenuItem sendAudioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendPhotoToolStripMenuItem;
    }
}

