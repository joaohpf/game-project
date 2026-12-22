# Arquitetura técnica (Unity)

Como o projeto Unity é organizado e como os sistemas núcleo devem funcionar. A origem de cada escolha está em [`decisoes.md`](../producao/decisoes.md). As seções de sistemas dão a **direção**; os detalhes se fecham na issue de cada sistema (`MEC-xx`).

## Stack

| Item | Escolha | Origem |
|---|---|---|
| Engine | Unity 6.7 LTS. Versão exata em `game/ProjectSettings/ProjectVersion.txt` (6000.7.1f1) | D-13 |
| Render | URP (template *Universal 3D*) | D-01, D-13 |
| Visual | HD-2D: cenário 3D, personagens em sprite | D-01 |
| Diálogo | Yarn Spinner. **Ainda não instalado:** a forma de instalar é a D-17 | D-03, D-17 |
| Câmera | Cinemachine | MEC-03, MEC-07 |
| Input | Input System (Action Maps) | [`controles.md`](../design/controles.md), D-10 |
| Save | JSON com Newtonsoft (`com.unity.nuget.newtonsoft-json`) | MEC-12 |
| Testes | Unity Test Framework (EditMode) | — |
| Versionamento | Git + GitHub + Git LFS com travas | D-11, D-14 |

Versões dos pacotes: `game/Packages/manifest.json` e `packages-lock.json`. O template também trouxe `com.unity.collab-proxy` (Unity Version Control), que não usamos (D-14); remover é a D-19.

## Pastas

```
game/
├── Assets/
│   ├── _Game/                  # Todo o conteúdo nosso ("_" mantém no topo; nome independe do título, D-04)
│   │   ├── Art/
│   │   │   ├── Characters/     # Sprites e animações (chr_nome)
│   │   │   ├── Environments/   # Modelos, texturas e materiais dos locais (LOC-xx)
│   │   │   ├── Props/          # Objetos examináveis e provas
│   │   │   ├── Fonts/
│   │   │   ├── UI/
│   │   │   └── VFX/
│   │   ├── Audio/              # Ambience/, Music/, SFX/, Voice/
│   │   ├── Video/
│   │   ├── Data/               # ScriptableObjects
│   │   │   ├── Evidence/       # Uma prova por asset (ev_capXX_nome)
│   │   │   ├── Cases/          # Suspeitos, culpado, condições de confissão
│   │   │   └── Characters/
│   │   ├── Dialogue/           # Cap00/ … Cap11/, Interludio/ (.yarn) e Flags.yarn
│   │   ├── Input/              # GameControls.inputactions
│   │   ├── Prefabs/            # Characters/, Props/, Systems/, UI/
│   │   ├── Scenes/
│   │   │   ├── Boot.unity      # Cena de entrada: sobe os sistemas e carrega o capítulo
│   │   │   ├── Chapters/       # Cap00/ … Cap11/, Interludio/
│   │   │   ├── Locations/      # Loc01_… a Loc20_… (cenários reutilizados)
│   │   │   ├── Minigames/
│   │   │   └── Sandbox/        # Uma pasta por pessoa, para testes
│   │   ├── Scripts/
│   │   │   ├── Runtime/        # Game.Runtime.asmdef
│   │   │   ├── Editor/         # Game.Editor.asmdef
│   │   │   └── Tests/EditMode/ # Game.Tests.EditMode.asmdef
│   │   ├── Settings/           # URP assets e Volume profiles (Normal, ModoAnalise, NoiteDePaz, Memoria)
│   │   └── UI/                 # UI Toolkit (.uxml, .uss)
│   └── Plugins/                # Terceiros importados em Assets (Asset Store), fora de _Game
├── Packages/                   # manifest.json e packages-lock.json (versionados)
└── ProjectSettings/            # Versionado
```

Pastas vazias têm um `.gitkeep`, que o Unity ignora; pode apagá-lo quando a pasta ganhar conteúdo.

O que já existe dentro delas:

- `Settings/`: os assets do URP que vieram do template (`PC_RPAsset` e `PC_Renderer`, usados no PC; `Mobile_RPAsset` e `Mobile_Renderer`; `DefaultVolumeProfile`, `SampleSceneProfile` e `UniversalRenderPipelineGlobalSettings`). Os Volume profiles do jogo ainda não foram criados.
- `Input/GameControls.inputactions`: asset de actions do projeto (Project Settings → Input System). **Ainda tem as actions do template** (Move, Look, Attack, Jump…); as do jogo estão em [`controles.md`](../design/controles.md).
- `Scenes/Boot.unity`: vazia, única cena do build.
- Assemblies: `Game.Runtime` (código do jogo); `Game.Editor` (só Editor, referencia `Game.Runtime`); `Game.Tests.EditMode` (referencia os dois e o Test Runner, só compila com `UNITY_INCLUDE_TESTS`). Script fora dessas pastas cai no `Assembly-CSharp` e não é visto pelos testes.

Nomes de arquivos: [`convencoes.md`](../producao/convencoes.md#nomes-no-unity). Código no namespace `Game.<Área>` (`Game.Story`, `Game.Save`).

## Sistemas núcleo

### Estado da história (flags): MEC-12, MEC-29

- `StoryState` em C# puro (sem `MonoBehaviour`), testável no EditMode.
- Valores guardados **por tipo**: `bool`, `int` e `string` em coleções separadas, mais `quadro_ligacoes` (lista de pares). Nada de `object`: com `object`, um `int` volta do JSON como `long` ou `double`.
- Catálogo de flags (nome e tipo) espelhando [`escolhas-e-flags.md`](../design/escolhas-e-flags.md). Nome desconhecido ou tipo errado é erro no Editor e em build de desenvolvimento. Flag nova entra no doc e no catálogo no mesmo PR.

### Diálogo (Yarn Spinner): MEC-04, MEC-05

- Um `VariableStorage` próprio lê e grava no `StoryState`. `<<set $cap01_preso to "tonho">>` no Yarn é a mesma flag do C#: uma fonte só.
- O Yarn só tem bool, número e texto. Flags `int` aparecem como número no Yarn e voltam para `int` no C# (número não inteiro é erro). `quadro_ligacoes` não existe no Yarn.
- As variáveis ficam declaradas num arquivo único, `Dialogue/Flags.yarn`, espelhando o catálogo.
- Falas e rubricas vêm do PDF do roteiro. Nó: `CapXX_CenaYY_Nome`.

### Provas: MEC-08, MEC-09

- Cada prova é um ScriptableObject em `Data/Evidence/`, com id `ev_capXX_nome`. O inventário guarda os ids.
- Em aberto (D-15): hoje o mesmo fato existe como prova no inventário e como flag `capXX_prova_*`.

### Save: MEC-12

- Um arquivo JSON em `Application.persistentDataPath`, com campo `version` para migrar saves antigos quando as flags mudarem.
- Escrita atômica: grava num `.tmp` e só então troca pelo arquivo final. Um crash no meio do salvamento automático não apaga o progresso.

### Eventos

Eventos C# num ponto central: `FlagChanged`, `EvidenceCollected`, `DialogueStarted`, `DialogueFinished`, `ChoiceMade`, `MissionUpdated`, `AnalysisModeToggled`, `DissociationStarted`, `DissociationEnded`, `ChapterStarted`, `ChapterFinished`. Sistemas disparam; UI e cenas escutam.

### Cenas

- `Boot.unity` sobe os sistemas persistentes (estado, save, áudio, UI) e carrega o capítulo.
- Local e capítulo são cenas separadas, carregadas de forma aditiva. O local (`LOC-xx`) é montado uma vez e reaproveitado; a cena do capítulo traz só o daquele momento (NPCs, gatilhos, diálogo). Isso também reduz duas pessoas mexendo na mesma cena.

### Visual HD-2D e estados (GDD §8)

- Câmera em perspectiva (Cinemachine). Personagens em sprite no mundo 3D, com material *lit* para receber a luz da cena.
- Import de sprite: Filter Mode *Point*, sem compressão, sem mipmaps. Pixels por unidade e resolução de referência: definir no protótipo do M0.
- Pós-processamento por Volume: profundidade de campo (efeito miniatura), bloom, vinheta e ajuste de cor. Um Volume profile por estado: Normal, Modo Análise, Noite de paz, Memória reprimida.
- Modo Análise (MEC-07): "tudo cinza, só o sangue vermelho" não sai pronto do Volume. Precisa de Renderer Feature ou shader próprio; fazer como prova técnica no M0.

## Ferramentas de qualidade

| Ferramenta | Para quê | Onde instala | Comando | Base ou opcional |
|---|---|---|---|---|
| Gitleaks | Bloquear commit com segredo | Máquina | Hook `.githooks/pre-commit` | Base |
| Unity Test Framework | Testes de flags, save e regras de caso | Projeto (pacote padrão) | Test Runner ou `-runTests` (ver `AGENTS.md`) | Base |
| UnityYAMLMerge | Mesclar cenas e prefabs | Vem com o Unity | `git mergetool` (configurado por `setup.sh`) | Base |
| `.editorconfig` | Mesmo estilo no Rider, Visual Studio e VS Code | Projeto | Automático na IDE | Base |

Não entraram:

- **CI com GameCI (GitHub Actions):** exige licença Unity no runner, e build de Unity consome muitos minutos. Reavaliar no M1, quando houver sistema para testar.
- **Semgrep:** jogo offline, sem superfície de ataque relevante.
- **Analisadores Roslyn extras:** a IDE já cobre o básico. Reavaliar se o estilo começar a divergir.

## Pendências

- Trocar as actions do template em `GameControls.inputactions` pelas de [`controles.md`](../design/controles.md).
- Instalar o Yarn Spinner (D-17), definir o Company Name (D-18) e decidir sobre o `com.unity.collab-proxy` (D-19).
- D-15 (provas × flags) e D-16 (organização no GitHub, CODEOWNERS e proteção da `main`).
- Pixels por unidade e resolução de referência (protótipo do M0).
