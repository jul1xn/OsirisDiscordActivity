using System;
using System.Linq;
using DiscordRPC;
using OsirisDiscordActivity.Data;

namespace OsirisDiscordActivity.Scripts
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

        private DateTime TimeStringToDateTime(string time)
        {
            DateTime localTime = DateTime.Today + TimeSpan.Parse(time);
            DateTime utcTime = localTime.ToUniversalTime();

            return utcTime;
        }

        public void HuidigeLes(Les les)
        {
            string locatie = string.IsNullOrWhiteSpace(les.Locatie) ? "" : $" in {les.Locatie}";
            string docenten = les.Docenten != null && les.Docenten.Count > 0 ? string.Join(", ", les.Docenten.Select(d => d.Naam)) : "onbekende docent";
            string notitie = string.IsNullOrWhiteSpace(les.Notitie) ? "" : $" ({les.Notitie})";

            DateTime endTime = TimeStringToDateTime(les.TijdTot);

            RichPresence presence = new RichPresence()
            {
                Details = $"Heeft op dit moment {les.Onderwerp}{locatie}",
                State = $"Van {docenten}{notitie}",
                Timestamps = new Timestamps() {
                    End = endTime
                },
                Assets = new Assets() {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            };
            _discord.SetPresence(presence);
        }

        public void VolgendeLes(Les les)
        {
            string locatie = string.IsNullOrWhiteSpace(les.Locatie) ? "" : les.Locatie;
            string docenten = les.Docenten != null && les.Docenten.Count > 0 ? string.Join(", ", les.Docenten.Select(d => d.Naam)): "onbekende docent";
            string notitie = string.IsNullOrWhiteSpace(les.Notitie) ? "" : $" ({les.Notitie})";

            DateTime endTime = TimeStringToDateTime(les.TijdVanaf);

            RichPresence presence = new RichPresence()
            {
                Details = "Heeft op dit moment geen les",
                State = $"Heeft straks {les.Onderwerp} in {locatie} van {docenten}{notitie}",
                Timestamps = new Timestamps() {
                    End = endTime
                },
                Assets = new Assets() {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            };
            
            _discord.SetPresence(presence);
        }

        public void GeenLes()
        {
            _discord.SetPresence(new RichPresence()
            {
                Details = "Heeft op dit moment geen les",
                State = "Heeft momenteel geen les en is vrij!",
                Assets = new Assets()
                {
                    LargeImageKey = "technova",
                    LargeImageText = "Osiris Discord Activity"
                }
            });
        }

        public void Stop()
        {
            try
            {
                if (_discord != null)
                {
                    _discord.ClearPresence();
                }
            }
            catch { }
            finally
            {
                _discord?.Dispose();
            }
        }
    }
}