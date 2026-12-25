<!-- quelle: b550db719a16 -->
# Rezolvarea problemelor, protecția datelor și altele

## Dacă ceva nu merge {#hilfe-probleme}

| Problemă | Soluție |
|---|---|
| Răspunsurile nu se potrivesc sau par exemple. | În bara de stare apare {{Provider_FakeAi}}? Atunci [configurați o IA](#ki-einrichten). |
| IA nu găsește nimic în materialele mele. | Este bifat documentul potrivit? Conține fișierul PDF [text adevărat](#dokumente-hinzufuegen)? |
| Ollama nu este găsit. | Este pornit Ollama? Porniți-l și faceți clic din nou pe {{Settings_FindModels}}. |
| Cheia API este respinsă. | Copiați-o din nou de la furnizor, fără spații înainte sau după ea. |
| După mutarea pe alt computer, cheia a dispărut. | Este intenționat. [Introduceți-o din nou.](#update-umzug) |
| Totul durează foarte mult. | Bifați mai puține documente sau folosiți un model mai mic. |
| IA răspunde incomplet. | Încercați încă o dată. Dacă nu ajută, bifați mai puține documente sau folosiți un model mai mare. |
| ▶ este gri. | Țineți mausul deasupra lui. Acolo apare motivul. |
| MP3 sau MP4 nu merge. | Instalați [ffmpeg](#exporte-ffmpeg). |
| Lipsește o filă. | Faceți clic pe {{Tabs_More}} sau lățiți fereastra. |

## Ce se întâmplă cu datele dvs. {#hilfe-datenschutz}

StudyScope nu are server propriu și nici conturi de utilizator. Totul se află pe computerul dvs. Datele îl părăsesc doar dacă configurați și folosiți unul dintre aceste servicii:

| Serviciu | Ce primește |
|---|---|
| IA pe internet | întrebările dvs. și pasaje potrivite din documentele bifate |
| Gemini TTS | textul care este citit cu voce tare |
| Căutare web | doar ce introduceți chiar dvs. ca întrebare sau text de căutare |

La descărcarea vocii offline se aduc doar fișiere, nu se trimit texte. Cu o IA pe propriul computer și cu vocea offline, totul rămâne la dvs.

## Raportarea erorilor {#hilfe-melden}

- **O traducere sună greșit:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Ceva nu funcționează:** Descrieți problema [pe GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Pentru aceasta aveți nevoie acolo de un cont gratuit. Ce scrieți poate fi citit de toată lumea. Puteți trimite și un e-mail, vedeți [Contact](#hilfe-kontakt).

Menționați și versiunea dvs. O găsiți în {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Nu trimiteți chei API și nici date personale**, nici pe GitHub, nici prin e-mail. Aveți grijă la acest lucru și în capturile de ecran.
:::

## Contact {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Susțineți StudyScope {#hilfe-unterstuetzen}

StudyScope este gratuit și cu sursă deschisă, fără reclame și fără abonament. Dacă vă este de folos, puteți susține dezvoltarea lui printr-o donație voluntară: {{pfad:☰/Menu_Help/Menu_Support}}. Toate funcțiile vă stau la dispoziție și fără donație.
