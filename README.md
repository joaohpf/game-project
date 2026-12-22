# While I Sleep *(título provisório)*

Jogo narrativo de investigação em **Unity**, com visual **HD-2D**: cenário 3D e personagens em sprite. O jogador é Daniel Rocha, detetive que se muda para Vale Cinza depois de uma perda e investiga uma série de mortes ligadas a um orelhão. Aos poucos, descobre que o assassino é ele mesmo.

> **Status: pré-produção (M0).** O roteiro está fechado: Prólogo, 11 capítulos e um interlúdio. Engine, visual, diálogo e versionamento estão decididos. O projeto Unity existe em `game/`, com pastas e assemblies, mas ainda não tem sistemas nem cenas jogáveis.

## O jogo

| | |
|---|---|
| Gênero | Narrativo, investigação, thriller psicológico |
| Plataforma | PC (Windows) primeiro |
| Idioma | Português (BR) |
| Duração estimada | 5 a 7 horas |
| Público | 16+ (violência, linguagem, luto) |

Os quatro pilares do [GDD](docs/design/gdd.md):

1. **O jogador descobre sozinho.** Pista escondida não brilha e o jogo nunca avisa o erro.
2. **Toda escolha deixa marca.** Prender o suspeito errado tem consequência capítulos depois.
3. **Controle como narrativa.** Quando Daniel perde o controle, o jogador também perde.
4. **Casa é o termômetro.** Cada capítulo termina com a Bruna e mostra o estado mental do Daniel.

## Tecnologia

| Item | Escolha |
|---|---|
| Engine | Unity 6.7 LTS (versão exata em `game/ProjectSettings/ProjectVersion.txt`) com URP |
| Diálogo | Yarn Spinner (forma de instalar em aberto, D-17) |
| Câmera e input | Cinemachine e Input System |
| Save | JSON com Newtonsoft |
| Testes | Unity Test Framework (EditMode) |
| Versionamento | Git e GitHub, com Git LFS e travas para arte, áudio, vídeo e fontes |

Detalhes e motivos: [arquitetura](docs/tecnico/arquitetura.md) e [registro de decisões](docs/producao/decisoes.md).

## Para começar

Prepare a máquina e abra o projeto pelo [onboarding](docs/equipe/onboarding.md). Depois, leia as regras do [`CONTRIBUTING.md`](CONTRIBUTING.md) e do [`AGENTS.md`](AGENTS.md), que valem para pessoas e para IA.

## Documentação

| Quero... | Leia |
|---|---|
| Entender o jogo | [GDD](docs/design/gdd.md) |
| Ver a história, capítulo a capítulo | [Capítulos](docs/roteiro/capitulos.md) (falas completas no [PDF do roteiro](docs/roteiro/historia-completa.pdf)) |
| Saber o que cada escolha muda | [Escolhas e flags](docs/design/escolhas-e-flags.md) |
| Ver mecânicas e controles | [Mecânicas](docs/design/mecanicas.md) e [controles](docs/design/controles.md) |
| Conhecer personagens e locais | [Personagens](docs/design/personagens.md) e [locais](docs/design/locais.md) |
| Entender o código e as pastas do Unity | [Arquitetura](docs/tecnico/arquitetura.md) |
| Fazer arte ou áudio | [Direção de arte](docs/arte/direcao-de-arte.md), [lista de assets](docs/arte/lista-de-assets.md) e [direção de áudio](docs/audio/direcao-de-audio.md) |
| Saber o que fazer agora | [Roadmap](docs/producao/roadmap.md) e as [Issues](../../issues) |
| Ver o que ainda falta decidir | [Decisões](docs/producao/decisoes.md) |
| Seguir o fluxo de trabalho | [Fluxo de trabalho](docs/producao/fluxo-de-trabalho.md) e [convenções](docs/producao/convencoes.md) |

## Estrutura do repositório

```
.
├── AGENTS.md              # Regras para pessoas e IA (CLAUDE.md só importa este)
├── CONTRIBUTING.md        # Como contribuir
├── CHANGELOG.md           # Mudanças por versão
├── docs/
│   ├── roteiro/           # Roteiro completo (PDF) e resumo por capítulo
│   ├── design/            # GDD, mecânicas, controles, flags, personagens e locais
│   ├── tecnico/           # Arquitetura do projeto Unity
│   ├── producao/          # Roadmap, decisões, convenções e fluxo de trabalho
│   ├── equipe/            # Onboarding
│   ├── arte/              # Direção de arte e lista de assets
│   └── audio/             # Direção de áudio e lista de sons
├── game/                  # Projeto Unity (abrir pelo Unity Hub)
│   ├── Assets/_Game/      # Todo o conteúdo do jogo: arte, áudio, dados, diálogo, cenas, scripts
│   ├── Packages/          # manifest.json e packages-lock.json
│   └── ProjectSettings/   # Configurações e versão do Unity
├── .ferramentas/setup.sh  # Prepara o clone: Git LFS, hooks e merge de cenas
├── .githooks/             # Coautor proibido, Gitleaks e hooks do Git LFS
└── .github/               # Templates de issue e de PR
```

## Roadmap

| Fase | Objetivo |
|---|---|
| **M0 · Pré-produção** (atual) | Fechar as decisões críticas e provar o HD-2D num protótipo de uma rua |
| M1 · Vertical slice | Prólogo e Cap. 1 jogáveis, com escolhas, os três finais do caso e save |
| M2 · Ato 1 | Caps. 2 a 4 e Interlúdio |
| M3 · Ato 2 | Caps. 5 a 8 |
| M4 · Ato 3 | Caps. 9 a 11 e todos os finais |
| M5 · Lançamento | Polimento, QA e build Windows publicada |

Critérios de cada fase e ordem de trabalho: [roadmap](docs/producao/roadmap.md).
