using System;
using System.Windows.Forms;
using OsirisDiscordActivity.Data;
using OsirisDiscordActivity.Forms;

namespace OsirisDiscordActivity.Scripts
{
    /// <summary>
    /// Owns the process lifetime while the app is running in the notification area.
    /// </summary>
    public sealed class BackgroundHandler : ApplicationContext
    {
        private readonly OsirisHandler osirisHandler;
        private readonly NotifyIcon trayIcon;
        private readonly ContextMenuStrip contextMenu;
        private readonly ToolStripMenuItem startupMenuItem;
        private readonly bool startInTray;

        private LoginScreen loginScreen;
        private MainWindow mainWindow;
        private bool exiting;

        public BackgroundHandler(OsirisHandler osirisHandler, bool startInTray)
        {
            this.osirisHandler = osirisHandler;
            this.startInTray = startInTray;

            contextMenu = new ContextMenuStrip();

            contextMenu.Items.Add("Start Discord", null, StartDiscord);
            contextMenu.Items.Add("Stop Discord", null, StopDiscord);
            contextMenu.Items.Add(new ToolStripSeparator());

            startupMenuItem = new ToolStripMenuItem("Starten met Windows")
            {
                Checked = StartupManager.IsEnabled,
                CheckOnClick = true
            };

            startupMenuItem.CheckedChanged += StartupMenuItem_CheckedChanged;
            contextMenu.Items.Add(startupMenuItem);

            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("Venster tonen", null, ShowWindow);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("Afsluiten", null, ExitApp);

            trayIcon = new NotifyIcon
            {
                Icon = Properties.Resources.Favicon,
                ContextMenuStrip = contextMenu,
                Text = "Osiris Discord Activity",
                Visible = true
            };

            trayIcon.DoubleClick += ShowWindow;

            loginScreen = new LoginScreen(osirisHandler, OnLoginSucceeded);
            loginScreen.FormClosed += LoginScreen_FormClosed;
            loginScreen.Show();

            if (startInTray)
            {
                loginScreen.Hide();
            }
        }

        private void StartupMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            StartupManager.SetEnabled(startupMenuItem.Checked);
        }

        private void OnLoginSucceeded(Gebruiker gebruiker)
        {
            if (exiting)
                return;

            if (loginScreen != null)
            {
                loginScreen.FormClosed -= LoginScreen_FormClosed;
                loginScreen.Close();
                loginScreen = null;
            }

            mainWindow = new MainWindow(osirisHandler, gebruiker);
            mainWindow.FormClosing += MainWindow_FormClosing;
            mainWindow.Show();

            if (startInTray)
            {
                mainWindow.Hide();
                mainWindow.StartDiscord();
            }
            else
            {
                mainWindow.Activate();
            }
        }

        private void LoginScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            loginScreen = null;

            if (!exiting && mainWindow == null)
            {
                ExitApp(this, EventArgs.Empty);
            }
        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (exiting)
                return;

            e.Cancel = true;
            mainWindow.Hide();
        }

        private void StartDiscord(object sender, EventArgs e)
        {
            mainWindow?.StartDiscord();
        }

        private void StopDiscord(object sender, EventArgs e)
        {
            mainWindow?.StopDiscord();
        }

        private void ShowWindow(object sender, EventArgs e)
        {
            if (loginScreen != null)
            {
                loginScreen.Show();
                loginScreen.Activate();
                return;
            }

            if (mainWindow != null)
            {
                if (mainWindow.WindowState == FormWindowState.Minimized)
                {
                    mainWindow.WindowState = FormWindowState.Normal;
                }

                mainWindow.Show();
                mainWindow.Activate();
            }
        }

        private void ExitApp(object sender, EventArgs e)
        {
            if (exiting)
                return;

            exiting = true;

            trayIcon.Visible = false;
            trayIcon.Dispose();
            contextMenu.Dispose();

            if (loginScreen != null)
            {
                loginScreen.Close();
                loginScreen.Dispose();
                loginScreen = null;
            }

            if (mainWindow != null)
            {
                mainWindow.FormClosing -= MainWindow_FormClosing;
                mainWindow.Close();
                mainWindow.Dispose();
                mainWindow = null;
            }

            ExitThread();
        }
    }
}