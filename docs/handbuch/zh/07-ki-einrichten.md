<!-- quelle: ab20b0921c3e -->
# 设置 AI

没有设置 AI 时，StudyScope 只会显示示例回答。你有两种选择：

| | 你电脑上的 AI | 互联网上的 AI |
|---|---|---|
| 费用 | 免费 | 取决于服务，通常有免费层级 |
| 隐私 | 任何内容都不会离开电脑 | 问题和文本片段会发送给该服务 |
| 电脑 | 需要较大内存，最好有性能较好的显卡 | 任何电脑都可以 |
| 互联网 | 仅下载时需要 | 始终需要 |

此设置只对当前打开的配置文件生效。因此，你可以为每个配置文件选择不同的 AI。

## 使用自己电脑上的 AI {#ki-lokal}

以 Ollama 为例：

1. 从 [ollama.com](https://ollama.com/download) 下载 Ollama 并安装。
2. 打开终端，输入 `ollama pull llama3.2`，然后按{{taste:Enter}}。这会下载一个小型语言模型，可能需要几分钟。
3. 在 StudyScope 中打开{{pfad:☰/Menu_Settings/Menu_SettingsAi}}。
4. 在顶部选择{{Settings_Provider_Ollama}}。
5. 单击{{Settings_FindModels}}，然后选择模型。
6. 单击{{Settings_SaveConnect}}。

![将 Ollama 设置为 AI](ki-lokal.webp "将 Ollama 设置为 AI")

使用 [LM Studio](https://lmstudio.ai) 的方法类似：在其中下载一个模型，启动本地服务器，然后在 StudyScope 中选择{{Settings_Provider_LmStudio}}。

::: tipp
小模型速度快，但更容易出错。如果你的电脑性能足够好，可以试试更大的模型。
:::

## 使用互联网上的 AI {#ki-cloud}

为此你需要一个 API 密钥。它相当于一个很长的密码，StudyScope 用它以你的名义使用该服务。你可以从提供商处获取：

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. 在提供商的网站上创建密钥并复制。
2. 打开{{pfad:☰/Menu_Settings/Menu_SettingsAi}}，选择提供商。
3. 粘贴密钥。
4. 单击{{Settings_FetchModels}}，然后选择模型。
5. 单击{{Settings_SaveConnect}}。StudyScope 会检查密钥，如有问题会告诉你。

![设置互联网上的服务](ki-cloud.webp "设置互联网上的服务")

::: hinweis
**请像对待密码一样保管密钥**。任何知道密钥的人都可以使用该服务，而费用由你承担。服务如何收费、如何处理你的数据，请查看提供商的说明。如果机密资料不应发送给该服务，就不要使用这些资料。
:::

Groq 或 OpenRouter 等其他服务可通过{{Settings_Provider_Custom}}进行设置。你需要自己填写服务器地址和模型名称。

## AI 使用哪种语言撰写 {#ki-sprache}

在{{Settings_OutputLanguage}}处选择结果的语言：

- {{OutputLanguage_FollowUi}}：与按钮和菜单使用同一种语言。
- {{OutputLanguage_FollowDocuments}}：使用你的资料所用的语言。
- 或者指定一种语言，例如你正在学习英语时。

已有的结果会保留原来的语言。如果与界面语言不同，你会看到一个小标记，例如“EN”。
