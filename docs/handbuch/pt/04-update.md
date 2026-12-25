<!-- quelle: 2707596f495a -->
# Atualizar, desinstalar e mudar de computador

## Atualizar para uma nova versão {#update-neue-version}

O StudyScope não se atualiza sozinho.

1. Veja em {{pfad:☰/Menu_Help/Menu_About}} que versão tem.
2. Transfira a nova versão a partir da página de transferência: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Feche o StudyScope.
4. Inicie o novo ficheiro tal como na primeira instalação. Não precisa de desinstalar nada antes.

Os seus perfis, as suas definições e o seu progresso de aprendizagem mantêm-se.

## Desinstalar o StudyScope {#update-entfernen}

- **Windows:** Abra as Definições do Windows e depois «Aplicações» e «Aplicações instaladas». Procure o StudyScope e escolha «Desinstalar».
- **Linux:** No menu de aplicações, clique no StudyScope com o botão direito do rato e escolha a opção para desinstalar.

O programa pergunta se também quer eliminar os seus dados: {{SetupStrings:Uninstall_DeleteUserData}}. Se não marcar a caixa, os dados mantêm-se. Se a marcar, são eliminados permanentemente. O StudyScope nunca mexe nos seus próprios ficheiros PDF, TXT e CSV.

## Onde estão os seus dados {#update-speicherort}

| Sistema | Os seus dados | Vozes offline |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

No Windows, a pasta com os seus dados abre-se assim: prima {{taste:Win+R}}, introduza `%APPDATA%\StudyScope` e prima {{taste:Enter}}.

Nessa pasta estão os perfis, os cartões de estudo, as perguntas dos questionários e todos os outros resultados. Os seus documentos não estão lá. O StudyScope apenas memoriza onde se encontram.

## Fazer uma cópia ou mudar para outro computador {#update-umzug}

1. Feche o StudyScope.
2. Copie toda a pasta «Os seus dados» da tabela acima, por exemplo, para uma pen USB.
3. Instale o StudyScope no novo computador e volte a fechá-lo.
4. Copie a pasta para o mesmo local nesse computador.
5. Copie também os seus documentos. Se ficarem noutra pasta, adicione-os de novo no StudyScope.
6. Usa a voz offline? Então [transfira as vozes de novo](#audio-offline-stimme). Estão numa pasta própria e não são copiadas com o resto.

::: hinweis
**É necessário introduzir de novo as chaves de API.** Estão associadas à sua conta de utilizador antiga e não podem ser lidas noutro computador. Isso protege os seus dados se alguém copiar os ficheiros.
:::
