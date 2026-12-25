<!-- quelle: 167116bc3c18 -->
# Установка в Linux

StudyScope работает в 64-разрядных системах (x86_64) с графическим интерфейсом. Нужна как минимум Ubuntu 24.04, Debian 13 или Fedora 39. В более старых системах, таких как Ubuntu 22.04 или Debian 12, StudyScope не запускается.

## Установка {#linux-installieren}

1. Откройте страницу загрузки StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Загрузите `StudyScope-linux-x64.tar.gz`.
3. Откройте терминал в папке с загруженными файлами.
4. Введите эти три строки одну за другой:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

После этого откроется мастер. Пройдите его шаги, нажимая {{SetupStrings:Button_Next}}, а затем нажмите {{SetupStrings:Button_Install}}. После установки StudyScope появится в меню приложений.

## Если чего-то не хватает {#linux-pakete}

Если не хватает системного пакета, скрипт покажет нужную команду, обычно `sudo apt install …`. Выполните ее, а затем еще раз запустите `bash install.sh`.

- **Квадратики вместо значков:** Установите шрифт с эмодзи, в Ubuntu — командой `sudo apt install fonts-noto-color-emoji`.
- **Нет арабских, китайских или японских символов:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Что в Linux по-другому {#linux-unterschiede}

- **Чтение вслух:** Системного голоса в Linux часто нет. Используйте офлайн-голос.
- **Печать:** Печатайте в книжной ориентации. В альбомной выходят пустые страницы.
- **Ключи:** StudyScope защищает ваши ключи API с помощью связки ключей вашей учетной записи. Если она заблокирована, Linux спросит пароль, как только понадобится ключ.
