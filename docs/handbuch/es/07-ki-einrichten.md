<!-- quelle: ab20b0921c3e -->
# Configurar la IA

Sin una IA, StudyScope solo muestra respuestas de ejemplo. Tienes dos posibilidades:

| | IA en tu ordenador | IA en internet |
|---|---|---|
| Coste | ninguno | depende del servicio; muchos tienen un nivel gratuito |
| Privacidad | nada sale del ordenador | las preguntas y los fragmentos se envían al servicio |
| Ordenador | necesita mucha memoria RAM y, a ser posible, una buena tarjeta gráfica | sirve cualquiera |
| Internet | solo para la descarga | siempre |

La configuración vale para el perfil abierto. Así que puedes elegir una IA distinta para cada perfil.

## Una IA en tu propio ordenador {#ki-lokal}

Con Ollama se hace así:

1. Descarga Ollama de [ollama.com](https://ollama.com/download) e instálalo.
2. Abre un terminal, escribe `ollama pull llama3.2` y pulsa {{taste:Enter}}. Así descargas un modelo de lenguaje pequeño. Puede tardar unos minutos.
3. En StudyScope, abre {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Elige arriba {{Settings_Provider_Ollama}}.
5. Haz clic en {{Settings_FindModels}} y elige el modelo.
6. Haz clic en {{Settings_SaveConnect}}.

![Configurar Ollama como IA](ki-lokal.webp "Configurar Ollama como IA")

Con [LM Studio](https://lmstudio.ai) es parecido: descarga allí un modelo, inicia el servidor local y elige {{Settings_Provider_LmStudio}} en StudyScope.

::: tipp
Los modelos pequeños son rápidos, pero cometen más errores. Si tu ordenador es lo bastante potente, prueba un modelo más grande.
:::

## Una IA en internet {#ki-cloud}

Para esto necesitas una clave de API. Es una contraseña larga con la que StudyScope usa el servicio en tu nombre. Te la da el proveedor:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Crea una clave en la página del proveedor y cópiala.
2. Abre {{pfad:☰/Menu_Settings/Menu_SettingsAi}} y elige el proveedor.
3. Pega la clave.
4. Haz clic en {{Settings_FetchModels}} y elige un modelo.
5. Haz clic en {{Settings_SaveConnect}}. StudyScope comprueba la clave y te avisa si algo no está bien.

![Configurar un servicio en internet](ki-cloud.webp "Configurar un servicio en internet")

::: hinweis
**Trata la clave como una contraseña.** Quien la conozca puede usar el servicio a tu costa. Cuánto cuesta un servicio y qué hace con tus datos lo explica el proveedor. No subas materiales confidenciales si no quieres que salgan de tu ordenador.
:::

Otros servicios, como Groq u OpenRouter, se configuran con {{Settings_Provider_Custom}}. Ahí escribes tú la dirección del servidor y el nombre del modelo.

## En qué idioma escribe la IA {#ki-sprache}

En {{Settings_OutputLanguage}} eliges el idioma de los resultados:

- {{OutputLanguage_FollowUi}}: el mismo idioma que los botones y los menús.
- {{OutputLanguage_FollowDocuments}}: el idioma de tus materiales.
- O un idioma concreto, por ejemplo, si estás aprendiendo inglés.

Los resultados que ya existen conservan su idioma. Si es distinto del idioma de la interfaz, verás una pequeña etiqueta como «EN».
