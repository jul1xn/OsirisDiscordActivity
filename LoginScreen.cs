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
        }

        private async void loginBtn_Click(object sender, EventArgs e)
        {
            string token = inputField.Text.Trim();
            if (string.IsNullOrEmpty(token)) return;

            Gebruiker gebruiker = await handler.LoginWithToken(token);
            if (gebruiker != null)
            {
                MessageBox.Show($"Login geslaagd! Klik op OK om door te gaan.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
                MainWindow mainWindow = new MainWindow(handler, gebruiker);
                mainWindow.ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Login failed. Check je token en probeer het opnieuw.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
