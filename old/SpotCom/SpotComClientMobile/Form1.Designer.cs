namespace Skreeky
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MainMenu mainMenu1;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.mainMenu1 = new System.Windows.Forms.MainMenu();
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.menuItemAbout = new System.Windows.Forms.MenuItem();
            this.menuItemSendPhoto = new System.Windows.Forms.MenuItem();
            this.menuItemOptions = new System.Windows.Forms.MenuItem();
            this.menuItemExit = new System.Windows.Forms.MenuItem();
            this.checkBoxConnected = new System.Windows.Forms.CheckBox();
            this.checkBoxGps = new System.Windows.Forms.CheckBox();
            this.timerRecording = new System.Windows.Forms.Timer();
            this.timerInfo = new System.Windows.Forms.Timer();
            this.pictureBoxTalk = new System.Windows.Forms.PictureBox();
            this.pictureBoxTalkDisabled = new System.Windows.Forms.PictureBox();
            this.labelTotalClients = new System.Windows.Forms.Label();
            this.labelClientsNear = new System.Windows.Forms.Label();
            this.trackBarRadius = new System.Windows.Forms.TrackBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxChannelFilter = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timerAd = new System.Windows.Forms.Timer();
            this.timerMessage = new System.Windows.Forms.Timer();
            this.comboBoxChannel = new System.Windows.Forms.ComboBox();
            this.imageListButtons = new System.Windows.Forms.ImageList();
            this.label6 = new System.Windows.Forms.Label();
            this.webBrowser = new System.Windows.Forms.WebBrowser();
            this.timerStartup = new System.Windows.Forms.Timer();
            this.labelRange = new System.Windows.Forms.Label();
            this.checkBoxLanguageFilter = new System.Windows.Forms.CheckBox();
            this.pictureBoxConnected = new System.Windows.Forms.PictureBox();
            this.pictureBoxGps = new System.Windows.Forms.PictureBox();
            this.pictureBoxGpsOff = new System.Windows.Forms.PictureBox();
            this.pictureBoxConnectedOff = new System.Windows.Forms.PictureBox();
            this.buttonInvite = new System.Windows.Forms.Button();
            this.pictureBoxTwitter = new System.Windows.Forms.PictureBox();
            this.checkBoxTwitter = new System.Windows.Forms.CheckBox();
            this.pictureBoxFacebook = new System.Windows.Forms.PictureBox();
            this.pictureBoxDislike = new System.Windows.Forms.PictureBox();
            this.pictureBoxRepeat = new System.Windows.Forms.PictureBox();
            this.buttonReplay = new System.Windows.Forms.Button();
            this.buttonDislike = new System.Windows.Forms.Button();
            this.timerPhoto = new System.Windows.Forms.Timer();
            this.pictureBoxPhoto = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.Add(this.menuItem1);
            this.mainMenu1.MenuItems.Add(this.menuItemExit);
            // 
            // menuItem1
            // 
            this.menuItem1.MenuItems.Add(this.menuItemAbout);
            this.menuItem1.MenuItems.Add(this.menuItemSendPhoto);
            this.menuItem1.MenuItems.Add(this.menuItemOptions);
            resources.ApplyResources(this.menuItem1, "menuItem1");
            // 
            // menuItemAbout
            // 
            resources.ApplyResources(this.menuItemAbout, "menuItemAbout");
            this.menuItemAbout.Click += new System.EventHandler(this.menuItemAbout_Click);
            // 
            // menuItemSendPhoto
            // 
            resources.ApplyResources(this.menuItemSendPhoto, "menuItemSendPhoto");
            this.menuItemSendPhoto.Click += new System.EventHandler(this.menuItemSendPhoto_Click);
            // 
            // menuItemOptions
            // 
            resources.ApplyResources(this.menuItemOptions, "menuItemOptions");
            this.menuItemOptions.Click += new System.EventHandler(this.menuItemOptions_Click);
            // 
            // menuItemExit
            // 
            resources.ApplyResources(this.menuItemExit, "menuItemExit");
            this.menuItemExit.Click += new System.EventHandler(this.menuItemExit_Click);
            // 
            // checkBoxConnected
            // 
            this.checkBoxConnected.AutoCheck = false;
            resources.ApplyResources(this.checkBoxConnected, "checkBoxConnected");
            this.checkBoxConnected.Name = "checkBoxConnected";
            // 
            // checkBoxGps
            // 
            this.checkBoxGps.AutoCheck = false;
            resources.ApplyResources(this.checkBoxGps, "checkBoxGps");
            this.checkBoxGps.Name = "checkBoxGps";
            // 
            // timerRecording
            // 
            this.timerRecording.Interval = 5000;
            this.timerRecording.Tick += new System.EventHandler(this.timerRecording_Tick);
            // 
            // timerInfo
            // 
            this.timerInfo.Interval = 10000;
            this.timerInfo.Tick += new System.EventHandler(this.timerInfo_Tick);
            // 
            // pictureBoxTalk
            // 
            resources.ApplyResources(this.pictureBoxTalk, "pictureBoxTalk");
            this.pictureBoxTalk.Name = "pictureBoxTalk";
            this.pictureBoxTalk.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.pictureBoxTalk.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            // 
            // pictureBoxTalkDisabled
            // 
            resources.ApplyResources(this.pictureBoxTalkDisabled, "pictureBoxTalkDisabled");
            this.pictureBoxTalkDisabled.Name = "pictureBoxTalkDisabled";
            // 
            // labelTotalClients
            // 
            resources.ApplyResources(this.labelTotalClients, "labelTotalClients");
            this.labelTotalClients.Name = "labelTotalClients";
            // 
            // labelClientsNear
            // 
            resources.ApplyResources(this.labelClientsNear, "labelClientsNear");
            this.labelClientsNear.Name = "labelClientsNear";
            // 
            // trackBarRadius
            // 
            this.trackBarRadius.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            resources.ApplyResources(this.trackBarRadius, "trackBarRadius");
            this.trackBarRadius.LargeChange = 10;
            this.trackBarRadius.Maximum = 100;
            this.trackBarRadius.Name = "trackBarRadius";
            this.trackBarRadius.TickFrequency = 10;
            this.trackBarRadius.Value = 10;
            this.trackBarRadius.ValueChanged += new System.EventHandler(this.trackBarRadius_ValueChanged);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.trackBarRadius);
            this.panel1.Name = "panel1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.label1.Name = "label1";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // textBoxChannelFilter
            // 
            resources.ApplyResources(this.textBoxChannelFilter, "textBoxChannelFilter");
            this.textBoxChannelFilter.Name = "textBoxChannelFilter";
            this.textBoxChannelFilter.TextChanged += new System.EventHandler(this.textBoxChannelFilter_TextChanged);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            // 
            // timerAd
            // 
            this.timerAd.Enabled = true;
            this.timerAd.Interval = 10000;
            this.timerAd.Tick += new System.EventHandler(this.timerAd_Tick);
            // 
            // timerMessage
            // 
            this.timerMessage.Enabled = true;
            this.timerMessage.Interval = 5000;
            this.timerMessage.Tick += new System.EventHandler(this.timerMessage_Tick);
            // 
            // comboBoxChannel
            // 
            this.comboBoxChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            resources.ApplyResources(this.comboBoxChannel, "comboBoxChannel");
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items1"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items2"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items3"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items4"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items5"));
            this.comboBoxChannel.Items.Add(resources.GetString("comboBoxChannel.Items6"));
            this.comboBoxChannel.Name = "comboBoxChannel";
            this.comboBoxChannel.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBoxChannel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBoxChannel_KeyPress);
            this.comboBoxChannel.TextChanged += new System.EventHandler(this.comboBoxChannel_TextChanged);
            // 
            // imageListButtons
            // 
            resources.ApplyResources(this.imageListButtons, "imageListButtons");
            this.imageListButtons.Images.Clear();
            this.imageListButtons.Images.Add(((System.Drawing.Image)(resources.GetObject("resource"))));
            this.imageListButtons.Images.Add(((System.Drawing.Image)(resources.GetObject("resource1"))));
            this.imageListButtons.Images.Add(((System.Drawing.Image)(resources.GetObject("resource2"))));
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // webBrowser
            // 
            resources.ApplyResources(this.webBrowser, "webBrowser");
            this.webBrowser.Name = "webBrowser";
            this.webBrowser.ScriptErrorsSuppressed = true;
            // 
            // timerStartup
            // 
            this.timerStartup.Interval = 500;
            this.timerStartup.Tick += new System.EventHandler(this.timerStartup_Tick);
            // 
            // labelRange
            // 
            this.labelRange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            resources.ApplyResources(this.labelRange, "labelRange");
            this.labelRange.Name = "labelRange";
            // 
            // checkBoxLanguageFilter
            // 
            this.checkBoxLanguageFilter.Checked = true;
            this.checkBoxLanguageFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            resources.ApplyResources(this.checkBoxLanguageFilter, "checkBoxLanguageFilter");
            this.checkBoxLanguageFilter.Name = "checkBoxLanguageFilter";
            this.checkBoxLanguageFilter.CheckStateChanged += new System.EventHandler(this.checkBoxLanguageFilter_CheckStateChanged);
            // 
            // pictureBoxConnected
            // 
            resources.ApplyResources(this.pictureBoxConnected, "pictureBoxConnected");
            this.pictureBoxConnected.Name = "pictureBoxConnected";
            // 
            // pictureBoxGps
            // 
            resources.ApplyResources(this.pictureBoxGps, "pictureBoxGps");
            this.pictureBoxGps.Name = "pictureBoxGps";
            // 
            // pictureBoxGpsOff
            // 
            resources.ApplyResources(this.pictureBoxGpsOff, "pictureBoxGpsOff");
            this.pictureBoxGpsOff.Name = "pictureBoxGpsOff";
            // 
            // pictureBoxConnectedOff
            // 
            resources.ApplyResources(this.pictureBoxConnectedOff, "pictureBoxConnectedOff");
            this.pictureBoxConnectedOff.Name = "pictureBoxConnectedOff";
            // 
            // buttonInvite
            // 
            resources.ApplyResources(this.buttonInvite, "buttonInvite");
            this.buttonInvite.Name = "buttonInvite";
            this.buttonInvite.Click += new System.EventHandler(this.buttonInvite_Click);
            // 
            // pictureBoxTwitter
            // 
            resources.ApplyResources(this.pictureBoxTwitter, "pictureBoxTwitter");
            this.pictureBoxTwitter.Name = "pictureBoxTwitter";
            // 
            // checkBoxTwitter
            // 
            resources.ApplyResources(this.checkBoxTwitter, "checkBoxTwitter");
            this.checkBoxTwitter.Name = "checkBoxTwitter";
            this.checkBoxTwitter.CheckStateChanged += new System.EventHandler(this.checkBoxTwitter_CheckStateChanged);
            // 
            // pictureBoxFacebook
            // 
            resources.ApplyResources(this.pictureBoxFacebook, "pictureBoxFacebook");
            this.pictureBoxFacebook.Name = "pictureBoxFacebook";
            this.pictureBoxFacebook.Click += new System.EventHandler(this.pictureBoxFacebook_Click);
            // 
            // pictureBoxDislike
            // 
            resources.ApplyResources(this.pictureBoxDislike, "pictureBoxDislike");
            this.pictureBoxDislike.Name = "pictureBoxDislike";
            this.pictureBoxDislike.Click += new System.EventHandler(this.pictureBoxDislike_Click);
            // 
            // pictureBoxRepeat
            // 
            resources.ApplyResources(this.pictureBoxRepeat, "pictureBoxRepeat");
            this.pictureBoxRepeat.Name = "pictureBoxRepeat";
            this.pictureBoxRepeat.Click += new System.EventHandler(this.pictureBoxRepeat_Click);
            // 
            // buttonReplay
            // 
            resources.ApplyResources(this.buttonReplay, "buttonReplay");
            this.buttonReplay.Name = "buttonReplay";
            this.buttonReplay.Click += new System.EventHandler(this.pictureBoxRepeat_Click);
            // 
            // buttonDislike
            // 
            resources.ApplyResources(this.buttonDislike, "buttonDislike");
            this.buttonDislike.Name = "buttonDislike";
            this.buttonDislike.Click += new System.EventHandler(this.pictureBoxDislike_Click);
            // 
            // timerPhoto
            // 
            this.timerPhoto.Enabled = true;
            this.timerPhoto.Interval = 3000;
            this.timerPhoto.Tick += new System.EventHandler(this.timerPhoto_Tick);
            // 
            // pictureBoxPhoto
            // 
            resources.ApplyResources(this.pictureBoxPhoto, "pictureBoxPhoto");
            this.pictureBoxPhoto.Name = "pictureBoxPhoto";
            this.pictureBoxPhoto.Click += new System.EventHandler(this.pictureBoxPhoto_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(212)))));
            this.Controls.Add(this.pictureBoxPhoto);
            this.Controls.Add(this.buttonDislike);
            this.Controls.Add(this.buttonReplay);
            this.Controls.Add(this.pictureBoxFacebook);
            this.Controls.Add(this.pictureBoxRepeat);
            this.Controls.Add(this.pictureBoxDislike);
            this.Controls.Add(this.pictureBoxTwitter);
            this.Controls.Add(this.checkBoxTwitter);
            this.Controls.Add(this.buttonInvite);
            this.Controls.Add(this.pictureBoxGpsOff);
            this.Controls.Add(this.pictureBoxGps);
            this.Controls.Add(this.pictureBoxConnectedOff);
            this.Controls.Add(this.pictureBoxConnected);
            this.Controls.Add(this.checkBoxLanguageFilter);
            this.Controls.Add(this.labelRange);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.comboBoxChannel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.textBoxChannelFilter);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.labelClientsNear);
            this.Controls.Add(this.labelTotalClients);
            this.Controls.Add(this.pictureBoxTalk);
            this.Controls.Add(this.checkBoxGps);
            this.Controls.Add(this.checkBoxConnected);
            this.Controls.Add(this.pictureBoxTalkDisabled);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.webBrowser);
            this.Menu = this.mainMenu1;
            this.Name = "Form1";
            this.Click += new System.EventHandler(this.Form1_Click);
            this.Closing += new System.ComponentModel.CancelEventHandler(this.Form1_Closing);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuItem menuItemAbout;
        private System.Windows.Forms.MenuItem menuItemExit;
        private System.Windows.Forms.CheckBox checkBoxConnected;
        private System.Windows.Forms.CheckBox checkBoxGps;
        private System.Windows.Forms.Timer timerRecording;
        private System.Windows.Forms.Timer timerInfo;
        private System.Windows.Forms.PictureBox pictureBoxTalk;
        private System.Windows.Forms.PictureBox pictureBoxTalkDisabled;
        private System.Windows.Forms.Label labelTotalClients;
        private System.Windows.Forms.Label labelClientsNear;
        private System.Windows.Forms.TrackBar trackBarRadius;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxChannelFilter;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timerAd;
        private System.Windows.Forms.Timer timerMessage;
        private System.Windows.Forms.ComboBox comboBoxChannel;
        private System.Windows.Forms.ImageList imageListButtons;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.WebBrowser webBrowser;
        private System.Windows.Forms.Timer timerStartup;
        private System.Windows.Forms.Label labelRange;
        private System.Windows.Forms.CheckBox checkBoxLanguageFilter;
        private System.Windows.Forms.PictureBox pictureBoxConnected;
        private System.Windows.Forms.PictureBox pictureBoxGps;
        private System.Windows.Forms.PictureBox pictureBoxGpsOff;
        private System.Windows.Forms.PictureBox pictureBoxConnectedOff;
        private System.Windows.Forms.Button buttonInvite;
        private System.Windows.Forms.MenuItem menuItem1;
        private System.Windows.Forms.MenuItem menuItemOptions;
        private System.Windows.Forms.PictureBox pictureBoxTwitter;
        private System.Windows.Forms.CheckBox checkBoxTwitter;
        private System.Windows.Forms.PictureBox pictureBoxFacebook;
        private System.Windows.Forms.PictureBox pictureBoxDislike;
        private System.Windows.Forms.PictureBox pictureBoxRepeat;
        private System.Windows.Forms.MenuItem menuItemSendPhoto;
        private System.Windows.Forms.Button buttonReplay;
        private System.Windows.Forms.Button buttonDislike;
        private System.Windows.Forms.Timer timerPhoto;
        private System.Windows.Forms.PictureBox pictureBoxPhoto;
    }
}

