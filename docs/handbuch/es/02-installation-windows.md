<!-- quelle: b913b8a7e4ab -->
# Instalar en Windows

StudyScope funciona en Windows 10 y 11. Se instala solo para tu cuenta de usuario. No necesitas permisos de administrador.

## Descargar e iniciar {#windows-installieren}

1. Abre la página de descarga de StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Descarga el archivo que termina en `Setup.exe`.
3. Haz doble clic en el archivo para iniciarlo. Si Windows muestra una advertencia azul, lee el apartado siguiente.
4. Avanza por el asistente con {{SetupStrings:Button_Next}}. Las opciones que ya vienen puestas sirven para casi todo el mundo.
5. Haz clic en {{SetupStrings:Button_Install}} y, al final, en {{SetupStrings:Button_Finish}}.

![La primera página del programa de instalación](setup.webp "La primera página del programa de instalación")

## Windows muestra una advertencia {#windows-warnung}

La primera vez, Windows suele avisar: «Windows protegió su PC». Eso no significa que el archivo sea dañino. Lo que pasa es que Windows todavía no conoce el programa: StudyScope no tiene firma digital, porque para eso casi siempre hace falta un certificado de pago.

![La advertencia de Windows en dos pasos](smartscreen.webp "Haz clic primero en ① y después en ②")

1. Haz clic en el enlace «Más información» (①).
2. Aparece un botón nuevo. Haz clic en «Ejecutar de todas formas» (②).

El color de la ventana y el texto exacto pueden ser distintos en tu ordenador.

::: hinweis
**Hazlo solo si el archivo viene de la página de descarga oficial.** Si lo has conseguido en otro sitio, elimínalo y descárgalo de nuevo. No desactives nunca la protección de Windows. Para StudyScope no hace falta.
:::

## Comprobar la descarga (para quien quiera ir sobre seguro) {#windows-pruefen}

Con una suma de comprobación puedes saber si el archivo está completo y no se ha modificado.

1. Abre la carpeta donde está el archivo, haz clic con el botón derecho del ratón en una zona vacía y elige «Abrir en Terminal».
2. Escribe `Get-FileHash *Setup.exe` y pulsa {{taste:Enter}}.
3. Compara el valor que aparece bajo «Hash» con la suma de comprobación de la página de descarga. Da igual que las letras sean mayúsculas o minúsculas.

## Si la instalación no encuentra WebView2 {#windows-webview2}

StudyScope necesita el «WebView2 Runtime» de Microsoft. En Windows 11 ya viene incluido. Si falta, el programa de instalación te avisa. Puedes descargarlo gratis [en la página de Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
