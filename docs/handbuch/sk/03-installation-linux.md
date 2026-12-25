<!-- quelle: 167116bc3c18 -->
# Inštalácia v Linuxe

StudyScope funguje na 64-bitových systémoch (x86_64) s grafickým prostredím. Potrebujete aspoň systém Ubuntu 24.04, Debian 13 alebo Fedora 39. Na starších systémoch, ako je Ubuntu 22.04 alebo Debian 12, sa StudyScope nespustí.

## Inštalácia {#linux-installieren}

1. Otvorte stránku na stiahnutie aplikácie StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Stiahnite `StudyScope-linux-x64.tar.gz`.
3. Otvorte terminál v priečinku so stiahnutými súbormi.
4. Zadajte postupne tieto tri riadky:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Potom sa otvorí sprievodca. Prejdite ním pomocou tlačidla {{SetupStrings:Button_Next}} a potom kliknite na {{SetupStrings:Button_Install}}. StudyScope potom nájdete v ponuke aplikácií.

## Keď niečo chýba {#linux-pakete}

Ak chýba systémový balík, skript vypíše správny príkaz, väčšinou `sudo apt install …`. Zadajte ho a potom znova spustite `bash install.sh`.

- **Štvorčeky namiesto symbolov:** Nainštalujte písmo s emoji, v Ubuntu príkazom `sudo apt install fonts-noto-color-emoji`.
- **Chýba arabské, čínske alebo japonské písmo:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Čo je v Linuxe iné {#linux-unterschiede}

- **Čítanie nahlas:** Systémový hlas v Linuxe často nie je k dispozícii. Použite offline hlas.
- **Tlač:** Tlačte na výšku. Pri tlači na šírku vyjdú prázdne strany.
- **Kľúče:** StudyScope chráni vaše kľúče API pomocou zväzku kľúčov vášho konta. Ak je zamknutý, Linux si vypýta heslo, len čo je niektorý kľúč potrebný.
