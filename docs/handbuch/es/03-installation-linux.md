<!-- quelle: 167116bc3c18 -->
# Instalar en Linux

StudyScope funciona en sistemas de 64 bits (x86_64) con entorno gráfico. Necesitas como mínimo Ubuntu 24.04, Debian 13 o Fedora 39. En sistemas más antiguos, como Ubuntu 22.04 o Debian 12, StudyScope no se inicia.

## Instalar {#linux-installieren}

1. Abre la página de descarga de StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Descarga `StudyScope-linux-x64.tar.gz`.
3. Abre un terminal en tu carpeta de descargas.
4. Escribe estas tres líneas, una detrás de otra:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Después se abre el asistente. Avanza con {{SetupStrings:Button_Next}} y luego haz clic en {{SetupStrings:Button_Install}}. Al terminar, encontrarás StudyScope en el menú de aplicaciones.

## Si falta algo {#linux-pakete}

Si falta un paquete del sistema, el script te indica el comando adecuado, casi siempre `sudo apt install …`. Ejecútalo y después vuelve a ejecutar `bash install.sh`.

- **Cuadraditos en lugar de símbolos:** Instala una fuente de emojis. En Ubuntu, con `sudo apt install fonts-noto-color-emoji`.
- **Falta la escritura árabe, china o japonesa:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Qué cambia en Linux {#linux-unterschiede}

- **Lectura en voz alta:** En Linux no suele haber voz del sistema. Usa la voz sin conexión.
- **Imprimir:** Imprime en vertical. En horizontal salen páginas en blanco.
- **Claves:** StudyScope protege tus claves de API con el depósito de claves de tu cuenta. Si está bloqueado, Linux te pide la contraseña en cuanto se necesita una clave.
