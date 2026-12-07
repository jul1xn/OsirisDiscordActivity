using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OsirisDiscordActivity.Data;
using OsirisDiscordActivity.Scripts;

namespace OsirisDiscordActivity.Forms
{
    public partial class MainWindow : Form
    {
        private readonly OsirisHandler handler;
        private readonly Gebruiker gebruiker;
        private readonly DiscordStatus discord;

        private bool discordEnabled;
        private bool loadingRooster;
        private bool discordOperationInProgress;

        private Les currentLes;
        private RoosterResponse rooster;

        private readonly Timer refreshTimer;
        private DateTime nextRefresh;

        public MainWindow(OsirisHandler handler, Gebruiker gebruiker)
        {
            InitializeComponent();

            this.handler = handler;
            this.gebruiker = gebruiker;
            this.discord = new DiscordStatus();

            discordEnabled = false;

            // Timer die iedere seconde de countdown update
            refreshTimer = new Timer
            {
                Interval = 1000
            };

            refreshTimer.Tick += RefreshTimer_Tick;

            InitializeOsirisUI();
            UpdateDiscordBtns();

            lesLabel.Text = "Laden...";

            roosterStatusLabel.Text = "Rooster laden...";

            // Rooster ophalen; de timer blijft daarna ook werken wanneer het venster verborgen is.
            _ = GetRooster();

            // Timer starten
            refreshTimer.Start();
        }

        private async Task GetRooster()
        {
            if (loadingRooster)
                return;

            loadingRooster = true;
            roosterStatusLabel.Text = "Rooster laden...";
            UpdateDiscordBtns();

            try
            {
                rooster = await handler.GetRooster();

                if (rooster == null)
                {
                    currentLes = null;
                    nextRefresh = DateTime.Now.AddMinutes(5);
                    lesLabel.Text = "Het rooster kon niet worden geladen.\nControleer je verbinding en probeer het straks opnieuw.";
                    roosterStatusLabel.Text = "Laden mislukt · nieuwe poging over 5 minuten";
                    return;
                }

                UpdateLes();
                roosterStatusLabel.Text = $"Rooster bijgewerkt om {DateTime.Now.ToString("HH:mm")}";
            }
            catch (Exception ex)
            {
                currentLes = null;
                nextRefresh = DateTime.Now.AddMinutes(5);
                lesLabel.Text = "Het rooster kon niet worden geladen.\nControleer je verbinding en probeer het straks opnieuw.";
                roosterStatusLabel.Text = $"Laden mislukt: {ex.Message}";
            }
            finally
            {
                loadingRooster = false;
                UpdateDiscordBtns();
            }
        }

        private void UpdateLes()
        {
            if (rooster == null)
            {
                lesLabel.Text = "Rooster wordt geladen...";
                return;
            }

            currentLes = GetCurrentLes(rooster);

            if (currentLes == null)
            {
                // Er is op dit moment geen les.
                // We proberen de eerstvolgende les te vinden.
                Les volgendeLes = GetNextLes(rooster);

                if (volgendeLes != null)
                {
                    nextRefresh = GetLesStartDateTime(volgendeLes);

                    TimeSpan resterend = nextRefresh - DateTime.Now;

                    if (resterend < TimeSpan.Zero)
                    {
                        resterend = TimeSpan.Zero;
                    }

                    lesLabel.Text =
                        "Je hebt nu geen les.\n" +
                        $"Volgende les: {volgendeLes.Onderwerp}\n" +
                        $"{(string.IsNullOrWhiteSpace(volgendeLes.Locatie) ? "" : $"Locatie: {volgendeLes.Locatie}\n")}" +
                        $"Van {volgendeLes.TijdVanaf} tot {volgendeLes.TijdTot}\n" +
                        $"Rooster wordt ververst over: {FormatTimeRemaining(resterend)}";
                }
                else
                {
                    // Geen volgende les gevonden
                    nextRefresh = DateTime.Now.AddMinutes(5);

                    lesLabel.Text =
                        "Je hebt nu geen les.\n" +
                        $"Rooster wordt ververst over: {FormatTimeRemaining(nextRefresh - DateTime.Now)}";
                }

                return;
            }

            // De huidige les bestaat.
            // De volgende refresh is wanneer deze les afgelopen is.
            CalculateNextRefreshDateTime();

            TimeSpan tijdTotRefresh = nextRefresh - DateTime.Now;

            if (tijdTotRefresh < TimeSpan.Zero)
            {
                tijdTotRefresh = TimeSpan.Zero;
            }

            UpdateRefreshText(tijdTotRefresh);
        }

        private void UpdateRefreshText(TimeSpan resterend)
        {
            if (currentLes == null)
            {
                return;
            }

            string docenten = "";

            if (currentLes.Docenten != null && currentLes.Docenten.Count > 0)
            {
                docenten =
                    $"Door {string.Join(", ", currentLes.Docenten.Select(d => d.Naam))}\n";
            }

            string locatie = "";

            if (!string.IsNullOrWhiteSpace(currentLes.Locatie))
            {
                locatie = $" in {currentLes.Locatie}";
            }

            string notitie = "";

            if (!string.IsNullOrWhiteSpace(currentLes.Notitie))
            {
                notitie = $"Notitie: {currentLes.Notitie}\n";
            }

            string tekst = FormatTimeRemaining(resterend);

            lesLabel.Text =
                $"Je hebt nu {currentLes.Onderwerp}{locatie}\n" +
                docenten +
                $"Van {currentLes.TijdVanaf} tot {currentLes.TijdTot}\n" +
                notitie +
                $"Refresht over: {tekst}";
        }

        private string FormatTimeRemaining(TimeSpan resterend)
        {
            if (resterend < TimeSpan.Zero)
            {
                resterend = TimeSpan.Zero;
            }

            if (resterend.TotalHours >= 1)
            {
                return $"{(int)resterend.TotalHours} uur " +
                       $"{resterend.Minutes} minuten " +
                       $"{resterend.Seconds} seconden";
            }

            if (resterend.TotalMinutes >= 1)
            {
                return $"{resterend.Minutes} minuten " +
                       $"{resterend.Seconds} seconden";
            }

            return $"{resterend.Seconds} seconden";
        }

        private async void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (loadingRooster)
                return;

            TimeSpan resterend = nextRefresh - DateTime.Now;

            if (resterend <= TimeSpan.Zero)
            {
                await GetRooster();
                return;
            }

            // Alleen de countdown aanpassen.
            if (currentLes != null)
            {
                UpdateRefreshText(resterend);
                if (discordEnabled)
                {
                    discord.HuidigeLes(currentLes);
                }
            }
            else if (rooster != null)
            {
                // Wanneer er geen huidige les is,
                // moeten we ook de countdown blijven updaten.
                Les volgendeLes = GetNextLes(rooster);

                if (volgendeLes != null)
                {
                    if (discordEnabled)
                    {
                        discord.VolgendeLes(volgendeLes);
                    }
                    lesLabel.Text =
                        "Je hebt nu geen les.\n" +
                        $"Volgende les: {volgendeLes.Onderwerp}\n" +
                        $"{(string.IsNullOrWhiteSpace(volgendeLes.Locatie) ? "" : $"Locatie: {volgendeLes.Locatie}\n")}" +
                        $"Van {volgendeLes.TijdVanaf} tot {volgendeLes.TijdTot}\n" +
                        $"Rooster wordt ververst over: {FormatTimeRemaining(resterend)}";
                }
                else
                {
                    if (discordEnabled)
                    {
                        discord.GeenLes();
                    }
                    lesLabel.Text =
                        "Je hebt nu geen les.\n" +
                        $"Rooster wordt ververst over: {FormatTimeRemaining(resterend)}";
                }
            }
        }

        private void CalculateNextRefreshDateTime()
        {
            if (currentLes == null)
            {
                nextRefresh = DateTime.Now.AddMinutes(5);
                return;
            }

            nextRefresh = GetLesEndDateTime(currentLes);
        }

        private Les GetCurrentLes(RoosterResponse rooster)
        {
            DateTime now = DateTime.Now;

            foreach (var week in rooster.Weken)
            {
                foreach (var dag in week.Dagen)
                {
                    // De datum uit de API bevat een UTC-tijd.
                    // ToLocalTime() zet deze om naar de lokale datum.
                    DateTime lokaleDatum = dag.Datum.ToLocalTime().Date;

                    foreach (var les in dag.Lessen)
                    {
                        if (!TimeSpan.TryParse(les.TijdVanaf, out TimeSpan startTijd))
                        {
                            continue;
                        }

                        if (!TimeSpan.TryParse(les.TijdTot, out TimeSpan eindTijd))
                        {
                            continue;
                        }

                        DateTime start = lokaleDatum.Add(startTijd);
                        DateTime end = lokaleDatum.Add(eindTijd);

                        if (now >= start && now <= end)
                        {
                            return les;
                        }
                    }
                }
            }

            return null;
        }

        private Les GetNextLes(RoosterResponse rooster)
        {
            DateTime now = DateTime.Now;

            return rooster.Weken
                .SelectMany(w => w.Dagen)
                .SelectMany(d => d.Lessen)
                .Where(les =>
                {
                    try
                    {
                        return GetLesStartDateTime(les) > now;
                    }
                    catch
                    {
                        return false;
                    }
                })
                .OrderBy(GetLesStartDateTime)
                .FirstOrDefault();
        }

        private DateTime GetLesStartDateTime(Les les)
        {
            TimeSpan startTijd = TimeSpan.Parse(les.TijdVanaf);

            // Les.Datum bevat een UTC datum.
            DateTime lokaleDatum = les.Datum.ToLocalTime().Date;

            return lokaleDatum.Add(startTijd);
        }

        private DateTime GetLesEndDateTime(Les les)
        {
            TimeSpan eindTijd = TimeSpan.Parse(les.TijdTot);

            // Les.Datum bevat een UTC datum.
            DateTime lokaleDatum = les.Datum.ToLocalTime().Date;

            return lokaleDatum.Add(eindTijd);
        }

        public void InitializeOsirisUI()
        {
            osirisInfoLabel.Text =
                $"Ingelogd als {gebruiker.Roepnaam} {gebruiker.Achternaam}\n" +
                $"Rol: {gebruiker.Rol}";

            string base64 = gebruiker.Pasfoto;

            if (string.IsNullOrWhiteSpace(base64))
            {
                return;
            }

            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    osirisPfp.Image = Image.FromStream(ms);
                }
            }
            catch
            {
                // Ongeldige of ontbrekende afbeelding.
                osirisPfp.Image = null;
            }
        }

        private void UpdateDiscordBtns()
        {
            bool canChangeState = !discordOperationInProgress && !loadingRooster;
            discordStartBtn.Enabled = canChangeState && !discordEnabled;
            discordStopBtn.Enabled = canChangeState && discordEnabled;
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();

            discord.Stop();
        }

        private void discordStartBtn_Click(object sender, EventArgs e)
        {
            StartDiscord();
        }

        public void StartDiscord()
        {
            if (discordEnabled || discordOperationInProgress)
                return;

            discordOperationInProgress = true;
            discordStatusLabel.Text = "Discord verbinden...";
            UpdateDiscordBtns();
            try
            {
                discord.Start();
                discordEnabled = true;
                discordStatusLabel.Text = "Discord-activiteit staat aan";
                UpdateLes();
            }
            catch (Exception ex)
            {
                discordStatusLabel.Text = $"Discord starten mislukt: {ex.Message}";
            }
            finally
            {
                discordOperationInProgress = false;
                UpdateDiscordBtns();
            }
        }

        private void discordStopBtn_Click(object sender, EventArgs e)
        {
            StopDiscord();
        }

        public void StopDiscord()
        {
            if (!discordEnabled || discordOperationInProgress)
                return;

            discordOperationInProgress = true;
            discordStatusLabel.Text = "Discord-activiteit stoppen...";
            UpdateDiscordBtns();
            try
            {
                discord.Stop();
                discordEnabled = false;
                discordStatusLabel.Text = "Discord-activiteit staat uit";
            }
            catch (Exception ex)
            {
                discordStatusLabel.Text = $"Discord stoppen mislukt: {ex.Message}";
            }
            finally
            {
                discordOperationInProgress = false;
                UpdateDiscordBtns();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TokenStorage.DeleteToken();
            SchoolStorage.DeleteSchool();
            Application.Restart();
        }
    }
}
