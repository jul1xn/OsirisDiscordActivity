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
using OsirisDiscordActivity.Scripts;

namespace OsirisDiscordActivity.Forms
{
    public partial class LoginScreen : Form
    {
        private OsirisTokenHelp help;
        private readonly OsirisHandler handler;
        private readonly Action<Gebruiker> onLoginSucceeded;
        private bool isBusy;

        public LoginScreen(OsirisHandler handler, Action<Gebruiker> onLoginSucceeded)
        {
            InitializeComponent();
            this.handler = handler;
            this.onLoginSucceeded = onLoginSucceeded;
            this.help = new OsirisTokenHelp();

            Shown += LoginScreen_Shown;
        }

        private async void LoginScreen_Shown(object sender, EventArgs e)
        {
            string token = TokenStorage.LoadToken();
            if (string.IsNullOrWhiteSpace(token))
                return;

            inputField.Visible = false;
            loginBtn.Visible = false;
            helpBtn.Visible = false;
            SetBusy(true, "Opgeslagen token controleren...");

            try
            {
                Gebruiker gebruiker = await handler.LoginWithToken(token);
                if (gebruiker != null)
                {
                    LoadMain(gebruiker);
                    return;
                }

                ShowLoginFields("Je opgeslagen token werkt niet meer. Voer een nieuwe token in.");
            }
            catch (Exception ex)
            {
                ShowLoginFields($"Inloggen is niet gelukt: {ex.Message}");
            }
        }

        private async void loginBtn_Click(object sender, EventArgs e)
        {
            if (isBusy)
                return;

            string schoolSubdomain = schoolField.Text.Trim();
            string token = inputField.Text.Trim();

            if (string.IsNullOrWhiteSpace(schoolSubdomain))
            {
                SetBusy(false, "Vul eerst het school-subdomein in.");
                schoolField.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                SetBusy(false, "Vul eerst je Osiris-token in.");
                inputField.Focus();
                return;
            }

            SetBusy(true, "Gegevens controleren...");

            try
            {
                handler.SetSchoolSubdomain(schoolSubdomain);

                Gebruiker gebruiker = await handler.LoginWithToken(token);

                if (gebruiker != null)
                {
                    SchoolStorage.SaveSchool(schoolSubdomain);
                    TokenStorage.SaveToken(token);
                    LoadMain(gebruiker);
                }
                else
                {
                    SetBusy(false, "De combinatie van school-subdomein en token is niet geldig.");
                    inputField.Focus();
                }
            }
            catch (Exception ex)
            {
                SetBusy(false, ex.Message);
                schoolField.Focus();
            }
        }

        private void LoadMain(Gebruiker gebruiker)
        {
            onLoginSucceeded?.Invoke(gebruiker);
        }

        private void ShowLoginFields(string status = null)
        {
            label1.Visible = true;
            schoolCaptionLabel.Visible = true;
            schoolField.Visible = true;
            tokenCaptionLabel.Visible = true;
            inputField.Visible = true;
            loginBtn.Visible = true;
            helpBtn.Visible = true;

            SetBusy(false, status);
        }

        private void SetBusy(bool busy, string status)
        {
            isBusy = busy;

            schoolField.Enabled = !busy;
            inputField.Enabled = !busy;
            loginBtn.Enabled = !busy;
            helpBtn.Enabled = !busy;

            loginBtn.Text = busy ? "Even wachten..." : "Inloggen";
            label2.Text = status ?? string.Empty;
            label2.Visible = !string.IsNullOrWhiteSpace(status);
        }

        private void helpBtn_Click(object sender, EventArgs e)
        {
            if (help == null || help.IsDisposed)
            {
                help = new OsirisTokenHelp();
            }
            help.ShowDialog(this);
        }
    }
}
