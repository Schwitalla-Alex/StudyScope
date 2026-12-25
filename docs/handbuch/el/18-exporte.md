<!-- quelle: b5110c5f89be -->
# Εξαγωγή, εκτύπωση και ffmpeg

## Ποια μορφή για ποιον σκοπό; {#exporte-formate}

| Καρτέλα | Αποθήκευση ως |
|---|---|
| {{Tab_Chat}} | Κείμενο |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Κείμενο, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Κείμενο, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Κείμενο |

Το **Markdown** είναι απλό κείμενο με λίγα σύμβολα για επικεφαλίδες και λίστες. Πολλά προγράμματα σημειώσεων μπορούν να το διαβάσουν.

## Εκτύπωση και αποθήκευση ως PDF {#exporte-drucken}

1. Κάντε κλικ στο κουμπί εκτύπωσης ή στο **PDF**.
2. Στο παράθυρο εκτύπωσης, επιλέξτε τον εκτυπωτή σας. Για αρχείο PDF, επιλέξτε εκεί «Αποθήκευση ως PDF» ή «Εκτύπωση σε αρχείο».

Στο Linux εκτυπώνετε σε κατακόρυφο προσανατολισμό. Σε οριζόντιο προσανατολισμό οι σελίδες μένουν κενές.

## Το ffmpeg για MP3 και MP4 {#exporte-ffmpeg}

Το ffmpeg είναι ένα δωρεάν πρόσθετο πρόγραμμα. Το χρειάζεστε μόνο για αρχεία MP3 και MP4.

**Windows:**

1. Ανοίξτε το μενού «Έναρξη», γράψτε «Terminal» και πατήστε {{taste:Enter}}.
2. Γράψτε `winget install Gyan.FFmpeg` και πατήστε {{taste:Enter}}.
3. Κλείστε και ανοίξτε ξανά το StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Στο {{pfad:☰/Menu_Settings/Menu_SettingsExport}} βλέπετε με το {{Export_Test}} αν όλα λειτουργούν.
