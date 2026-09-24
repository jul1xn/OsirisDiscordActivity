using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DiscordRPC;
using OsirisDiscordActivity.Data;

namespace OsirisDiscordActivity
{
    public class DiscordStatus
    {
        private static readonly string APPLICATION_ID = "1550091851657252896";
        private DiscordRpcClient _discord;

        public void Start()
        {
            _discord = new DiscordRpcClient(APPLICATION_ID);
            _discord.Initialize();

            _discord.ClearPresence();
        }

        public void HuidigeLes(Les les)
        {
            string locatie = string.IsNullOrWhiteSpace(les.Locatie)
                ? ""
                : $" in {les.Locatie}";

            string docenten = les.Docenten != null && les.Docenten.Count > 0
                ? string.Join(", ", les.Docenten.Select(d => d.Naam))
                : "onbekende docent";

            string notitie = string.IsNullOrWhiteSpace(les.Notitie)
                ? ""
                : $" ({les.Notitie})";

            DateTime lesDatum = les.Datum.ToLocalTime().Date;

            TimeSpan startTijd =
                TimeSpan.ParseExact(les.TijdVanaf, @"hh\:mm", null);

            TimeSpan eindTijd =
                TimeSpan.ParseExact(les.TijdTot, @"hh\:mm", null);

            DateTime lesStartTijd = DateTime.SpecifyKind(
                lesDatum.Add(startTijd),
                DateTimeKind.Local
            );

            DateTime lesEindTijd = DateTime.SpecifyKind(
                lesDatum.Add(eindTijd),
                DateTimeKind.Local
            );

            long startUnix =
                new DateTimeOffset(lesStartTijd).ToUnixTimeSeconds();

            long endUnix =
                new DateTimeOffset(lesEindTijd).ToUnixTimeSeconds();

            System.Diagnostics.Debug.WriteLine(
                $"Start: {lesStartTijd} | Unix: {startUnix}"
            );

            System.Diagnostics.Debug.WriteLine(
                $"End: {lesEindTijd} | Unix: {endUnix}"
            );

            System.Diagnostics.Debug.WriteLine(
                $"Verschil: {endUnix - startUnix} seconden"
            );

            _discord.SetPresence(new RichPresence()
            {
                Details = $"Heeft op dit moment {les.Onderwerp}{locatie}",
                State = $"Van {docenten}{notitie}",

                Timestamps = new Timestamps()
                {
                    Start = lesStartTijd,
                    End = lesEindTijd
                },

                Assets = new Assets()
                {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            });
        }

        public void VolgendeLes(Les les)
        {
            string locatie = string.IsNullOrWhiteSpace(les.Locatie)
                ? ""
                : $" in {les.Locatie}";

            string docenten = les.Docenten != null && les.Docenten.Count > 0
                ? string.Join(", ", les.Docenten.Select(d => d.Naam))
                : "onbekende docent";

            string notitie = string.IsNullOrWhiteSpace(les.Notitie)
                ? ""
                : $" ({les.Notitie})";

            DateTime lesDatum = les.Datum.ToLocalTime().Date;

            TimeSpan startTijd =
                TimeSpan.ParseExact(les.TijdVanaf, @"hh\:mm", null);

            DateTime lesStartTijd = lesDatum.Add(startTijd);

            _discord.SetPresence(new RichPresence()
            {
                Details = "Heeft op dit moment geen les",
                State = $"Heeft straks {les.Onderwerp}{locatie} • Van {docenten}{notitie}",

                Timestamps = new Timestamps()
                {
                    End = lesStartTijd
                },

                Assets = new Assets()
                {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            });
        }

        public void GeenLes()
        {
            _discord.SetPresence(new RichPresence()
            {
                Details = "Heeft op dit moment geen les",
                State = "Heeft momenteel geen les en is vrij. Yippee!",

                Assets = new Assets()
                {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            });
        }

        public void Stop()
        {
            if (_discord != null)
            {
                _discord.ClearPresence();
            }

            _discord?.Dispose();
        }
    }
}
