# While I Sleep *(título provisório)*

Jogo narrativo de investigação feito em **Unity**, com visual **HD-2D** (cenário 3D, personagens em sprite). O jogador vive Daniel Rocha, um detetive que se muda para Vale Cinza depois de uma perda e investiga uma série de mortes ligadas a um orelhão. Aos poucos ele descobre que o assassino é ele mesmo.

> Status: **pré-produção**. Roteiro fechado (Prólogo + 11 capítulos + interlúdio). Engine, visual, diálogo e versionamento decididos; o projeto Unity ainda vai ser criado ([passo a passo](docs/equipe/onboarding.md#criar-o-projeto-unity-uma-vez)).

## Estrutura do repositório

```
.
├── AGENTS.md                # Regras para IA e equipe (CLAUDE.md só importa este)
├── docs/                    # Toda a documentação de produção
│   ├── roteiro/             # Roteiro original (PDF) e resumo por capítulo
│   ├── design/              # GDD, mecânicas, controles, escolhas e flags
│   ├── producao/            # Roadmap, decisões, convenções, fluxo de trabalho
│   ├── tecnico/             # Arquitetura Unity: pastas, sistemas, ferramentas
│   ├── equipe/              # Onboarding: preparar a máquina
│   ├── arte/                # Direção de arte e lista de assets
│   └── audio/               # Direção de áudio e lista de sons
├── game/                    # Projeto Unity (abrir pelo Unity Hub)
├── .ferramentas/setup.sh    # Prepara o clone: Git LFS, hooks, merge de cenas
├── .githooks/               # commit-msg, pre-commit (Gitleaks) e hooks do Git LFS
└── .github/                 # Templates de issue e PR
```

## Por onde começar

| Quero... | Leia |
|---|---|
| Preparar minha máquina | [`docs/equipe/onboarding.md`](docs/equipe/onboarding.md) |
| Entender o jogo | [`docs/design/gdd.md`](docs/design/gdd.md) |
| Ver a história capítulo a capítulo | [`docs/roteiro/capitulos.md`](docs/roteiro/capitulos.md) |
| Saber o que cada escolha muda | [`docs/design/escolhas-e-flags.md`](docs/design/escolhas-e-flags.md) |
| Entender o código e as pastas do Unity | [`docs/tecnico/arquitetura.md`](docs/tecnico/arquitetura.md) |
| Saber o que fazer agora | [`docs/producao/roadmap.md`](docs/producao/roadmap.md) e as [Issues](../../issues) |
| Ver o que ainda falta decidir | [`docs/producao/decisoes.md`](docs/producao/decisoes.md) |
| Contribuir | [`CONTRIBUTING.md`](CONTRIBUTING.md) |

## Rodando o projeto

1. Prepare a máquina: Git LFS, Unity 6.7 LTS e `bash .ferramentas/setup.sh` ([onboarding](docs/equipe/onboarding.md)).
2. Unity Hub → **Add** → pasta `game/`.
3. Abra `Assets/_Game/Scenes/Boot.unity` e aperte **Play**.

## Autor

João Henrique Porfirio Firmiano · [GitHub](https://github.com/joaohpf) · [LinkedIn](https://linkedin.com/in/joaohpf)
