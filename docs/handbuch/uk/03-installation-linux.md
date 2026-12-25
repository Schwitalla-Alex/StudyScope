<!-- quelle: 167116bc3c18 -->
# Інсталяція в Linux

StudyScope працює в 64-розрядних системах (x86_64) із графічним інтерфейсом. Потрібна щонайменше Ubuntu 24.04, Debian 13 або Fedora 39. У старіших системах, як-от Ubuntu 22.04 чи Debian 12, StudyScope не запускається.

## Інсталяція {#linux-installieren}

1. Відкрийте сторінку завантаження StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Завантажте `StudyScope-linux-x64.tar.gz`.
3. Відкрийте термінал у папці із завантаженими файлами.
4. Введіть ці три рядки один за одним:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Після цього відкриється майстер. Пройдіть його кроки, натискаючи {{SetupStrings:Button_Next}}, а потім натисніть {{SetupStrings:Button_Install}}. Після цього StudyScope з’явиться в меню програм.

## Якщо чогось бракує {#linux-pakete}

Якщо бракує системного пакета, скрипт покаже потрібну команду, зазвичай `sudo apt install …`. Виконайте її, а потім ще раз запустіть `bash install.sh`.

- **Квадратики замість символів:** Інсталюйте шрифт з емодзі, в Ubuntu – командою `sudo apt install fonts-noto-color-emoji`.
- **Немає арабських, китайських або японських літер:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Що в Linux інакше {#linux-unterschiede}

- **Читання вголос:** Системного голосу в Linux часто немає. Користуйтеся офлайн-голосом.
- **Друк:** Друкуйте в книжковій орієнтації. В альбомній виходять порожні сторінки.
- **Ключі:** StudyScope захищає ваші ключі API за допомогою в’язки ключів вашого облікового запису. Якщо її заблоковано, Linux запитає ваш пароль, щойно знадобиться ключ.
