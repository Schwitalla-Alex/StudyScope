<!-- quelle: ccc9755dc9ce -->
# 音频：可以听的摘要

AI 会根据你的资料撰写适合朗读的文本，也可以按你的需要写成两个人的对话。你的电脑会将它朗读出来。

![音频选项卡中的播客对话](audio.webp "音频选项卡中的播客对话")

## 创建节目 {#audio-erstellen}

1. 在侧边栏中勾选文档。
2. 打开{{Tab_Audio}}选项卡，单击{{Audio_New}}。
3. 选择格式和长度：
   - {{AudioFormat_Summary}}：由一个声音概括学习内容。
   - {{AudioFormat_Podcast}}：由两个声音进行对话。
   - {{AudioFormat_Briefing}}：简明扼要地介绍重点。
4. 单击{{Audio_GenerateScript}}。
5. 单击 ▶。

如果对某句话不满意，可以双击它进行修改。

## 用哪种语音朗读？ {#audio-stimmen}

| 文本转语音 | 费用 | 互联网 | 音频文件 |
|---|---|---|---|
| 系统语音 | 免费 | 不需要，带“在线”标记的语音除外 | 不支持 |
| 离线语音（不支持中文） | 免费 | 仅下载时需要 | 支持 |
| Google Gemini TTS | 取决于资费方案 | 需要，文本会发送给 Google | 支持 |

**中文内容推荐使用系统语音**。它是免费的，适合只想听一听的情况。如果需要音频文件，请选择 Gemini TTS。离线语音同样免费，而且文本会留在你的电脑上。它支持大多数语言，但不支持中文、日语、丹麦语和克罗地亚语。

## 为其他语言设置离线语音 {#audio-offline-stimme}

1. 打开{{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}。
2. 查找与你的结果语言相同的语音，例如英语可以选择“Joe”。
3. 单击{{Offline_Download}}，然后单击{{Offline_DownloadNow}}。StudyScope 会同时下载所需的程序。
4. 在{{Tab_Audio}}选项卡中选择离线语音。

![下载语音](offline-stimme.webp "下载语音")

一个语音大约占用 63 MB 空间。如果该语言有第二个语音，你可以为播客再下载一个。这样两个人的声音就会不同。

## 保存音频文件 {#audio-datei}

1. 选择 Gemini TTS。如果文本不是中文，也可以选择离线语音。
2. 单击{{Audio_GenerateFile}}并确认。
3. 单击{{Audio_ExportWav}}或{{Audio_ExportMp3}}。

导出 MP3 需要免费的附加程序 [ffmpeg](#exporte-ffmpeg)。

## 实用提示 {#audio-gut-zu-wissen}

- 切换选项卡时，播放会继续。你也可以在状态栏中暂停播放。
- 如果修改了文本，需要重新生成音频文件。
