<!-- quelle: 167116bc3c18 -->
# Installer sous Linux

StudyScope fonctionne sur les systèmes 64 bits (x86_64) avec une interface graphique. Il vous faut au moins Ubuntu 24.04, Debian 13 ou Fedora 39. Sur des systèmes plus anciens comme Ubuntu 22.04 ou Debian 12, StudyScope ne démarre pas.

## Installer {#linux-installieren}

1. Ouvrez la page de téléchargement de StudyScope : [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Téléchargez `StudyScope-linux-x64.tar.gz`.
3. Ouvrez un terminal dans votre dossier de téléchargement.
4. Saisissez ces trois lignes l’une après l’autre :

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

L’assistant s’ouvre ensuite. Avancez avec {{SetupStrings:Button_Next}}, puis cliquez sur {{SetupStrings:Button_Install}}. Vous trouverez alors StudyScope dans le menu des applications.

## S’il manque quelque chose {#linux-pakete}

S’il manque un paquet système, le script indique la commande à utiliser, le plus souvent `sudo apt install …`. Exécutez-la, puis relancez `bash install.sh`.

- **Des carrés à la place des symboles :** installez une police d’émojis, sous Ubuntu avec `sudo apt install fonts-noto-color-emoji`.
- **Les caractères arabes, chinois ou japonais ne s’affichent pas :** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Ce qui change sous Linux {#linux-unterschiede}

- **Lecture à voix haute :** la voix système n’existe souvent pas sous Linux. Prenez la voix hors connexion.
- **Impression :** imprimez en mode portrait. En mode paysage, des pages vides sortent de l’imprimante.
- **Clés :** StudyScope protège vos clés API avec le trousseau de clés de votre compte. S’il est verrouillé, Linux vous demande votre mot de passe dès qu’une clé est nécessaire.
