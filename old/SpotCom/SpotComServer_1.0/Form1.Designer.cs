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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBoxRunning = new System.Windows.Forms.CheckBox();
            this.labelConnectionsCount = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerStat = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewClients = new System.Windows.Forms.DataGridView();
            this.clientInfoCollectionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientInfoCollectionBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataSetClients = new Skreeky.DataSetClients();
            this.dataSetClientsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataTableClientsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ipAdressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.platformDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.versionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filterDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.radiusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientInfoCollectionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientInfoCollectionBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetClientsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataTableClientsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Running";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Connections:";
            // 
            // checkBoxRunning
            // 
            this.checkBoxRunning.AutoSize = true;
            this.checkBoxRunning.Enabled = false;
            this.checkBoxRunning.Location = new System.Drawing.Point(87, 38);
            this.checkBoxRunning.Name = "checkBoxRunning";
            this.checkBoxRunning.Size = new System.Drawing.Size(15, 14);
            this.checkBoxRunning.TabIndex = 1;
            this.checkBoxRunning.UseVisualStyleBackColor = true;
            // 
            // labelConnectionsCount
            // 
            this.labelConnectionsCount.AutoSize = true;
            this.labelConnectionsCount.Location = new System.Drawing.Point(86, 64);
            this.labelConnectionsCount.Name = "labelConnectionsCount";
            this.labelConnectionsCount.Size = new System.Drawing.Size(13, 13);
            this.labelConnectionsCount.TabIndex = 0;
            this.labelConnectionsCount.Text = "0";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(489, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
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
            // timerStat
            // 
            this.timerStat.Enabled = true;
            this.timerStat.Interval = 10000;
            this.timerStat.Tick += new System.EventHandler(this.timerStat_Tick);
            // 
            // dataGridViewClients
            // 
            this.dataGridViewClients.AllowUserToAddRows = false;
            this.dataGridViewClients.AllowUserToDeleteRows = false;
            this.dataGridViewClients.AllowUserToOrderColumns = true;
            this.dataGridViewClients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewClients.AutoGenerateColumns = false;
            this.dataGridViewClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn,
            this.ipAdressDataGridViewTextBoxColumn,
            this.platformDataGridViewTextBoxColumn,
            this.versionDataGridViewTextBoxColumn,
            this.filterDataGridViewTextBoxColumn,
            this.radiusDataGridViewTextBoxColumn});
            this.dataGridViewClients.DataSource = this.dataTableClientsBindingSource;
            this.dataGridViewClients.Location = new System.Drawing.Point(13, 95);
            this.dataGridViewClients.Name = "dataGridViewClients";
            this.dataGridViewClients.ReadOnly = true;
            this.dataGridViewClients.Size = new System.Drawing.Size(464, 338);
            this.dataGridViewClients.TabIndex = 3;
            // 
            // clientInfoCollectionBindingSource
            // 
            this.clientInfoCollectionBindingSource.DataSource = typeof(Skreeky.SpotComServer.ClientInfoCollection);
            // 
            // clientInfoCollectionBindingSource1
            // 
            this.clientInfoCollectionBindingSource1.DataSource = typeof(Skreeky.SpotComServer.ClientInfoCollection);
            // 
            // dataSetClients
            // 
            this.dataSetClients.DataSetName = "DataSetClients";
            this.dataSetClients.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataSetClientsBindingSource
            // 
            this.dataSetClientsBindingSource.DataSource = this.dataSetClients;
            this.dataSetClientsBindingSource.Position = 0;
            // 
            // dataTableClientsBindingSource
            // 
            this.dataTableClientsBindingSource.DataMember = "DataTableClients";
            this.dataTableClientsBindingSource.DataSource = this.dataSetClientsBindingSource;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ipAdressDataGridViewTextBoxColumn
            // 
            this.ipAdressDataGridViewTextBoxColumn.DataPropertyName = "IpAdress";
            this.ipAdressDataGridViewTextBoxColumn.HeaderText = "IpAdress";
            this.ipAdressDataGridViewTextBoxColumn.Name = "ipAdressDataGridViewTextBoxColumn";
            this.ipAdressDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // platformDataGridViewTextBoxColumn
            // 
            this.platformDataGridViewTextBoxColumn.DataPropertyName = "Platform";
            this.platformDataGridViewTextBoxColumn.HeaderText = "Platform";
            this.platformDataGridViewTextBoxColumn.Name = "platformDataGridViewTextBoxColumn";
            this.platformDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // versionDataGridViewTextBoxColumn
            // 
            this.versionDataGridViewTextBoxColumn.DataPropertyName = "Version";
            this.versionDataGridViewTextBoxColumn.HeaderText = "Version";
            this.versionDataGridViewTextBoxColumn.Name = "versionDataGridViewTextBoxColumn";
            this.versionDataGridViewTextBoxColumn.ReadOnly = true;
            this.versionDataGridViewTextBoxColumn.Width = 55;
            // 
            // filterDataGridViewTextBoxColumn
            // 
            this.filterDataGridViewTextBoxColumn.DataPropertyName = "Filter";
            this.filterDataGridViewTextBoxColumn.HeaderText = "Filter";
            this.filterDataGridViewTextBoxColumn.Name = "filterDataGridViewTextBoxColumn";
            this.filterDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // radiusDataGridViewTextBoxColumn
            // 
            this.radiusDataGridViewTextBoxColumn.DataPropertyName = "Radius";
            this.radiusDataGridViewTextBoxColumn.HeaderText = "Radius";
            this.radiusDataGridViewTextBoxColumn.Name = "radiusDataGridViewTextBoxColumn";
            this.radiusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 445);
            this.Controls.Add(this.dataGridViewClients);
            this.Controls.Add(this.checkBoxRunning);
            this.Controls.Add(this.labelConnectionsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Skreeky Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientInfoCollectionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientInfoCollectionBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetClientsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataTableClientsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox checkBoxRunning;
        private System.Windows.Forms.Label labelConnectionsCount;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.Timer timerStat;
        private System.Windows.Forms.DataGridView dataGridViewClients;
        private System.Windows.Forms.BindingSource clientInfoCollectionBindingSource;
        private System.Windows.Forms.BindingSource clientInfoCollectionBindingSource1;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ipAdressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn platformDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn versionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn filterDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn radiusDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource dataTableClientsBindingSource;
        private System.Windows.Forms.BindingSource dataSetClientsBindingSource;
        private DataSetClients dataSetClients;
    }
}

