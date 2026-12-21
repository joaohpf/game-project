# While I Sleep *(título provisório)*

Jogo narrativo de investigação feito em **Godot 4**. O jogador vive Daniel Rocha, um detetive que se muda para Vale Cinza depois de uma perda e investiga uma série de mortes ligadas a um orelhão. Aos poucos ele descobre que o assassino é ele mesmo.

> Status: **pré-produção**. Roteiro fechado (Prólogo + 11 capítulos + interlúdio), sistemas e arte ainda não começaram.

## Estrutura do repositório

```
.
├── docs/                    # Toda a documentação de produção
│   ├── roteiro/             # Roteiro original (PDF) e resumo por capítulo
│   ├── design/              # GDD, mecânicas, controles, escolhas e flags
│   ├── producao/            # Roadmap, decisões, convenções, fluxo de trabalho
│   ├── arte/                # Direção de arte e lista de assets
│   └── audio/               # Direção de áudio e lista de sons
├── game/                    # Projeto Godot (abrir game/project.godot)
│   ├── autoload/            # Singletons (estado do jogo, eventos)
│   ├── scenes/              # Cenas: capítulos, locais, personagens, UI, minigames
│   ├── scripts/             # Sistemas e componentes reutilizáveis
│   ├── data/                # Diálogos, provas e casos (dados, não código)
│   ├── assets/              # Sprites, modelos, texturas, áudio, vídeo
│   └── addons/              # Plugins de terceiros
└── .github/                 # Templates de issue e PR
```

## Por onde começar

| Quero... | Leia |
|---|---|
| Entender o jogo | [`docs/design/gdd.md`](docs/design/gdd.md) |
| Ver a história capítulo a capítulo | [`docs/roteiro/capitulos.md`](docs/roteiro/capitulos.md) |
| Saber o que cada escolha muda | [`docs/design/escolhas-e-flags.md`](docs/design/escolhas-e-flags.md) |
| Saber o que fazer agora | [`docs/producao/roadmap.md`](docs/producao/roadmap.md) e as [Issues](../../issues) |
| Ver o que ainda falta decidir | [`docs/producao/decisoes.md`](docs/producao/decisoes.md) |
| Contribuir | [`CONTRIBUTING.md`](CONTRIBUTING.md) |

## Rodando o projeto

1. Instale o [Godot 4](https://godotengine.org/download) (versão padrão: ver `docs/producao/decisoes.md`).
2. Abra o Godot → **Importar** → selecione `game/project.godot`.
3. Aperte **F5**.

## Autor

João Henrique Porfirio Firmiano · [GitHub](https://github.com/joaohpf) · [LinkedIn](https://linkedin.com/in/joaohpf)
