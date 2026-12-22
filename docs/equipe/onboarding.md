# Onboarding: preparar a máquina

Uma vez por máquina, para cada pessoa da equipe.

## 1. Instalar

| Ferramenta | Para quê | Onde |
|---|---|---|
| Git | Versionamento. No Windows, o Git for Windows já traz o Git LFS e o Git Bash | https://git-scm.com |
| Git LFS | Arquivos grandes e travas | https://git-lfs.com (Linux: pacote `git-lfs` da distribuição) |
| Unity Hub e **Unity 6.7 LTS** | Engine. Instale a versão exata de `game/ProjectSettings/ProjectVersion.txt` (hoje **6000.7.1f1**), com o módulo *Windows Build Support (Mono)*, que gera a build do lançamento | https://unity.com/download (Arch Linux: pacote AUR `unityhub`) |
| IDE C# | Rider, Visual Studio ou VS Code com a extensão Unity | — |
| Gitleaks | Varredura de segredos no commit (recomendado) | https://github.com/gitleaks/gitleaks (Arch Linux: pacote `gitleaks`) |

Confira o LFS com `git lfs version`. No Unity Hub, entre com a sua conta Unity e ative a licença *Personal* antes de abrir o projeto. Módulo esquecido: **Installs → ⚙ da versão → Add modules**.

## 2. Clonar e preparar

```bash
git clone https://github.com/joaohpf/game-project.git
cd game-project
bash .ferramentas/setup.sh     # no Windows, rode no Git Bash
```

O `setup.sh` liga o Git LFS, aponta o Git para os hooks de `.githooks/` e configura o UnityYAMLMerge como `git mergetool` para cenas e prefabs. Rode de novo sempre que a versão do Unity mudar.

No primeiro `git push`, o Git LFS pode sugerir um `git config lfs.<url>.locksverify true`. Rode: com isso o push falha se você mexeu num arquivo travado por outra pessoa.

## 3. Abrir o projeto

Unity Hub → **Add** → pasta `game/`. A primeira abertura demora: o Unity monta a pasta `Library/` (cerca de 1 GB), que não vai para o git.

A cena de entrada é `Assets/_Game/Scenes/Boot.unity`, a única do build por enquanto. Ela ainda está vazia: os sistemas que ela vai carregar ([arquitetura](../tecnico/arquitetura.md#cenas)) não existem.

## 4. Regras do dia a dia

- **`.meta` sempre junto.** Criou, moveu ou renomeou algo em `Assets/`? Faça pelo Editor e commite o arquivo com o `.meta`.
- **Trave antes de mexer.** Arte, áudio, modelos e fontes ficam somente leitura até você rodar `git lfs lock <arquivo>`. Cenas (`.unity`) não ficam somente leitura, mas a regra é a mesma: trave com `git lfs lock` antes de editar. `git lfs locks` mostra quem travou o quê. Destrave (`git lfs unlock <arquivo>`) quando o PR entrar na `main`.
- **Teste na sua cena.** Experimente em `Assets/_Game/Scenes/Sandbox/<seu-nome>/`, não nas cenas de capítulo.
- **Conflito em cena ou prefab:** `git mergetool` abre o UnityYAMLMerge.
- Issue, branch e PR: [`fluxo-de-trabalho.md`](../producao/fluxo-de-trabalho.md).

## Como o projeto Unity foi criado

Feito uma vez, em 2026-12-21 (PR #53), pelo próprio Editor em modo batch. Fica aqui para saber o que é do template e o que é nosso.

1. Unity 6000.7.1f1, template **Universal 3D** (`com.unity.template.urp-blank`), pasta `game/`.
2. *Asset Serialization:* **Force Text** e *Version Control:* **Visible Meta Files** (o padrão do Unity 6).
3. *Player:* Product Name "While I Sleep" (provisório, D-04). Company Name ficou `DefaultCompany` (D-18).
4. Exemplos do template apagados (SampleScene, Readme, TutorialInfo). Os assets do URP foram movidos para `_Game/Settings/` e as actions do Input System para `_Game/Input/GameControls.inputactions`; mover pelo Editor manteve as referências.
5. Pastas de [`arquitetura.md`](../tecnico/arquitetura.md#pastas), com um `.gitkeep` nas vazias (sem ele o Git não guarda a pasta e o Unity apaga o `.meta` dela no próximo clone).
6. `Boot.unity` vazia, assemblies `Game.Runtime`, `Game.Editor` e `Game.Tests.EditMode`.
7. Pacotes acrescentados: Cinemachine, Newtonsoft Json (`com.unity.nuget.newtonsoft-json`) e Test Framework. Input System e URP vêm do template. **Yarn Spinner ainda não foi instalado** (D-17).
