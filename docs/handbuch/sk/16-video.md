<!-- quelle: ea817cbf1a73 -->
# Video

Z prezentácie sa stane vysvetľujúce video: StudyScope ukazuje snímky a číta k nim vhodný text.

![Video so snímkami a hovoreným textom](video.webp "Video so snímkami a hovoreným textom")

## Vytvorenie videa {#video-erstellen}

1. Otvorte kartu {{Tab_Video}} a kliknite na {{Video_New}}.
2. Vyberte snímky:
   - {{Video_ProfilePresentation}} použije snímky z karty {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} vytvorí nové snímky zo začiarknutých dokumentov.
3. Kliknite na {{Video_Generate}}.
4. Kliknite na ▶. {{Video_FullScreen}} video zväčší.

Pod obrazom je ku každej snímke hovorený text. Dvojitým kliknutím ho môžete zmeniť. Hlas vyberiete rovnako ako na karte [Zvuk](#audio-stimmen).

## Uloženie videa {#video-speichern}

| Tlačidlo | Výsledok | Potrebuje ffmpeg |
|---|---|---|
| HTML | súbor pre prehliadač | nie |
| MP4 | bežný videosúbor, prehráte ho všade | áno |
| Text, Markdown | len hovorené texty | nie |

**Aby uložené video malo zvuk,** najprv ho vygenerujte:

1. Vyberte offline hlas alebo Gemini TTS.
2. Kliknite na {{Video_GenerateAudio}} a potvrďte.
3. Potom video uložte.

So systémovým hlasom môžete video prehrať, ale uložiť sa dá len bez zvuku.

## Dobré vedieť {#video-gut-zu-wissen}

- {{taste:Space}} video pozastaví, {{taste:Left}} a {{taste:Right}} prepínajú snímky, {{taste:Esc}} ukončí zobrazenie na celú obrazovku.
- Ak prezentáciu zmeníte, {{Video_RefreshSlides}} prevezme nové snímky.
- Po zmene textu vygeneruje StudyScope znova len zmenené časti.
