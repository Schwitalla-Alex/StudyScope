<!-- quelle: 167116bc3c18 -->
# التثبيت على Linux

يعمل StudyScope على أنظمة 64 بت (x86_64) ذات الواجهة الرسومية. تحتاج على الأقل إلى Ubuntu 24.04 أو Debian 13 أو Fedora 39. لا يعمل StudyScope على الأنظمة الأقدم مثل Ubuntu 22.04 أو Debian 12.

## التثبيت {#linux-installieren}

1. افتح صفحة تنزيل StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. نزّل الملف `StudyScope-linux-x64.tar.gz`.
3. افتح نافذة أوامر (Terminal) في مجلد التنزيلات.
4. أدخل هذه الأسطر الثلاثة واحدًا تلو الآخر:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

بعد ذلك يُفتح المعالج. انتقل عبر خطواته بالنقر على {{SetupStrings:Button_Next}} ثم انقر على {{SetupStrings:Button_Install}}. ستجد StudyScope بعدها في قائمة التطبيقات.

## إذا كان هناك شيء ناقص {#linux-pakete}

إذا كانت إحدى حزم النظام ناقصة، فسيعرض لك البرنامج النصي الأمر المناسب، وهو غالبًا `sudo apt install …`. نفّذ هذا الأمر، ثم شغّل `bash install.sh` مرة أخرى.

- **مربعات بدلًا من الرموز:** ثبّت خطًا للرموز التعبيرية، وفي Ubuntu يتم ذلك بالأمر `sudo apt install fonts-noto-color-emoji`.
- **الخط العربي أو الصيني أو الياباني غير موجود:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## ما يختلف على Linux {#linux-unterschiede}

- **القراءة بصوت عالٍ:** لا يتوفر صوت النظام غالبًا على Linux. استخدم الصوت دون اتصال.
- **الطباعة:** اطبع بالاتجاه العمودي. في الاتجاه الأفقي تخرج صفحات فارغة.
- **المفاتيح:** يحمي StudyScope مفاتيح API الخاصة بك باستخدام حلقة المفاتيح في حسابك. إذا كانت مقفلة، فسيطلب Linux كلمة المرور عند الحاجة إلى أحد المفاتيح.
