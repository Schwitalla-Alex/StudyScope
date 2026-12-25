<!-- quelle: b913b8a7e4ab -->
# Instalar no Windows

O StudyScope funciona no Windows 10 e 11. A instalação aplica-se apenas à sua conta de utilizador. Não precisa de direitos de administrador.

## Transferir e iniciar {#windows-installieren}

1. Abra a página de transferência do StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Transfira o ficheiro que termina em `Setup.exe`.
3. Faça duplo clique no ficheiro para o iniciar. Se o Windows mostrar um aviso azul, leia a secção seguinte.
4. Avance pelo assistente com {{SetupStrings:Button_Next}}. As opções já preenchidas servem para a maioria das pessoas.
5. Clique em {{SetupStrings:Button_Install}} e, no fim, em {{SetupStrings:Button_Finish}}.

![A primeira página do programa de instalação](setup.webp "A primeira página do programa de instalação")

## O Windows mostra um aviso {#windows-warnung}

No primeiro arranque, o Windows costuma avisar: «O Windows protegeu o seu PC». Isto não significa que o ficheiro seja perigoso. O Windows apenas ainda não conhece o programa: o StudyScope não tem assinatura digital, porque para isso é quase sempre necessário um certificado pago.

![O aviso do Windows em dois passos](smartscreen.webp "Clicar primeiro em ① e depois em ②")

1. Clique na ligação «Mais informações» (①).
2. Aparece um novo botão. Clique em «Executar mesmo assim» (②).

A cor da janela e o texto exato podem ser diferentes no seu computador.

::: hinweis
**Faça isto apenas se o ficheiro vier da página de transferência oficial.** Se o obteve noutro sítio, elimine-o e transfira-o de novo. Nunca desative a proteção do Windows. Para o StudyScope, isso não é necessário.
:::

## Verificar a transferência (para quem quer ter a certeza) {#windows-pruefen}

Com uma soma de verificação pode saber se o ficheiro está completo e não foi alterado.

1. Abra a pasta onde está o ficheiro, clique com o botão direito do rato numa zona vazia e escolha «Abrir no Terminal».
2. Introduza `Get-FileHash *Setup.exe` e prima {{taste:Enter}}.
3. Compare o valor que aparece em «Hash» com a soma de verificação da página de transferência. Não importa se as letras são maiúsculas ou minúsculas.

## Se a instalação não encontrar o WebView2 {#windows-webview2}

O StudyScope precisa do «WebView2 Runtime» da Microsoft. No Windows 11 já está incluído. Se faltar, o programa de instalação avisa. Pode obtê-lo gratuitamente [no site da Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
