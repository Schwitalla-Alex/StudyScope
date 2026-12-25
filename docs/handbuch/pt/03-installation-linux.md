<!-- quelle: 167116bc3c18 -->
# Instalar no Linux

O StudyScope funciona em sistemas de 64 bits (x86_64) com ambiente gráfico. Precisa, no mínimo, do Ubuntu 24.04, do Debian 13 ou do Fedora 39. Em sistemas mais antigos, como o Ubuntu 22.04 ou o Debian 12, o StudyScope não arranca.

## Instalar {#linux-installieren}

1. Abra a página de transferência do StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Transfira `StudyScope-linux-x64.tar.gz`.
3. Abra um terminal na sua pasta de transferências.
4. Introduza estas três linhas, uma a seguir à outra:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Depois abre-se o assistente. Avance com {{SetupStrings:Button_Next}} e clique em {{SetupStrings:Button_Install}}. No fim, o StudyScope aparece no menu de aplicações.

## Se faltar alguma coisa {#linux-pakete}

Se faltar um pacote do sistema, o script indica o comando adequado, quase sempre `sudo apt install …`. Execute-o e depois volte a executar `bash install.sh`.

- **Quadradinhos em vez de símbolos:** Instale um tipo de letra com emojis. No Ubuntu, com `sudo apt install fonts-noto-color-emoji`.
- **Falta a escrita árabe, chinesa ou japonesa:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## O que é diferente no Linux {#linux-unterschiede}

- **Leitura em voz alta:** No Linux, muitas vezes não existe voz do sistema. Use a voz offline.
- **Imprimir:** Imprima na vertical. Na horizontal saem páginas em branco.
- **Chaves:** O StudyScope protege as suas chaves de API com o porta-chaves da sua conta. Se estiver bloqueado, o Linux pede a sua palavra-passe assim que for necessária uma chave.
