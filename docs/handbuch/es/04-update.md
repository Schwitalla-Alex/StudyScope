<!-- quelle: 2707596f495a -->
# Actualizar, desinstalar y cambiar de ordenador

## Actualizar a una versión nueva {#update-neue-version}

StudyScope no se actualiza solo.

1. Mira en {{pfad:☰/Menu_Help/Menu_About}} qué versión tienes.
2. Descarga la versión nueva desde la página de descarga: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Cierra StudyScope.
4. Inicia el archivo nuevo igual que en la primera instalación. No tienes que desinstalar nada antes.

Tus perfiles, tu configuración y tu progreso de aprendizaje se conservan.

## Desinstalar StudyScope {#update-entfernen}

- **Windows:** Abre la Configuración de Windows y después «Aplicaciones» y «Aplicaciones instaladas». Busca StudyScope y elige «Desinstalar».
- **Linux:** En el menú de aplicaciones, haz clic en StudyScope con el botón derecho del ratón y elige la opción para desinstalarlo.

El programa pregunta si también quieres eliminar tus datos: {{SetupStrings:Uninstall_DeleteUserData}}. Si no marcas la casilla, se conservan. Si la marcas, se eliminan definitivamente. StudyScope no toca en ningún caso tus propios archivos PDF, TXT y CSV.

## Dónde están tus datos {#update-speicherort}

| Sistema | Tus datos | Voces sin conexión |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

En Windows, la carpeta con tus datos se abre así: pulsa {{taste:Win+R}}, escribe `%APPDATA%\StudyScope` y pulsa {{taste:Enter}}.

En esa carpeta están los perfiles, las tarjetas, las preguntas de los cuestionarios y todos los demás resultados. Tus documentos no están ahí. StudyScope solo recuerda dónde se encuentran.

## Hacer una copia o pasar a otro ordenador {#update-umzug}

1. Cierra StudyScope.
2. Copia toda la carpeta «Tus datos» de la tabla de arriba, por ejemplo, en una memoria USB.
3. Instala StudyScope en el ordenador nuevo y vuelve a cerrarlo.
4. Copia allí la carpeta en el mismo lugar.
5. Copia también tus documentos. Si quedan en una carpeta distinta, añádelos de nuevo en StudyScope.
6. ¿Usas la voz sin conexión? Entonces [descarga las voces de nuevo](#audio-offline-stimme). Están en una carpeta aparte y no se copian con lo demás.

::: hinweis
**Las claves de API tienes que introducirlas de nuevo.** Están vinculadas a tu cuenta de usuario anterior y no se pueden leer en otro ordenador. Eso te protege si alguien copia los archivos.
:::
