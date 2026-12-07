namespace OsirisDiscordActivity.Forms
{
    partial class LoginScreen
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label tokenCaptionLabel;
        private System.Windows.Forms.TextBox inputField;
        private System.Windows.Forms.Button loginBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button helpBtn;
        private System.Windows.Forms.Label schoolCaptionLabel;
        private System.Windows.Forms.TextBox schoolField;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cardPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.tokenCaptionLabel = new System.Windows.Forms.Label();
            this.inputField = new System.Windows.Forms.TextBox();
            this.loginBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.helpBtn = new System.Windows.Forms.Button();
            this.schoolCaptionLabel = new System.Windows.Forms.Label();
            this.schoolField = new System.Windows.Forms.TextBox();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // cardPanel
            //
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.Controls.Add(this.label1);
            this.cardPanel.Controls.Add(this.subtitleLabel);
            this.cardPanel.Controls.Add(this.tokenCaptionLabel);
            this.cardPanel.Controls.Add(this.inputField);
            this.cardPanel.Controls.Add(this.loginBtn);
            this.cardPanel.Controls.Add(this.helpBtn);
            this.cardPanel.Controls.Add(this.label2);
            this.cardPanel.Controls.Add(this.schoolCaptionLabel);
            this.cardPanel.Controls.Add(this.schoolField);
            this.cardPanel.Location = new System.Drawing.Point(30, 30);
            this.cardPanel.Name = "cardPanel";
            this.tokenCaptionLabel.Location = new System.Drawing.Point(35, 197);
            this.inputField.Location = new System.Drawing.Point(35, 225);

            this.loginBtn.Location = new System.Drawing.Point(35, 270);
            this.helpBtn.Location = new System.Drawing.Point(227, 270);
            this.label2.Location = new System.Drawing.Point(35, 326);

            this.cardPanel.Size = new System.Drawing.Size(644, 374);
            this.ClientSize = new System.Drawing.Size(704, 434);
            this.MaximumSize = new System.Drawing.Size(720, 482);
            this.MinimumSize = new System.Drawing.Size(720, 482);
            this.cardPanel.TabIndex = 0;
            this.schoolCaptionLabel.Font =
    new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.schoolCaptionLabel.ForeColor =
                System.Drawing.Color.FromArgb(47, 59, 79);
            this.schoolCaptionLabel.Location = new System.Drawing.Point(35, 125);
            this.schoolCaptionLabel.Name = "schoolCaptionLabel";
            this.schoolCaptionLabel.Size = new System.Drawing.Size(570, 24);
            this.schoolCaptionLabel.TabIndex = 7;
            this.schoolCaptionLabel.Text = "School-subdomein";

            this.schoolField.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.schoolField.Font =
                new System.Drawing.Font("Segoe UI", 11F);
            this.schoolField.Location = new System.Drawing.Point(35, 153);
            this.schoolField.Name = "schoolField";
            this.schoolField.Size = new System.Drawing.Size(570, 32);
            this.schoolField.TabIndex = 8;
            this.schoolField.WordWrap = false;
            //
            // label1
            //
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(28, 39, 58);
            this.label1.Location = new System.Drawing.Point(32, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(576, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welkom bij Osiris Discord Activity";
            //
            // subtitleLabel
            //
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(85, 98, 119);
            this.subtitleLabel.Location = new System.Drawing.Point(35, 75);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(570, 42);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text =
     "Vul eerst je school-subdomein en daarna je persoonlijke Osiris-token in.";
            //
            // tokenCaptionLabel
            //
            this.tokenCaptionLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.tokenCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(47, 59, 79);
            this.tokenCaptionLabel.Name = "tokenCaptionLabel";
            this.tokenCaptionLabel.Size = new System.Drawing.Size(570, 24);
            this.tokenCaptionLabel.TabIndex = 2;
            this.tokenCaptionLabel.Text = "Osiris-token";
            //
            // inputField
            //
            this.inputField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputField.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inputField.Name = "inputField";
            this.inputField.Size = new System.Drawing.Size(570, 32);
            this.inputField.TabIndex = 3;
            this.inputField.WordWrap = false;
            //
            // loginBtn
            //
            this.loginBtn.BackColor = System.Drawing.Color.FromArgb(63, 111, 210);
            this.loginBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginBtn.FlatAppearance.BorderSize = 0;
            this.loginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.loginBtn.ForeColor = System.Drawing.Color.White;
            this.loginBtn.Name = "loginBtn";
            this.loginBtn.Size = new System.Drawing.Size(180, 44);
            this.loginBtn.TabIndex = 4;
            this.loginBtn.Text = "Inloggen";
            this.loginBtn.UseVisualStyleBackColor = false;
            this.loginBtn.Click += new System.EventHandler(this.loginBtn_Click);
            //
            // helpBtn
            //
            this.helpBtn.BackColor = System.Drawing.Color.FromArgb(239, 244, 253);
            this.helpBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.helpBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(215, 225, 243);
            this.helpBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.helpBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.helpBtn.ForeColor = System.Drawing.Color.FromArgb(52, 82, 136);
            this.helpBtn.Name = "helpBtn";
            this.helpBtn.Size = new System.Drawing.Size(176, 44);
            this.helpBtn.TabIndex = 5;
            this.helpBtn.Text = "Token uitleg";
            this.helpBtn.UseVisualStyleBackColor = false;
            this.helpBtn.Click += new System.EventHandler(this.helpBtn_Click);
            //
            // label2
            //
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(52, 82, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(570, 30);
            this.label2.TabIndex = 6;
            this.label2.Text = "";
            this.label2.Visible = false;
            //
            // LoginScreen
            //
            this.AcceptButton = this.loginBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 251);
            this.ClientSize = new System.Drawing.Size(704, 382);
            this.Controls.Add(this.cardPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = global::OsirisDiscordActivity.Properties.Resources.Favicon;
            this.MaximumSize = new System.Drawing.Size(720, 430);
            this.MinimumSize = new System.Drawing.Size(720, 430);
            this.Name = "LoginScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Osiris Discord Activity";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
