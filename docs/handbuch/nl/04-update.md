<!-- quelle: 2707596f495a -->
# Bijwerken, verwijderen, verhuizen

## Bijwerken naar een nieuwe versie {#update-neue-version}

StudyScope werkt zichzelf niet automatisch bij.

1. Kijk via {{pfad:☰/Menu_Help/Menu_About}} welke versie je hebt.
2. Download de nieuwe versie van de downloadpagina: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Sluit StudyScope.
4. Start het nieuwe bestand, net als bij de eerste installatie. Je hoeft vooraf niets te verwijderen.

Je profielen, instellingen en leervoortgang blijven behouden.

## StudyScope verwijderen {#update-entfernen}

- **Windows:** Open de instellingen van Windows, dan “Apps” en “Geïnstalleerde apps”. Zoek StudyScope op en kies “Verwijderen”.
- **Linux:** Klik in het toepassingsmenu met de rechtermuisknop op StudyScope en kies de optie om het programma te verwijderen.

Het programma vraagt of je gegevens ook weg mogen: {{SetupStrings:Uninstall_DeleteUserData}}. Zonder vinkje blijven ze bewaard. Met vinkje zijn ze definitief verwijderd. Je eigen PDF-, TXT- en CSV-bestanden laat StudyScope altijd met rust.

## Waar je gegevens staan {#update-speicherort}

| Systeem | Je gegevens | Offline stemmen |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Op Windows open je de map met je gegevens zo: druk op {{taste:Win+R}}, typ `%APPDATA%\StudyScope` en druk op {{taste:Enter}}.

In deze map staan profielen, flashcards, quizvragen en alle andere resultaten. Je documenten staan daar niet. StudyScope onthoudt alleen waar ze zijn.

## Een back-up maken of naar een andere computer verhuizen {#update-umzug}

1. Sluit StudyScope.
2. Kopieer de hele map “Je gegevens” uit de tabel hierboven, bijvoorbeeld naar een USB-stick.
3. Installeer StudyScope op de nieuwe computer en sluit het weer.
4. Kopieer de map daar naar dezelfde plek.
5. Kopieer ook je documenten. Staan ze daarna in een andere map, voeg ze dan opnieuw toe in StudyScope.
6. Gebruik je de offline stem? [Download de stemmen dan opnieuw](#audio-offline-stimme). Ze staan in een eigen map en verhuizen niet mee.

::: hinweis
**API-sleutels moet je opnieuw invoeren.** Ze zijn gekoppeld aan je oude gebruikersaccount en zijn op een andere computer niet leesbaar. Zo ben je beschermd als iemand de bestanden kopieert.
:::
