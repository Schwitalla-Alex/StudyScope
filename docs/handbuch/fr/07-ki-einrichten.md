<!-- quelle: ab20b0921c3e -->
# Configurer l’IA

Sans IA, StudyScope n’affiche que des exemples de réponses. Vous avez deux possibilités :

| | IA sur votre ordinateur | IA sur Internet |
|---|---|---|
| Coût | aucun | selon le service, souvent avec un niveau gratuit |
| Confidentialité | rien ne quitte l’ordinateur | les questions et des passages sont envoyés au service |
| Ordinateur | a besoin de beaucoup de mémoire, si possible d’une bonne carte graphique | n’importe quel ordinateur suffit |
| Internet | seulement pour le téléchargement | toujours |

Le réglage concerne le profil ouvert. Vous pouvez donc choisir une IA différente pour chaque profil.

## Une IA sur votre ordinateur {#ki-lokal}

Voici comment faire avec Ollama :

1. Téléchargez Ollama sur [ollama.com](https://ollama.com/download) et installez-le.
2. Ouvrez un terminal, saisissez `ollama pull llama3.2` et appuyez sur {{taste:Enter}}. Vous téléchargez ainsi un petit modèle de langage. Cela peut prendre quelques minutes.
3. Dans StudyScope, ouvrez {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. En haut, choisissez {{Settings_Provider_Ollama}}.
5. Cliquez sur {{Settings_FindModels}} et choisissez le modèle.
6. Cliquez sur {{Settings_SaveConnect}}.

![Configurer Ollama comme IA](ki-lokal.webp "Configurer Ollama comme IA")

Avec [LM Studio](https://lmstudio.ai), c’est à peu près pareil : téléchargez-y un modèle, démarrez le serveur local et choisissez {{Settings_Provider_LmStudio}} dans StudyScope.

::: tipp
Les petits modèles sont rapides, mais font plus d’erreurs. Si votre ordinateur est assez puissant, essayez un modèle plus grand.
:::

## Une IA sur Internet {#ki-cloud}

Pour cela, il vous faut une clé API. C’est un long mot de passe avec lequel StudyScope utilise le service en votre nom. Vous l’obtenez auprès du fournisseur :

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Créez une clé chez le fournisseur et copiez-la.
2. Ouvrez {{pfad:☰/Menu_Settings/Menu_SettingsAi}} et choisissez le fournisseur.
3. Collez la clé.
4. Cliquez sur {{Settings_FetchModels}} et choisissez un modèle.
5. Cliquez sur {{Settings_SaveConnect}}. StudyScope vérifie la clé et vous prévient si quelque chose ne va pas.

![Configurer un service sur Internet](ki-cloud.webp "Configurer un service sur Internet")

::: hinweis
**Traitez la clé comme un mot de passe.** Toute personne qui la connaît peut utiliser le service à vos frais. Le fournisseur indique ce que coûte son service et ce qu’il fait de vos données. N’utilisez pas de supports confidentiels si vous ne voulez pas qu’ils soient envoyés au service.
:::

Pour utiliser d’autres services comme Groq ou OpenRouter, choisissez {{Settings_Provider_Custom}}. Vous y saisissez vous-même l’adresse du serveur et le nom du modèle.

## Dans quelle langue l’IA écrit {#ki-sprache}

Sous {{Settings_OutputLanguage}} vous choisissez la langue des résultats :

- {{OutputLanguage_FollowUi}} : la même langue que les boutons et les menus.
- {{OutputLanguage_FollowDocuments}} : la langue de vos supports.
- Ou une langue précise, par exemple si vous apprenez l’anglais.

Les résultats existants gardent leur langue. Si elle est différente de celle de l’interface, vous voyez un petit repère comme « EN ».
