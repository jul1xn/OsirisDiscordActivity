using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OsirisDiscordActivity.Data
{
    public class Gebruiker
    {
        [JsonPropertyName("studentnummer")]
        public string Studentnummer { get; set; } = "";

        [JsonPropertyName("achternaam")]
        public string Achternaam { get; set; } = "";

        [JsonPropertyName("voorvoegsels")]
        public string Voorvoegsels { get; set; } = "";

        [JsonPropertyName("roepnaam")]
        public string Roepnaam { get; set; } = "";

        [JsonPropertyName("geslacht")]
        public string Geslacht { get; set; } = "";

        [JsonPropertyName("voorletters")]
        public string Voorletters { get; set; } = "";

        [JsonPropertyName("initiaal")]
        public string Initiaal { get; set; } = "";

        [JsonPropertyName("leeftijd")]
        public int Leeftijd { get; set; }

        [JsonPropertyName("toegang_applicatie")]
        public string ToegangApplicatie { get; set; } = "";

        [JsonPropertyName("toegang_applicatie_melding")]
        public string ToegangApplicatieMelding { get; set; } = "";

        [JsonPropertyName("e_mailadres")]
        public string EMailadres { get; set; } = "";

        [JsonPropertyName("taal")]
        public string Taal { get; set; } = "";

        [JsonPropertyName("account_bevestigd_op")]
        public DateTime? AccountBevestigdOp { get; set; }

        [JsonPropertyName("datum_laatste_login")]
        public DateTime? DatumLaatsteLogin { get; set; }

        [JsonPropertyName("pasfoto")]
        public string Pasfoto { get; set; } = "";

        [JsonPropertyName("rol")]
        public string Rol { get; set; } = "";

        [JsonPropertyName("mogelijk_oude_gegevens")]
        public string MogelijkOudeGegevens { get; set; } = "";

        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
