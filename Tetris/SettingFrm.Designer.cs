namespace Tetris
{
    partial class SettingFrm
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
            this.btnOK = new System.Windows.Forms.Button();
            this.chkMusic = new System.Windows.Forms.CheckBox();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.chkSFX = new System.Windows.Forms.CheckBox();
            this.trackVolumeSFX = new System.Windows.Forms.TrackBar();
            this.chkAutoLevel = new System.Windows.Forms.CheckBox();
            this.numStartingLevel = new System.Windows.Forms.NumericUpDown();
            this.labelStartingLevel = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolumeSFX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartingLevel)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(443, 226);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "Apply";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // chkMusic
            // 
            this.chkMusic.AutoSize = true;
            this.chkMusic.Location = new System.Drawing.Point(26, 20);
            this.chkMusic.Name = "chkMusic";
            this.chkMusic.Size = new System.Drawing.Size(88, 20);
            this.chkMusic.TabIndex = 2;
            this.chkMusic.Text = "Phát nhạc";
            this.chkMusic.UseVisualStyleBackColor = true;
            this.chkMusic.CheckedChanged += new System.EventHandler(this.chkMusic_CheckedChanged);
            // 
            // trackVolume
            // 
            this.trackVolume.Location = new System.Drawing.Point(17, 46);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(199, 56);
            this.trackVolume.TabIndex = 3;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // 
            // chkSFX
            // 
            this.chkSFX.AutoSize = true;
            this.chkSFX.Location = new System.Drawing.Point(26, 108);
            this.chkSFX.Name = "chkSFX";
            this.chkSFX.Size = new System.Drawing.Size(54, 20);
            this.chkSFX.TabIndex = 2;
            this.chkSFX.Text = "SFX";
            this.chkSFX.UseVisualStyleBackColor = true;
            this.chkSFX.CheckedChanged += new System.EventHandler(this.chkSFX_CheckedChanged);
            // 
            // trackVolumeSFX
            // 
            this.trackVolumeSFX.Location = new System.Drawing.Point(17, 134);
            this.trackVolumeSFX.Maximum = 100;
            this.trackVolumeSFX.Name = "trackVolumeSFX";
            this.trackVolumeSFX.Size = new System.Drawing.Size(199, 56);
            this.trackVolumeSFX.TabIndex = 3;
            this.trackVolumeSFX.Scroll += new System.EventHandler(this.trackVolumeSFX_Scroll);
            // 
            // chkAutoLevel
            // 
            this.chkAutoLevel.AutoSize = true;
            this.chkAutoLevel.Location = new System.Drawing.Point(282, 20);
            this.chkAutoLevel.Name = "chkAutoLevel";
            this.chkAutoLevel.Size = new System.Drawing.Size(144, 20);
            this.chkAutoLevel.TabIndex = 4;
            this.chkAutoLevel.Text = "Tự động tăng Level";
            this.chkAutoLevel.UseVisualStyleBackColor = true;
            this.chkAutoLevel.CheckedChanged += new System.EventHandler(this.chkAutoLevel_CheckedChanged);
            // 
            // numStartingLevel
            // 
            this.numStartingLevel.Location = new System.Drawing.Point(413, 69);
            this.numStartingLevel.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numStartingLevel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numStartingLevel.Name = "numStartingLevel";
            this.numStartingLevel.Size = new System.Drawing.Size(120, 22);
            this.numStartingLevel.TabIndex = 5;
            this.numStartingLevel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numStartingLevel.ValueChanged += new System.EventHandler(this.numStartingLevel_ValueChanged);
            // 
            // labelStartingLevel
            // 
            this.labelStartingLevel.AutoSize = true;
            this.labelStartingLevel.Location = new System.Drawing.Point(282, 71);
            this.labelStartingLevel.Name = "labelStartingLevel";
            this.labelStartingLevel.Size = new System.Drawing.Size(97, 16);
            this.labelStartingLevel.TabIndex = 6;
            this.labelStartingLevel.Text = "Level khởi đầu:";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Location = new System.Drawing.Point(56, 226);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // SettingFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 280);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.labelStartingLevel);
            this.Controls.Add(this.numStartingLevel);
            this.Controls.Add(this.chkAutoLevel);
            this.Controls.Add(this.trackVolumeSFX);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.chkSFX);
            this.Controls.Add(this.chkMusic);
            this.Controls.Add(this.btnOK);
            this.Name = "SettingFrm";
            this.Text = "SettingFrm";
            this.Load += new System.EventHandler(this.SettingFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolumeSFX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartingLevel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.CheckBox chkMusic;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.CheckBox chkSFX;
        private System.Windows.Forms.TrackBar trackVolumeSFX;
        private System.Windows.Forms.CheckBox chkAutoLevel;
        private System.Windows.Forms.NumericUpDown numStartingLevel;
        private System.Windows.Forms.Label labelStartingLevel;
        private System.Windows.Forms.Button btnExit;
    }
}