<!-- quelle: 714219d8a502 -->
# Profilok és dokumentumok

A profil egy témakör, például egy tantárgy. Minden profilnak saját dokumentumai, saját tanulási eredményei és saját MI-beállításai vannak. Így semmi sem keveredik össze.

![Az oldalsáv a profillal és a dokumentumokkal](seitenleiste.webp "① Profil kiválasztása, ② új profil, ③ dokumentum bejelölése, ④ eltávolítás a listából")

## Profil létrehozása {#profile-anlegen}

1. Kattintson a profilválasztó melletti **+** gombra (②).
2. Adjon meg egy nevet, például „Biológia”.
3. Kattintson a {{Sidebar_CreateAndConfigure}} gombra.
4. Megnyílnak az MI beállításai. Válassza ki a profilhoz használt MI-t [az MI-ről szóló fejezetben](#ki-einrichten) leírtak szerint.

![Új profil létrehozása](profil-neu.webp "Új profil létrehozása")

Ha másik profilra szeretne váltani, válassza ki a listából (①).

::: hinweis
**Profil törlése:** A kuka 🗑️ az éppen megnyitott profilt törli. A StudyScope előtte rákérdez. Ezzel minden törlődik, amit a StudyScope ebben a profilban létrehozott: a tanulókártyák, a kvízkérdések, a jelentések, a hangfájlok és az összes többi eredmény. Ez nem vonható vissza. A saját dokumentumai megmaradnak a merevlemezen. Ez a profil nem törölhető: {{Profile_DefaultName}}.
:::

## Korábbi profilok maradványai {#profile-reste}

A StudyScope régebbi verziói a profil törlésekor a merevlemezen hagyták az eredményeket. Hogy mi maradt meg belőlük, itt láthatja: {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}}: profilként visszahozza az eredményeket. A dokumentumokat újra hozzá kell adni, az MI-t pedig újra be kell állítani.
- {{Common_Delete}}: véglegesen eltávolítja az eredményeket. A StudyScope előbb rákérdez.

Ha egy korábbi névvel hoz létre profilt, a StudyScope megkérdezi, hogy megtartja vagy törli-e a régi eredményeket.

## Dokumentumok hozzáadása {#dokumente-hinzufuegen}

1. Kattintson a {{Sidebar_AddDocument}} gombra.
2. Válasszon ki egy fájlt, és erősítse meg a választást.

A StudyScope ezeket a fájlokat olvassa:

| Fájl | Mire való |
|---|---|
| `.pdf` | jegyzetek, diák, könyvek |
| `.txt` | feljegyzések és egyszerű szövegek |
| `.csv` | táblázatok |

- **Word vagy PowerPoint:** Mentse ott a fájlt PDF formátumban, és a PDF-fájlt adja hozzá.
- **Beszkennelt oldalak:** A beszkennelt oldal gyakran csak kép, olvasható szöveg nélkül. Próbálja ki: ki tud jelölni egyes szavakat a PDF-olvasó programjában? Ha nem, a fájlhoz előbb szövegfelismerés (OCR) kell.

## Dokumentumok bejelölése {#dokumente-anhaken}

A StudyScope csak a bejelölt dokumentumokat használja (③). Ez a csevegésre és az összes többi lapra is érvényes.

- A {{Sidebar_SelectAll}} és az {{Sidebar_DeselectAll}} gomb egyszerre módosítja az összeset.
- A {{Sidebar_SearchPlaceholder}} mezővel lerövidíthet egy hosszú listát: írja be a fájlnév egy részét, és csak az egyező dokumentumok látszanak.
- Ha duplán kattint a névre, megnyílik a fájl.

::: tipp
Csak azt jelölje be, amit éppen tanul. Az eredmények pontosabbak lesznek, és gyorsabban elkészülnek.
:::

## Dokumentumok eltávolítása {#dokumente-entfernen}

Kattintson a dokumentum melletti ✕ jelre (④). A dokumentum csak a listából tűnik el. Maga a fájl a helyén marad.

Ha egy áthúzott név előtt ⚠️ áll, a StudyScope nem találta meg a fájlt. Áthelyezték, átnevezték vagy törölték. Távolítsa el a bejegyzést, és adja hozzá újra a fájlt.

A 💬 jelű bejegyzés az MI egyik válasza, amelyet Ön [dokumentumként mentett](#chat-uebernehmen).
