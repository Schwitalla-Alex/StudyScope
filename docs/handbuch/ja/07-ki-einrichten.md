<!-- quelle: ab20b0921c3e -->
# AIを設定する

AIを設定しないと、StudyScopeは見本の回答しか表示しません。AIには2つの選択肢があります。

| | 自分のコンピューターのAI | インターネット上のAI |
|---|---|---|
| 費用 | 無料 | サービスによる (無料枠があることも多い) |
| プライバシー | 何もコンピューターの外に出ない | 質問と資料の一部がサービスに送られる |
| コンピューター | 多くのメモリーが必要 (高性能なグラフィックス カードがあると理想的) | どのコンピューターでもよい |
| インターネット | ダウンロードのときだけ | 常に必要 |

この設定は、開いているプロファイルに適用されます。そのため、プロファイルごとに違うAIを選べます。

## 自分のコンピューターでAIを使う {#ki-lokal}

Ollamaを使う場合の手順です。

1. [ollama.com](https://ollama.com/download)からOllamaをダウンロードして、インストールします。
2. ターミナルを開き、`ollama pull llama3.2`と入力して、{{taste:Enter}}を押します。これで、小さな言語モデルがダウンロードされます。数分かかることがあります。
3. StudyScopeで{{pfad:☰/Menu_Settings/Menu_SettingsAi}}を開きます。
4. 上の欄で{{Settings_Provider_Ollama}}を選びます。
5. {{Settings_FindModels}}をクリックして、モデルを選びます。
6. {{Settings_SaveConnect}}をクリックします。

![OllamaをAIとして設定する](ki-lokal.webp "OllamaをAIとして設定する")

[LM Studio](https://lmstudio.ai)の場合もほぼ同じです。LM Studioでモデルをダウンロードして、ローカル サーバーを起動します。そのあと、StudyScopeで{{Settings_Provider_LmStudio}}を選びます。

::: tipp
小さなモデルは速い代わりに、間違いが多くなります。コンピューターの性能に余裕があれば、より大きなモデルも試してみてください。
:::

## インターネット上のAIを使う {#ki-cloud}

この場合はAPIキーが必要です。APIキーとは、StudyScopeが利用者の代わりにサービスを使うための、長いパスワードのようなものです。キーは各プロバイダーのサイトで入手できます。

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. プロバイダーのサイトでキーを作成して、コピーします。
2. {{pfad:☰/Menu_Settings/Menu_SettingsAi}}を開いて、プロバイダーを選びます。
3. キーを貼り付けます。
4. {{Settings_FetchModels}}をクリックして、モデルを選びます。
5. {{Settings_SaveConnect}}をクリックします。StudyScopeがキーを確認し、問題があれば知らせます。

![インターネット上のサービスを設定する](ki-cloud.webp "インターネット上のサービスを設定する")

::: hinweis
**キーはパスワードと同じように扱ってください**。キーを知っている人は、キーの持ち主の負担でサービスを使えてしまいます。サービスの料金とデータの扱いについては、プロバイダーのサイトで確認してください。サービスに送りたくない機密の資料は使わないでください。
:::

GroqやOpenRouterなど、ほかのサービスは{{Settings_Provider_Custom}}で設定します。サーバーのURLとモデル名は自分で入力します。

## AIが書く言語 {#ki-sprache}

{{Settings_OutputLanguage}}で、結果の言語を選びます。

- {{OutputLanguage_FollowUi}}: ボタンやメニューと同じ言語です。
- {{OutputLanguage_FollowDocuments}}: 資料と同じ言語です。
- または、特定の言語を選びます。たとえば、英語を学習しているときに便利です。

すでに作成した結果の言語は変わりません。インターフェイスと違う言語の結果には、「EN」のような小さな印が付きます。
