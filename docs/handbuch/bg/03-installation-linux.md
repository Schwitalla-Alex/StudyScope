<!-- quelle: 167116bc3c18 -->
# Инсталиране под Linux

StudyScope работи на 64-битови системи (x86_64) с графична среда. Изисква се поне Ubuntu 24.04, Debian 13 или Fedora 39. На по-стари системи като Ubuntu 22.04 или Debian 12 StudyScope не се стартира.

## Инсталиране {#linux-installieren}

1. Отворете страницата за изтегляне на StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Изтеглете `StudyScope-linux-x64.tar.gz`.
3. Отворете терминал в папката с изтеглените файлове.
4. Въведете тези три реда един след друг:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

След това се отваря съветникът. Преминете през него с {{SetupStrings:Button_Next}} и после щракнете върху {{SetupStrings:Button_Install}}. Накрая ще намерите StudyScope в менюто с приложения.

## Ако нещо липсва {#linux-pakete}

Ако липсва системен пакет, скриптът показва подходящата команда, най-често `sudo apt install …`. Изпълнете я и след това стартирайте `bash install.sh` още веднъж.

- **Квадратчета вместо символи:** Инсталирайте шрифт с емотикони, в Ubuntu с `sudo apt install fonts-noto-color-emoji`.
- **Липсват арабски, китайски или японски букви:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Какво е различно под Linux {#linux-unterschiede}

- **Четене на глас:** Под Linux често няма системен глас. Използвайте офлайн гласа.
- **Печат:** Печатайте с вертикална ориентация. При хоризонтална излизат празни страници.
- **Ключове:** StudyScope пази вашите API ключове с ключодържателя на акаунта ви. Ако той е заключен, Linux ще поиска паролата ви, щом потрябва ключ.
