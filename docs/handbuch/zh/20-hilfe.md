<!-- quelle: b550db719a16 -->
# 解决问题、隐私及其他

## 如果遇到问题 {#hilfe-probleme}

| 问题 | 解决方法 |
|---|---|
| 回答不相关，或者看起来像示例。 | 状态栏中是否显示{{Provider_FakeAi}}？如果是，请[设置 AI](#ki-einrichten)。 |
| AI 在我的资料中找不到内容。 | 是否勾选了正确的文档？PDF 中是否包含[真正的文本](#dokumente-hinzufuegen)？ |
| 找不到 Ollama。 | Ollama 是否正在运行？请启动它，然后再次单击{{Settings_FindModels}}。 |
| API 密钥被拒绝。 | 请从提供商处重新复制密钥，前后不要带空格。 |
| 迁移到另一台电脑后，密钥不见了。 | 这是有意设计的。[请重新输入密钥。](#update-umzug) |
| 一切都很慢。 | 减少勾选的文档，或使用较小的模型。 |
| AI 的回答不完整。 | 请重试。如果仍然不行，请减少勾选的文档，或使用较大的模型。 |
| ▶ 显示为灰色。 | 将鼠标悬停在上面，即可看到原因。 |
| 无法使用 MP3 或 MP4。 | 请安装 [ffmpeg](#exporte-ffmpeg)。 |
| 缺少某个选项卡。 | 单击{{Tabs_More}}，或将窗口拉宽。 |

## 你的数据会如何处理 {#hilfe-datenschutz}

StudyScope 没有自己的服务器，也不需要用户帐户。所有内容都保存在你的电脑上。只有当你设置并使用以下服务时，数据才会离开电脑：

| 服务 | 会收到的内容 |
|---|---|
| 互联网上的 AI | 你的问题，以及所勾选文档中的相关文本片段 |
| Gemini TTS | 要朗读的文本 |
| 网络搜索 | 只有你自己输入的问题或搜索文本 |

下载离线语音时只会获取文件，不会发送任何文本。如果使用自己电脑上的 AI，以及不带“在线”标记的系统语音，所有内容都会留在你的电脑上。将离线语音用于其他语言时也是如此。

## 报告错误 {#hilfe-melden}

- **翻译有误**：{{pfad:☰/Menu_Help/Menu_ReportTranslation}}。
- **功能无法正常使用**：请[在 GitHub 上](https://github.com/Schwitalla-Alex/StudyScope/issues)描述问题。为此你需要一个免费的 GitHub 帐户。你写的内容所有人都能看到。你也可以发送电子邮件，请参阅[联系方式](#hilfe-kontakt)。

请同时注明你使用的版本。版本号可在{{pfad:☰/Menu_Help/Menu_About}}中查看。

::: hinweis
**请勿发送 API 密钥和个人信息**，无论是在 GitHub 上还是通过电子邮件。发送屏幕截图时也请注意这一点。
:::

## 联系方式 {#hilfe-kontakt}

- **电子邮件**：`info.schwitalla@gmail.com`
- **网站**：[`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub**：[`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## 支持 StudyScope {#hilfe-unterstuetzen}

StudyScope 免费且开源，没有广告，也无需订阅。如果它对你有帮助，你可以自愿捐款支持开发：{{pfad:☰/Menu_Help/Menu_Support}}。不捐款也可以使用所有功能。
