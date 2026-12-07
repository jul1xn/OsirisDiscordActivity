using System;
using System.Windows.Forms;
using OsirisDiscordActivity.Scripts;

namespace OsirisDiscordActivity
{
    internal static class Program
    {
        public static OsirisHandler handler = new OsirisHandler();

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool startInTray = false;

            foreach (string argument in args)
            {
                if (string.Equals(argument, "--startup", StringComparison.OrdinalIgnoreCase))
                {
                    startInTray = true;
                    break;
                }
            }

            Application.Run(new BackgroundHandler(handler, startInTray));
        }
    }
}