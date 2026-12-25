<!-- quelle: ab20b0921c3e -->
# Configurar a IA

Sem uma IA, o StudyScope mostra apenas respostas de exemplo. Há duas possibilidades:

| | IA no seu computador | IA na Internet |
|---|---|---|
| Custo | nenhum | depende do serviço; muitos têm um escalão gratuito |
| Privacidade | nada sai do computador | as perguntas e as passagens são enviadas para o serviço |
| Computador | precisa de muita memória RAM e, de preferência, de uma boa placa gráfica | qualquer computador serve |
| Internet | só para a transferência | sempre |

A definição aplica-se ao perfil aberto. Pode, portanto, escolher uma IA diferente para cada perfil.

## Uma IA no próprio computador {#ki-lokal}

Com o Ollama, faz-se assim:

1. Transfira o Ollama de [ollama.com](https://ollama.com/download) e instale-o.
2. Abra um terminal, introduza `ollama pull llama3.2` e prima {{taste:Enter}}. Assim transfere um modelo de linguagem pequeno. Pode demorar alguns minutos.
3. No StudyScope, abra {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Em cima, escolha {{Settings_Provider_Ollama}}.
5. Clique em {{Settings_FindModels}} e escolha o modelo.
6. Clique em {{Settings_SaveConnect}}.

![Configurar o Ollama como IA](ki-lokal.webp "Configurar o Ollama como IA")

Com o [LM Studio](https://lmstudio.ai) é semelhante: transfira aí um modelo, inicie o servidor local e escolha {{Settings_Provider_LmStudio}} no StudyScope.

::: tipp
Os modelos pequenos são rápidos, mas cometem mais erros. Se o seu computador for suficientemente potente, experimente um modelo maior.
:::

## Uma IA na Internet {#ki-cloud}

Para isto precisa de uma chave de API. É uma palavra-passe longa com que o StudyScope usa o serviço em seu nome. Pode obtê-la junto do fornecedor:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Crie uma chave na página do fornecedor e copie-a.
2. Abra {{pfad:☰/Menu_Settings/Menu_SettingsAi}} e escolha o fornecedor.
3. Cole a chave.
4. Clique em {{Settings_FetchModels}} e escolha um modelo.
5. Clique em {{Settings_SaveConnect}}. O StudyScope verifica a chave e avisa se algo não estiver bem.

![Configurar um serviço na Internet](ki-cloud.webp "Configurar um serviço na Internet")

::: hinweis
**Trate a chave como uma palavra-passe.** Quem a conhecer pode usar o serviço à sua custa. Quanto custa um serviço e o que faz com os seus dados é explicado pelo fornecedor. Não envie materiais confidenciais se não quiser que saiam do seu computador.
:::

Outros serviços, como o Groq ou o OpenRouter, configuram-se com {{Settings_Provider_Custom}}. Aí é necessário introduzir o endereço do servidor e o nome do modelo.

## Em que idioma escreve a IA {#ki-sprache}

Em {{Settings_OutputLanguage}} escolhe o idioma dos resultados:

- {{OutputLanguage_FollowUi}}: o mesmo idioma dos botões e dos menus.
- {{OutputLanguage_FollowDocuments}}: o idioma dos seus materiais.
- Ou um idioma específico, por exemplo, se estiver a aprender inglês.

Os resultados que já existem mantêm o seu idioma. Se for diferente do idioma da interface, aparece uma pequena etiqueta como «EN».
