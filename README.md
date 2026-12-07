# Osiris Discord Activity

Osiris Discord Activity toont je actuele Osiris-rooster als Discord Rich Presence. De applicatie ondersteunt meerdere Osiris-scholen via een school-subdomein.

## Functies

- Toont de huidige of volgende les in Discord.
- Toont onderwerp, locatie, docent, notities en eindtijd wanneer beschikbaar.
- Ondersteunt school-specifieke Osiris-subdomeinen.
- Draait vanuit de Windows-systeemtray.
- Kan automatisch met Windows starten.
- Verfrist het rooster automatisch.

## Gebruik

### Installatie

1. **Download de nieuwste MSI-installer**: Ga naar de [GitHub Releases-pagina](https://github.com/jul1xn/OsirisDiscordActivity/releases/latest) en download de meest recente versie van Osiris Discord Activity.
2. **Start het `.msi`-bestand**: Dubbelklik op het gedownloade bestand om de installatie te starten.
3. **Volg de installatie-instructies**: Volg de stappen in de installer om de applicatie op je systeem te installeren.
4. **Start `Osiris Discord Activity`**: Na de installatie kun je de applicatie starten vanuit het Startmenu of via de snelkoppeling op je bureaublad.

De applicatie is bedoeld voor Windows en target .NET Framework 4.7.2.

### Eerste configuratie

Bij de eerste start worden twee gegevens gevraagd:

#### 1. School-subdomein

Vul alleen het subdomein van je school in. Voor ROCA12 is dat bijvoorbeeld:

roca12


Vul dus niet de volledige URL in. De applicatie maakt automatisch deze URL:

https://roca12.osiris-student.nl/student/osiris/


#### 2. Osiris-token

Volg het ingebouwde instructiescherm `Token uitleg` om je persoonlijke Osiris-token te vinden. Gebruik alleen je eigen token en deel dit nooit met anderen.

Na een succesvolle login worden het school-subdomein en de token lokaal opgeslagen, zodat automatisch inloggen mogelijk is.

### Gebruik van Discord

Discord Desktop moet geopend zijn en je moet ingelogd zijn. De applicatie maakt via Discord RPC verbinding met de lokale Discord-client; de applicatie start Discord zelf niet op.

Na het inloggen kun je via het hoofdvenster **Start Discord** kiezen. De Rich Presence wordt daarna automatisch bijgewerkt wanneer het rooster verandert.

### Systeemtray en automatisch starten

Wanneer het venster wordt gesloten, blijft de applicatie actief in de systeemtray. Open het venster opnieuw door op het trayicoon te dubbelklikken.

Open het contextmenu van het trayicoon en kies **Starten met Windows** om automatisch starten in te schakelen. Bij een automatische start probeert de applicatie met de opgeslagen gegevens in te loggen, Discord te verbinden en verborgen in de tray te blijven.

### Privacy en beveiliging

- De Osiris-token wordt lokaal versleuteld opgeslagen met Windows Data Protection API (DPAPI) voor de huidige Windows-gebruiker.
- De token wordt gebruikt om rechtstreeks met het door jou opgegeven Osiris-subdomein te communiceren.
- De token wordt niet naar een server van de ontwikkelaar gestuurd.
- De token wordt niet in de README, logs of Git opgeslagen.
- Verwijder je accountgegevens via **Uitloggen** om de lokaal opgeslagen token en schoolinstelling te verwijderen.
- Gebruik de applicatie alleen met een token waarvoor je toestemming hebt.

Hoewel DPAPI de token beschermt tegen eenvoudig uitlezen door andere Windows-gebruikers, kan software die onder jouw Windows-account draait mogelijk toegang krijgen tot gegevens van jouw account. Deel je token nooit en maak een nieuwe token aan wanneer je vermoedt dat deze is gelekt.

### Problemen melden

Gebruik [GitHub Issues](https://github.com/jul1xn/OsirisDiscordActivity/issues) voor bugs en feature requests. Vermeld bij een bug bij voorkeur:

- Windows-versie;
- versie van de applicatie;
- school-subdomein, maar nooit je token;
- foutmelding;
- stappen om het probleem te reproduceren.

### Bijdragen aan het project

We verwelkomen bijdragen aan Osiris Discord Activity! Als je wilt bijdragen, volg dan deze stappen:
1. Fork het project op GitHub.
2. Maak een nieuwe branch voor je functie of bugfix.
3. Dien een pull request in met een duidelijke beschrijving van je wijzigingen.

Zie [`CONTRIBUTING.md`](CONTRIBUTING.md) voor de werkwijze.

## Licentie

Dit project wordt uitgebracht onder de [PolyForm Noncommercial License 1.0.0](LICENSE). Je mag de software gebruiken, aanpassen en niet-commercieel distribueren, op voorwaarde dat copyright- en licentievermeldingen behouden blijven. Commerciële distributie of commercieel gebruik is niet toegestaan zonder afzonderlijke toestemming.

Copyright (c) 2026 Jul1xn