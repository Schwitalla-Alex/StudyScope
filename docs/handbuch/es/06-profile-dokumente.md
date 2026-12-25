<!-- quelle: 714219d8a502 -->
# Perfiles y documentos

Un perfil es un área temática, por ejemplo, una asignatura. Cada perfil tiene sus propios documentos, sus propios resultados y su propia configuración de la IA. Así no se mezcla nada.

![La barra lateral con el perfil y los documentos](seitenleiste.webp "① Elegir perfil, ② perfil nuevo, ③ seleccionar documento, ④ quitar de la lista")

## Crear un perfil {#profile-anlegen}

1. Haz clic en **+** junto a la lista de perfiles (②).
2. Escribe un nombre, por ejemplo, «Biología».
3. Haz clic en {{Sidebar_CreateAndConfigure}}.
4. Se abre la configuración de la IA. Elige la IA para este perfil como se explica en el [capítulo sobre la IA](#ki-einrichten).

![Crear un perfil nuevo](profil-neu.webp "Crear un perfil nuevo")

Para cambiar de perfil, elígelo en la lista (①).

::: hinweis
**Eliminar un perfil:** La papelera 🗑️ elimina el perfil que está abierto. StudyScope te pide confirmación antes. También se elimina todo lo que StudyScope ha creado en ese perfil: tarjetas, preguntas de los cuestionarios, informes, archivos de audio y todos los demás resultados. Esto no se puede deshacer. Tus propios documentos se conservan en el disco. El perfil {{Profile_DefaultName}} no se puede eliminar.
:::

## Restos de perfiles anteriores {#profile-reste}

Al eliminar un perfil, las versiones antiguas de StudyScope dejaban sus resultados en el disco duro. En {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}} puede ver lo que queda de ellos.

- {{Cleanup_Restore}} recupera los resultados como perfil. Tendrá que volver a añadir los documentos y configurar la IA.
- {{Common_Delete}} elimina los resultados definitivamente. StudyScope pregunta antes.

Si crea un perfil con un nombre anterior, StudyScope le pregunta si quiere conservar o eliminar los resultados antiguos.

## Añadir documentos {#dokumente-hinzufuegen}

1. Haz clic en {{Sidebar_AddDocument}}.
2. Elige un archivo y confirma.

StudyScope lee estos archivos:

| Archivo | Adecuado para |
|---|---|
| `.pdf` | Apuntes, diapositivas, libros |
| `.txt` | Notas y textos sencillos |
| `.csv` | Tablas |

- **Word o PowerPoint:** Guarda allí el archivo como PDF y añade el PDF.
- **Páginas escaneadas:** Muchas veces, una página escaneada es solo una imagen sin texto legible. Haz la prueba: ¿puedes seleccionar palabras sueltas en tu programa de PDF? Si no puedes, el archivo necesita antes un reconocimiento de texto (OCR).

## Seleccionar documentos o quitar la selección {#dokumente-anhaken}

StudyScope solo usa los documentos que tienen la casilla marcada (③). Esto vale para el chat y para todas las demás pestañas.

- {{Sidebar_SelectAll}} y {{Sidebar_DeselectAll}} cambian todas las casillas de una vez.
- Con {{Sidebar_SearchPlaceholder}} acortas una lista larga: escribe una parte del nombre del archivo y verás solo los documentos que coinciden.
- Con un doble clic en el nombre se abre el archivo.

::: tipp
Selecciona solo lo que estés estudiando en este momento. Los resultados son más precisos y todo va más rápido.
:::

## Quitar documentos {#dokumente-entfernen}

Haz clic en ✕ junto al documento (④). Solo desaparece de la lista. El archivo se queda donde está.

Si ves ⚠️ delante de un nombre tachado, StudyScope no ha encontrado el archivo. Se ha movido, ha cambiado de nombre o se ha eliminado. Quita la entrada y añade el archivo de nuevo.

Una entrada con 💬 es una respuesta de la IA que has [guardado como documento](#chat-uebernehmen).
