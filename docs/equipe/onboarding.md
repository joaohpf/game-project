# Onboarding: preparar a máquina

Uma vez por máquina, para cada pessoa da equipe.

## 1. Instalar

| Ferramenta | Para quê | Onde |
|---|---|---|
| Git | Versionamento. No Windows, o Git for Windows já traz o Git LFS e o Git Bash | https://git-scm.com |
| Git LFS | Arquivos grandes e travas | https://git-lfs.com (Linux: pacote `git-lfs` da distribuição) |
| Unity Hub e **Unity 6.7 LTS** | Engine. Instale a versão exata de `game/ProjectSettings/ProjectVersion.txt`, com o módulo *Windows Build Support* | https://unity.com/download |
| IDE C# | Rider, Visual Studio ou VS Code com a extensão Unity | — |
| Gitleaks | Varredura de segredos no commit (recomendado) | https://github.com/gitleaks/gitleaks |

Confira o LFS com `git lfs version`.

## 2. Clonar e preparar

```bash
git clone https://github.com/joaohpf/game-project.git
cd game-project
bash .ferramentas/setup.sh     # no Windows, rode no Git Bash
```

O `setup.sh` liga o Git LFS, aponta o Git para os hooks de `.githooks/` e configura o UnityYAMLMerge como `git mergetool` para cenas e prefabs. Rode de novo sempre que a versão do Unity mudar.

No primeiro `git push`, o Git LFS pode sugerir um `git config lfs.<url>.locksverify true`. Rode: com isso o push falha se você mexeu num arquivo travado por outra pessoa.

## 3. Abrir o projeto

Unity Hub → **Add** → pasta `game/`. A primeira abertura demora: o Unity monta a pasta `Library/`, que não vai para o git.

## 4. Regras do dia a dia

- **`.meta` sempre junto.** Criou, moveu ou renomeou algo em `Assets/`? Faça pelo Editor e commite o arquivo com o `.meta`.
- **Trave antes de mexer.** Arte, áudio, modelos e fontes ficam somente leitura até você rodar `git lfs lock <arquivo>`. Cenas (`.unity`) não ficam somente leitura, mas a regra é a mesma: trave com `git lfs lock` antes de editar. `git lfs locks` mostra quem travou o quê. Destrave (`git lfs unlock <arquivo>`) quando o PR entrar na `main`.
- **Teste na sua cena.** Experimente em `Assets/_Game/Scenes/Sandbox/<seu-nome>/`, não nas cenas de capítulo.
- **Conflito em cena ou prefab:** `git mergetool` abre o UnityYAMLMerge.
- Issue, branch e PR: [`fluxo-de-trabalho.md`](../producao/fluxo-de-trabalho.md).

## Criar o projeto Unity (uma vez)

Uma pessoa, uma vez, numa branch `chore/projeto-unity`:

1. Unity Hub → **New project** → Unity 6.7 LTS → template **Universal 3D**.
2. **Project name:** `game`. **Location:** a raiz do clone. A pasta `game/` não pode existir antes.
3. **Edit → Project Settings:**
   - *Editor → Asset Serialization → Mode:* **Force Text**.
   - *Version Control → Mode:* **Visible Meta Files**.
   - *Player:* Company Name e Product Name ("While I Sleep", provisório: D-04).
4. Apague os exemplos que o template coloca em `Assets/` e crie pelo Editor as pastas de [`arquitetura.md`](../tecnico/arquitetura.md#pastas).
5. Package Manager: Input System, Cinemachine, Newtonsoft Json (`com.unity.nuget.newtonsoft-json`) e Yarn Spinner (instalação em https://docs.yarnspinner.dev).
6. Rode `bash .ferramentas/setup.sh` de novo; agora ele encontra o UnityYAMLMerge.
7. Commite `game/Assets/`, `game/Packages/` e `game/ProjectSettings/` e abra o PR. O `.gitignore` já deixa `Library/`, `Temp/`, `Logs/` e `UserSettings/` de fora.
