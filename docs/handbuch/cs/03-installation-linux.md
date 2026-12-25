<!-- quelle: 167116bc3c18 -->
# Instalace v Linuxu

StudyScope funguje na 64bitových systémech (x86_64) s grafickým prostředím. Potřebujete alespoň systém Ubuntu 24.04, Debian 13 nebo Fedora 39. Na starších systémech, jako je Ubuntu 22.04 nebo Debian 12, se StudyScope nespustí.

## Instalace {#linux-installieren}

1. Otevřete stránku pro stažení aplikace StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Stáhněte `StudyScope-linux-x64.tar.gz`.
3. Otevřete terminál ve složce se staženými soubory.
4. Zadejte postupně tyto tři řádky:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Potom se otevře průvodce. Projděte jím pomocí tlačítka {{SetupStrings:Button_Next}} a pak klikněte na {{SetupStrings:Button_Install}}. StudyScope potom najdete v nabídce aplikací.

## Když něco chybí {#linux-pakete}

Pokud chybí systémový balíček, skript vypíše správný příkaz, většinou `sudo apt install …`. Zadejte ho a potom znovu spusťte `bash install.sh`.

- **Čtverečky místo symbolů:** Nainstalujte písmo s emoji, v Ubuntu příkazem `sudo apt install fonts-noto-color-emoji`.
- **Chybí arabské, čínské nebo japonské písmo:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Co je v Linuxu jinak {#linux-unterschiede}

- **Předčítání:** Systémový hlas v Linuxu často není k dispozici. Použijte offline hlas.
- **Tisk:** Tiskněte na výšku. Při tisku na šířku vyjdou prázdné stránky.
- **Klíče:** StudyScope chrání vaše klíče API pomocí klíčenky vašeho účtu. Pokud je zamčená, Linux se zeptá na heslo, jakmile je některý klíč potřeba.
