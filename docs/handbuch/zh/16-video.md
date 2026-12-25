<!-- quelle: ea817cbf1a73 -->
# 视频

StudyScope 可以将演示文稿变成讲解视频：一边显示幻灯片，一边朗读相应的文本。

![带有幻灯片和旁白的视频](video.webp "带有幻灯片和旁白的视频")

## 生成视频 {#video-erstellen}

1. 打开{{Tab_Video}}选项卡，单击{{Video_New}}。
2. 选择幻灯片：
   - {{Video_ProfilePresentation}}会使用{{Tab_Presentation}}选项卡中的幻灯片。
   - {{Video_NewSlidesAi}}会根据勾选的文档制作新幻灯片。
3. 单击{{Video_Generate}}。
4. 单击 ▶。{{Video_FullScreen}}会放大显示视频。

画面下方是每张幻灯片的旁白。双击旁白即可修改。语音的选择方法与[音频](#audio-stimmen)相同。

## 保存视频 {#video-speichern}

| 按钮 | 结果 | 需要 ffmpeg |
|---|---|---|
| HTML | 用浏览器打开的文件 | 否 |
| MP4 | 普通视频文件，随处可播放 | 是 |
| 文本、Markdown | 仅旁白 | 否 |

**如果希望保存的视频有声音**，请先生成音频：

1. 选择 Gemini TTS。如果文本不是中文，也可以选择离线语音。
2. 单击{{Video_GenerateAudio}}并确认。
3. 然后保存视频。

使用系统语音时可以观看视频，但只能保存为无声视频。

## 实用提示 {#video-gut-zu-wissen}

- 按{{taste:Space}}暂停视频，按{{taste:Left}}和{{taste:Right}}切换幻灯片，按{{taste:Esc}}退出全屏。
- 如果修改了演示文稿，单击{{Video_RefreshSlides}}即可使用新的幻灯片。
- 修改旁白后，StudyScope 只会重新生成有改动的部分。
