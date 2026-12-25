<!-- quelle: 167116bc3c18 -->
# Εγκατάσταση στο Linux

Το StudyScope λειτουργεί σε συστήματα 64 bit (x86_64) με γραφικό περιβάλλον. Χρειάζεστε τουλάχιστον Ubuntu 24.04, Debian 13 ή Fedora 39. Σε παλαιότερα συστήματα, όπως το Ubuntu 22.04 ή το Debian 12, το StudyScope δεν ανοίγει.

## Εγκατάσταση {#linux-installieren}

1. Ανοίξτε τη σελίδα λήψης του StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Κατεβάστε το `StudyScope-linux-x64.tar.gz`.
3. Ανοίξτε ένα τερματικό στον φάκελο με τις λήψεις σας.
4. Γράψτε αυτές τις τρεις γραμμές, τη μία μετά την άλλη:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Μετά ανοίγει ο οδηγός εγκατάστασης. Προχωρήστε με το {{SetupStrings:Button_Next}} και μετά κάντε κλικ στο {{SetupStrings:Button_Install}}. Στη συνέχεια θα βρείτε το StudyScope στο μενού εφαρμογών.

## Αν λείπει κάτι {#linux-pakete}

Αν λείπει ένα πακέτο του συστήματος, το σενάριο εγκατάστασης σας δείχνει την κατάλληλη εντολή, συνήθως `sudo apt install …`. Εκτελέστε την και μετά ξεκινήστε πάλι το `bash install.sh`.

- **Τετραγωνάκια αντί για σύμβολα:** Εγκαταστήστε μια γραμματοσειρά emoji, στο Ubuntu με `sudo apt install fonts-noto-color-emoji`.
- **Λείπουν οι αραβικοί, κινεζικοί ή ιαπωνικοί χαρακτήρες:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Τι διαφέρει στο Linux {#linux-unterschiede}

- **Εκφώνηση:** Στο Linux συχνά δεν υπάρχει φωνή συστήματος. Χρησιμοποιήστε τη φωνή εκτός σύνδεσης.
- **Εκτύπωση:** Εκτυπώνετε σε κατακόρυφο προσανατολισμό. Σε οριζόντιο προσανατολισμό βγαίνουν κενές σελίδες.
- **Κλειδιά:** Το StudyScope προστατεύει τα κλειδιά API με την κλειδοθήκη του λογαριασμού σας. Αν είναι κλειδωμένη, το Linux σας ζητά τον κωδικό πρόσβασής σας μόλις χρειαστεί ένα κλειδί.
