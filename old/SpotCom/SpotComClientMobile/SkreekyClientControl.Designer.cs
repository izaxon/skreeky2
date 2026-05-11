namespace Skreeky
{
    partial class SkreekyClientControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.timerStartup = new System.Windows.Forms.Timer();
            this.timerInfo = new System.Windows.Forms.Timer();
            this.timerRecording = new System.Windows.Forms.Timer();
            this.SuspendLayout();
            // 
            // timerStartup
            // 
            this.timerStartup.Interval = 500;
            this.timerStartup.Tick += new System.EventHandler(this.timerStartup_Tick);
            // 
            // timerInfo
            // 
            this.timerInfo.Interval = 10000;
            this.timerInfo.Tick += new System.EventHandler(this.timerInfo_Tick);
            // 
            // timerRecording
            // 
            this.timerRecording.Interval = 5000;
            this.timerRecording.Tick += new System.EventHandler(this.timerRecording_Tick);
            // 
            // SkreekyClientControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Name = "SkreekyClientControl";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timerStartup;
        private System.Windows.Forms.Timer timerInfo;
        private System.Windows.Forms.Timer timerRecording;
    }
}
