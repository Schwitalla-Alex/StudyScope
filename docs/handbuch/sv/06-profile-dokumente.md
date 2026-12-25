<!-- quelle: 714219d8a502 -->
# Profiler och dokument

En profil är ett ämnesområde, till exempel ett skolämne. Varje profil har egna dokument, egna studieresultat och egna AI-inställningar. Så blandas ingenting ihop.

![Sidofältet med profil och dokument](seitenleiste.webp "① Välj profil, ② ny profil, ③ markera dokument, ④ ta bort från listan")

## Skapa en profil {#profile-anlegen}

1. Klicka på **+** bredvid profilvalet (②).
2. Skriv ett namn, till exempel ”Biologi”.
3. Klicka på {{Sidebar_CreateAndConfigure}}.
4. AI-inställningarna öppnas. Välj AI för den här profilen, så som det beskrivs i [kapitlet om AI](#ki-einrichten).

![Skapa en ny profil](profil-neu.webp "Skapa en ny profil")

För att byta väljer du profilen i listan (①).

::: hinweis
**Ta bort en profil:** Papperskorgen 🗑️ tar bort den profil som är öppen just nu. StudyScope frågar först. Då försvinner också allt som StudyScope har skapat i profilen: studiekort, quizfrågor, rapporter, ljudfiler och alla andra resultat. Det går inte att ångra. Dina egna dokument finns kvar på datorn. Profilen {{Profile_DefaultName}} går inte att ta bort.
:::

## Rester av tidigare profiler {#profile-reste}

När en profil togs bort lämnade äldre versioner av StudyScope kvar resultaten på hårddisken. Det som finns kvar ser du under {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} hämtar tillbaka resultaten som en profil. Du behöver lägga till dokumenten och ställa in AI:n på nytt.
- {{Common_Delete}} tar bort resultaten för gott. StudyScope frågar först.

Om du skapar en profil med ett tidigare namn frågar StudyScope om du vill behålla eller ta bort de gamla resultaten.

## Lägga till dokument {#dokumente-hinzufuegen}

1. Klicka på {{Sidebar_AddDocument}}.
2. Välj en fil och bekräfta.

StudyScope kan läsa de här filerna:

| Fil | Passar för |
|---|---|
| `.pdf` | kompendier, presentationer, böcker |
| `.txt` | anteckningar och enkla texter |
| `.csv` | tabeller |

- **Word eller PowerPoint:** Spara filen som PDF i det programmet och lägg sedan till PDF-filen.
- **Skannade sidor:** En skanning är ofta bara en bild utan läsbar text. Testa så här: kan du markera enstaka ord i ditt PDF-program? Om inte behöver filen först textigenkänning (OCR).

## Markera och avmarkera dokument {#dokumente-anhaken}

StudyScope använder bara dokument som är markerade (③). Det gäller både chatten och alla andra flikar.

- {{Sidebar_SelectAll}} och {{Sidebar_DeselectAll}} ändrar alla på en gång.
- Med {{Sidebar_SearchPlaceholder}} kortar du en lång lista: skriv en del av filnamnet, så ser du bara de dokument som passar.
- Dubbelklicka på namnet för att öppna filen.

::: tipp
Markera bara det du pluggar på just nu. Då blir resultaten mer träffsäkra och det går snabbare.
:::

## Ta bort dokument {#dokumente-entfernen}

Klicka på ✕ bredvid dokumentet (④). Det försvinner bara från listan. Själva filen ligger kvar där den är.

Om det står ⚠️ framför ett överstruket namn har StudyScope inte hittat filen. Den har flyttats, bytt namn eller tagits bort. Ta bort posten och lägg till filen på nytt.

En post med 💬 är ett svar från AI:n som du har [sparat som dokument](#chat-uebernehmen).
