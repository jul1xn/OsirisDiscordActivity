using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OsirisDiscordActivity.Data;

namespace OsirisDiscordActivity
{
    public partial class LoginScreen : Form
    {
        private readonly OsirisHandler handler;

        public LoginScreen(OsirisHandler handler)
        {
            InitializeComponent();
            this.handler = handler;

            TokenCheck();
        }

        private async void TokenCheck()
        {
            string token = TokenStorage.LoadToken();
            if (token != null)
            {
                label2.Visible = true;
                label1.Visible = false;
                inputField.Visible = false;
                loginBtn.Visible = false;
                try
                {
                    Gebruiker gebruiker = await handler.LoginWithToken(token);
                    LoadMain(gebruiker);
                }
                catch
                {
                    // Token is invalid or expired, do nothing and let the user log in manually
                    label1.Visible = true;
                    inputField.Visible = true;
                    loginBtn.Visible = true;
                }
            }
        }

        private async void loginBtn_Click(object sender, EventArgs e)
        {
            string token = inputField.Text.Trim();
            if (string.IsNullOrEmpty(token)) return;

            Gebruiker gebruiker = await handler.LoginWithToken(token);
            if (gebruiker != null)
            {
                // Save token
                TokenStorage.SaveToken(token);

                MessageBox.Show($"Login geslaagd! Klik op OK om door te gaan.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMain(gebruiker);
            }
            else
            {
                MessageBox.Show("Login failed. Check je token en probeer het opnieuw.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMain(Gebruiker gebruiker)
        {
            Hide();
            MainWindow mainWindow = new MainWindow(handler, gebruiker);
            mainWindow.ShowDialog();
            Close();
        }
    }
}
