<!-- quelle: ea817cbf1a73 -->
# Videó

Egy bemutatóból magyarázó videó készül: a StudyScope megjeleníti a diákat, és felolvassa a hozzájuk illő szöveget.

![Videó diákkal és narrációval](video.webp "Videó diákkal és narrációval")

## Videó létrehozása {#video-erstellen}

1. Nyissa meg a {{Tab_Video}} lapot, és kattintson az {{Video_New}} gombra.
2. Válassza ki a diákat:
   - {{Video_ProfilePresentation}}: a {{Tab_Presentation}} lapon lévő diákat használja.
   - {{Video_NewSlidesAi}}: új diákat készít a bejelölt dokumentumokból.
3. Kattintson a {{Video_Generate}} gombra.
4. Kattintson a ▶ gombra. A {{Video_FullScreen}} gombbal nagyban nézheti a videót.

A kép alatt minden diához megtalálja a narráció szövegét. Dupla kattintással módosíthatja. A hangot ugyanúgy választhatja ki, mint a [Hang](#audio-stimmen) fejezetben.

## A videó mentése {#video-speichern}

| Gomb | Eredmény | Kell hozzá ffmpeg? |
|---|---|---|
| HTML | fájl a böngészőhöz | nem |
| MP4 | szokásos videófájl, mindenhol lejátszható | igen |
| Szöveg, Markdown | csak a narráció szövege | nem |

**Hogy a mentett videónak hangja is legyen,** előbb hozza létre a hangot:

1. Válassza az offline hangot vagy a Gemini TTS szolgáltatást.
2. Kattintson a {{Video_GenerateAudio}} gombra, és erősítse meg a műveletet.
3. Ezután mentse a videót.

A rendszerhanggal megnézheti a videót, de csak hang nélkül mentheti.

## Jó tudni {#video-gut-zu-wissen}

- A {{taste:Space}} megállítja a videót, a {{taste:Left}} és a {{taste:Right}} diát vált, az {{taste:Esc}} kilép a teljes képernyőből.
- Ha módosította a bemutatót, a {{Video_RefreshSlides}} gomb átveszi az új diákat.
- A szöveg módosítása után a StudyScope csak a megváltozott részeket hozza létre újra.
