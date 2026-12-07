namespace OsirisDiscordActivity.Forms
{
    partial class MainWindow
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel profilePanel;
        private System.Windows.Forms.Panel discordPanel;
        private System.Windows.Forms.Panel lessonPanel;
        private System.Windows.Forms.Label profileHeadingLabel;
        private System.Windows.Forms.Label discordHeadingLabel;
        private System.Windows.Forms.Label lessonHeadingLabel;
        private System.Windows.Forms.Label osirisInfoLabel;
        private System.Windows.Forms.PictureBox osirisPfp;
        private System.Windows.Forms.Button discordStartBtn;
        private System.Windows.Forms.Button discordStopBtn;
        private System.Windows.Forms.Label discordStatusLabel;
        private System.Windows.Forms.Label roosterStatusLabel;
        private System.Windows.Forms.Label lesLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.profilePanel = new System.Windows.Forms.Panel();
            this.profileHeadingLabel = new System.Windows.Forms.Label();
            this.osirisPfp = new System.Windows.Forms.PictureBox();
            this.osirisInfoLabel = new System.Windows.Forms.Label();
            this.discordPanel = new System.Windows.Forms.Panel();
            this.discordHeadingLabel = new System.Windows.Forms.Label();
            this.discordStartBtn = new System.Windows.Forms.Button();
            this.discordStopBtn = new System.Windows.Forms.Button();
            this.discordStatusLabel = new System.Windows.Forms.Label();
            this.lessonPanel = new System.Windows.Forms.Panel();
            this.lessonHeadingLabel = new System.Windows.Forms.Label();
            this.roosterStatusLabel = new System.Windows.Forms.Label();
            this.lesLabel = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.profilePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.osirisPfp)).BeginInit();
            this.discordPanel.SuspendLayout();
            this.lessonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // profilePanel
            // 
            this.profilePanel.BackColor = System.Drawing.Color.White;
            this.profilePanel.Controls.Add(this.button1);
            this.profilePanel.Controls.Add(this.profileHeadingLabel);
            this.profilePanel.Controls.Add(this.osirisPfp);
            this.profilePanel.Controls.Add(this.osirisInfoLabel);
            this.profilePanel.Location = new System.Drawing.Point(24, 22);
            this.profilePanel.Name = "profilePanel";
            this.profilePanel.Size = new System.Drawing.Size(760, 132);
            this.profilePanel.TabIndex = 0;
            // 
            // profileHeadingLabel
            // 
            this.profileHeadingLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.profileHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(98)))), ((int)(((byte)(119)))));
            this.profileHeadingLabel.Location = new System.Drawing.Point(20, 12);
            this.profileHeadingLabel.Name = "profileHeadingLabel";
            this.profileHeadingLabel.Size = new System.Drawing.Size(700, 24);
            this.profileHeadingLabel.TabIndex = 0;
            this.profileHeadingLabel.Text = "OSIRIS-ACCOUNT";
            // 
            // osirisPfp
            // 
            this.osirisPfp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(253)))));
            this.osirisPfp.Location = new System.Drawing.Point(20, 43);
            this.osirisPfp.Name = "osirisPfp";
            this.osirisPfp.Size = new System.Drawing.Size(70, 70);
            this.osirisPfp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.osirisPfp.TabIndex = 1;
            this.osirisPfp.TabStop = false;
            // 
            // osirisInfoLabel
            // 
            this.osirisInfoLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.osirisInfoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.osirisInfoLabel.Location = new System.Drawing.Point(108, 48);
            this.osirisInfoLabel.Name = "osirisInfoLabel";
            this.osirisInfoLabel.Size = new System.Drawing.Size(610, 62);
            this.osirisInfoLabel.TabIndex = 2;
            this.osirisInfoLabel.Text = "Ingelogd als ...\r\nRol: ...";
            // 
            // discordPanel
            // 
            this.discordPanel.BackColor = System.Drawing.Color.White;
            this.discordPanel.Controls.Add(this.discordHeadingLabel);
            this.discordPanel.Controls.Add(this.discordStartBtn);
            this.discordPanel.Controls.Add(this.discordStopBtn);
            this.discordPanel.Controls.Add(this.discordStatusLabel);
            this.discordPanel.Location = new System.Drawing.Point(24, 170);
            this.discordPanel.Name = "discordPanel";
            this.discordPanel.Size = new System.Drawing.Size(760, 138);
            this.discordPanel.TabIndex = 1;
            // 
            // discordHeadingLabel
            // 
            this.discordHeadingLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.discordHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.discordHeadingLabel.Location = new System.Drawing.Point(20, 13);
            this.discordHeadingLabel.Name = "discordHeadingLabel";
            this.discordHeadingLabel.Size = new System.Drawing.Size(700, 29);
            this.discordHeadingLabel.TabIndex = 0;
            this.discordHeadingLabel.Text = "Discord-activiteit";
            // 
            // discordStartBtn
            // 
            this.discordStartBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(111)))), ((int)(((byte)(210)))));
            this.discordStartBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.discordStartBtn.FlatAppearance.BorderSize = 0;
            this.discordStartBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.discordStartBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.discordStartBtn.ForeColor = System.Drawing.Color.White;
            this.discordStartBtn.Location = new System.Drawing.Point(20, 56);
            this.discordStartBtn.Name = "discordStartBtn";
            this.discordStartBtn.Size = new System.Drawing.Size(166, 46);
            this.discordStartBtn.TabIndex = 1;
            this.discordStartBtn.Text = "Start Discord";
            this.discordStartBtn.UseVisualStyleBackColor = false;
            this.discordStartBtn.Click += new System.EventHandler(this.discordStartBtn_Click);
            // 
            // discordStopBtn
            // 
            this.discordStopBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(253)))));
            this.discordStopBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.discordStopBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(225)))), ((int)(((byte)(243)))));
            this.discordStopBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.discordStopBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.discordStopBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(82)))), ((int)(((byte)(136)))));
            this.discordStopBtn.Location = new System.Drawing.Point(198, 56);
            this.discordStopBtn.Name = "discordStopBtn";
            this.discordStopBtn.Size = new System.Drawing.Size(166, 46);
            this.discordStopBtn.TabIndex = 2;
            this.discordStopBtn.Text = "Stop Discord";
            this.discordStopBtn.UseVisualStyleBackColor = false;
            this.discordStopBtn.Click += new System.EventHandler(this.discordStopBtn_Click);
            // 
            // discordStatusLabel
            // 
            this.discordStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.discordStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(98)))), ((int)(((byte)(119)))));
            this.discordStatusLabel.Location = new System.Drawing.Point(390, 64);
            this.discordStatusLabel.Name = "discordStatusLabel";
            this.discordStatusLabel.Size = new System.Drawing.Size(340, 34);
            this.discordStatusLabel.TabIndex = 3;
            this.discordStatusLabel.Text = "Discord-activiteit staat uit";
            this.discordStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lessonPanel
            // 
            this.lessonPanel.BackColor = System.Drawing.Color.White;
            this.lessonPanel.Controls.Add(this.lessonHeadingLabel);
            this.lessonPanel.Controls.Add(this.roosterStatusLabel);
            this.lessonPanel.Controls.Add(this.lesLabel);
            this.lessonPanel.Location = new System.Drawing.Point(24, 324);
            this.lessonPanel.Name = "lessonPanel";
            this.lessonPanel.Size = new System.Drawing.Size(760, 292);
            this.lessonPanel.TabIndex = 2;
            // 
            // lessonHeadingLabel
            // 
            this.lessonHeadingLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lessonHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.lessonHeadingLabel.Location = new System.Drawing.Point(20, 15);
            this.lessonHeadingLabel.Name = "lessonHeadingLabel";
            this.lessonHeadingLabel.Size = new System.Drawing.Size(250, 29);
            this.lessonHeadingLabel.TabIndex = 0;
            this.lessonHeadingLabel.Text = "Je rooster";
            // 
            // roosterStatusLabel
            // 
            this.roosterStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roosterStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(98)))), ((int)(((byte)(119)))));
            this.roosterStatusLabel.Location = new System.Drawing.Point(22, 48);
            this.roosterStatusLabel.Name = "roosterStatusLabel";
            this.roosterStatusLabel.Size = new System.Drawing.Size(710, 24);
            this.roosterStatusLabel.TabIndex = 1;
            this.roosterStatusLabel.Text = "Rooster wordt geladen...";
            // 
            // lesLabel
            // 
            this.lesLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(59)))), ((int)(((byte)(79)))));
            this.lesLabel.Location = new System.Drawing.Point(22, 82);
            this.lesLabel.Name = "lesLabel";
            this.lesLabel.Size = new System.Drawing.Size(710, 192);
            this.lesLabel.TabIndex = 2;
            this.lesLabel.Text = "Je rooster wordt opgehaald...";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(111)))), ((int)(((byte)(210)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(582, 43);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(166, 46);
            this.button1.TabIndex = 4;
            this.button1.Text = "Uitloggen";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(822, 653);
            this.Controls.Add(this.lessonPanel);
            this.Controls.Add(this.discordPanel);
            this.Controls.Add(this.profilePanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = global::OsirisDiscordActivity.Properties.Resources.Favicon;
            this.MinimumSize = new System.Drawing.Size(840, 700);
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Osiris Discord Activity";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.OnFormClosed);
            this.profilePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.osirisPfp)).EndInit();
            this.discordPanel.ResumeLayout(false);
            this.lessonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
    }
}
