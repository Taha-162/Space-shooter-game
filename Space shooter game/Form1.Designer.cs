namespace Space_shooter_game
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
            this.myplayer = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.playerHealth = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.myplayer)).BeginInit();
            this.SuspendLayout();
            // 
            // myplayer
            // 
            this.myplayer.BackColor = System.Drawing.Color.Transparent;
            this.myplayer.Image = global::Space_shooter_game.Properties.Resources.playerimg;
            this.myplayer.Location = new System.Drawing.Point(427, 296);
            this.myplayer.Name = "myplayer";
            this.myplayer.Size = new System.Drawing.Size(86, 58);
            this.myplayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.myplayer.TabIndex = 0;
            this.myplayer.TabStop = false;
            this.myplayer.Click += new System.EventHandler(this.myplayer_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 50;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // playerHealth
            // 
            this.playerHealth.Location = new System.Drawing.Point(427, 389);
            this.playerHealth.Name = "playerHealth";
            this.playerHealth.Size = new System.Drawing.Size(100, 10);
            this.playerHealth.TabIndex = 1;
            this.playerHealth.Value = 100;
            this.playerHealth.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Space_shooter_game.Properties.Resources.background_with_stars;
            this.ClientSize = new System.Drawing.Size(1027, 478);
            this.Controls.Add(this.playerHealth);
            this.Controls.Add(this.myplayer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.myplayer)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox myplayer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ProgressBar playerHealth;
    }
}

