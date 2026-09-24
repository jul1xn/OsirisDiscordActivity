using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OsirisDiscordActivity.Data
{
    public class RoosterResponse
    {
        [JsonPropertyName("items")]
        public List<Week> Weken { get; set; } = new List<Week>();

        [JsonPropertyName("hasMore")]
        public bool HeeftMeer { get; set; }

        [JsonPropertyName("limit")]
        public int Limiet { get; set; }

        [JsonPropertyName("offset")]
        public int Offset { get; set; }

        [JsonPropertyName("count")]
        public int Aantal { get; set; }
    }

    public class Week
    {
        [JsonPropertyName("jaar")]
        public int Jaar { get; set; }

        [JsonPropertyName("week")]
        public int WeekNummer { get; set; }

        [JsonPropertyName("startdatum")]
        public DateTime Startdatum { get; set; }

        [JsonPropertyName("einddatum")]
        public DateTime Einddatum { get; set; }

        [JsonPropertyName("dagen")]
        public List<Dag> Dagen { get; set; } = new List<Dag>();
    }

    public class Dag
    {
        [JsonPropertyName("datum")]
        public DateTime Datum { get; set; }

        [JsonPropertyName("rooster")]
        public List<Les> Lessen { get; set; } = new List<Les>();
    }

    public class Les
    {
        [JsonPropertyName("id_rooster")]
        public string Id { get; set; } = "";

        [JsonPropertyName("datum")]
        public DateTime Datum { get; set; }

        [JsonPropertyName("studentnummer")]
        public string Studentnummer { get; set; } = "";

        [JsonPropertyName("onderwerp")]
        public string Onderwerp { get; set; } = "";

        [JsonPropertyName("subonderwerp")]
        public string Subonderwerp { get; set; } = "";

        [JsonPropertyName("tijd_vanaf")]
        public string TijdVanaf { get; set; } = "";

        [JsonPropertyName("tijd_tm")]
        public string TijdTot { get; set; } = "";

        [JsonPropertyName("locatie")]
        public string Locatie { get; set; } = "";

        [JsonPropertyName("locatie_x")]
        public string LocatieX { get; set; } = "";

        [JsonPropertyName("locatie_y")]
        public string LocatieY { get; set; } = "";

        [JsonPropertyName("docenten")]
        public List<Docent> Docenten { get; set; } = new List<Docent>();

        [JsonPropertyName("notitie")]
        public string Notitie { get; set; } = "";

        [JsonPropertyName("locatie_adres")]
        public string LocatieAdres { get; set; } = "";

        [JsonPropertyName("stoel")]
        public string Stoel { get; set; } = "";

        [JsonPropertyName("soort_rooster")]
        public string SoortRooster { get; set; } = "";

        [JsonPropertyName("links")]
        public List<object> Links { get; set; } = new List<object>();

        [JsonPropertyName("actueel")]
        public string Actueel { get; set; } = "";
    }

    public class Docent
    {
        [JsonPropertyName("naam")]
        public string Naam { get; set; } = "";
    }
}
