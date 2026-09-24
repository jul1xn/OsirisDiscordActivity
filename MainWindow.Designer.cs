namespace OsirisDiscordActivity
{
    partial class MainWindow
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.osirisInfoLabel = new System.Windows.Forms.Label();
            this.osirisPfp = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.discordStartBtn = new System.Windows.Forms.Button();
            this.discordStopBtn = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lesLabel = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.osirisPfp)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.osirisPfp);
            this.groupBox1.Controls.Add(this.osirisInfoLabel);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(396, 266);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Osiris Status";
            // 
            // osirisInfoLabel
            // 
            this.osirisInfoLabel.AutoSize = true;
            this.osirisInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.osirisInfoLabel.Location = new System.Drawing.Point(6, 18);
            this.osirisInfoLabel.Name = "osirisInfoLabel";
            this.osirisInfoLabel.Size = new System.Drawing.Size(254, 58);
            this.osirisInfoLabel.TabIndex = 0;
            this.osirisInfoLabel.Text = "Ingelogd als John Doe\r\nRol: STUDENT";
            // 
            // osirisPfp
            // 
            this.osirisPfp.Location = new System.Drawing.Point(6, 97);
            this.osirisPfp.Name = "osirisPfp";
            this.osirisPfp.Size = new System.Drawing.Size(158, 136);
            this.osirisPfp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.osirisPfp.TabIndex = 1;
            this.osirisPfp.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.discordStopBtn);
            this.groupBox2.Controls.Add(this.discordStartBtn);
            this.groupBox2.Location = new System.Drawing.Point(414, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(374, 266);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Discord Activity";
            // 
            // discordStartBtn
            // 
            this.discordStartBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.discordStartBtn.Location = new System.Drawing.Point(6, 25);
            this.discordStartBtn.Name = "discordStartBtn";
            this.discordStartBtn.Size = new System.Drawing.Size(183, 51);
            this.discordStartBtn.TabIndex = 0;
            this.discordStartBtn.Text = "Start Discord";
            this.discordStartBtn.UseVisualStyleBackColor = true;
            this.discordStartBtn.Click += new System.EventHandler(this.discordStartBtn_Click);
            // 
            // discordStopBtn
            // 
            this.discordStopBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.discordStopBtn.Location = new System.Drawing.Point(6, 82);
            this.discordStopBtn.Name = "discordStopBtn";
            this.discordStopBtn.Size = new System.Drawing.Size(183, 51);
            this.discordStopBtn.TabIndex = 1;
            this.discordStopBtn.Text = "Stop Discord";
            this.discordStopBtn.UseVisualStyleBackColor = true;
            this.discordStopBtn.Click += new System.EventHandler(this.discordStopBtn_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lesLabel);
            this.groupBox3.Location = new System.Drawing.Point(12, 284);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(776, 191);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Huidige les";
            // 
            // lesLabel
            // 
            this.lesLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lesLabel.Location = new System.Drawing.Point(3, 18);
            this.lesLabel.Name = "lesLabel";
            this.lesLabel.Size = new System.Drawing.Size(770, 170);
            this.lesLabel.TabIndex = 0;
            this.lesLabel.Text = "Je hebt nu PROJECT in T3.43\r\nDoor MRT Meerten, Griffioen\r\nVan 12:45 tot 13:45\r\nNo" +
    "titie: dit laat niks zien zonder notitie\r\nRefresht over: 3 minuten en 32 seconde" +
    "n";
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 487);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Osiris Discord Activity";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.OnFormClosed);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.osirisPfp)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label osirisInfoLabel;
        private System.Windows.Forms.PictureBox osirisPfp;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button discordStopBtn;
        private System.Windows.Forms.Button discordStartBtn;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lesLabel;
    }
}