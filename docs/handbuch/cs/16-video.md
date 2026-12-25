<!-- quelle: ea817cbf1a73 -->
# Video

Z prezentace se stane vysvětlující video: StudyScope ukazuje snímky a čte k nim vhodný text.

![Video se snímky a mluveným textem](video.webp "Video se snímky a mluveným textem")

## Vytvoření videa {#video-erstellen}

1. Otevřete kartu {{Tab_Video}} a klikněte na {{Video_New}}.
2. Vyberte snímky:
   - {{Video_ProfilePresentation}} použije snímky z karty {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} vytvoří nové snímky ze zaškrtnutých dokumentů.
3. Klikněte na {{Video_Generate}}.
4. Klikněte na ▶. {{Video_FullScreen}} video zvětší.

Pod obrazem je ke každému snímku mluvený text. Poklikáním ho můžete změnit. Hlas vyberete stejně jako na kartě [Audio](#audio-stimmen).

## Uložení videa {#video-speichern}

| Tlačítko | Výsledek | Potřebuje ffmpeg |
|---|---|---|
| HTML | soubor pro prohlížeč | ne |
| MP4 | běžný videosoubor, přehrajete ho všude | ano |
| Text, Markdown | jen mluvené texty | ne |

**Aby uložené video mělo zvuk,** nejdřív ho vygenerujte:

1. Vyberte offline hlas nebo Gemini TTS.
2. Klikněte na {{Video_GenerateAudio}} a potvrďte.
3. Potom video uložte.

Se systémovým hlasem můžete video přehrát, ale uložit ho lze jen bez zvuku.

## Dobré vědět {#video-gut-zu-wissen}

- {{taste:Space}} video pozastaví, {{taste:Left}} a {{taste:Right}} přepínají snímky, {{taste:Esc}} ukončí zobrazení na celou obrazovku.
- Pokud prezentaci změníte, {{Video_RefreshSlides}} převezme nové snímky.
- Po změně textu vygeneruje StudyScope znovu jen změněné části.
