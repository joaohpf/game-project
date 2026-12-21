# Convenções

## Branches

| Prefixo | Uso | Exemplo |
|---|---|---|
| `main` | Sempre jogável. Só recebe merge por PR. | — |
| `feat/` | Sistema ou mecânica nova | `feat/modo-analise` |
| `cap/` | Conteúdo de capítulo/cena | `cap/01-cena-do-crime` |
| `art/` | Arte | `art/apartamento-greybox` |
| `audio/` | Áudio | `audio/chuva-ambiente` |
| `fix/` | Correção | `fix/save-perde-flag` |
| `docs/` | Documentação | `docs/flags-cap05` |

## Commits

Formato [Conventional Commits](https://www.conventionalcommits.org/pt-br/), em português:

```
tipo(escopo): descrição curta no imperativo

feat(dialogo): adicionar escolhas com tempo
fix(cap01): corrigir confissão do Tonho sem provas
docs(flags): mapear flags do capítulo 6
art(loc-04): greybox do açougue
```

Tipos: `feat`, `fix`, `docs`, `art`, `audio`, `refactor`, `chore`, `test`.
Sem linha `Co-Authored-By` nos commits.

## Nomes de arquivos (Godot)

| Item | Padrão | Exemplo |
|---|---|---|
| Pastas e arquivos | `snake_case` | `cena_do_crime.tscn` |
| Cenas de capítulo | `capXX_cenaYY_nome.tscn` | `cap01_cena03_acougue.tscn` |
| Locais | `loc_XX_nome.tscn` | `loc_04_acougue.tscn` |
| Scripts | mesmo nome da cena | `cap01_cena03_acougue.gd` |
| Classes (`class_name`) | `PascalCase` | `EvidenceItem` |
| Sinais | passado, `snake_case` | `evidence_collected` |
| Flags | ver `docs/design/escolhas-e-flags.md` | `cap01_preso` |
| Provas | `ev_capXX_nome` | `ev_cap01_jaqueta` |
| Personagens | `chr_nome` | `chr_rui` |

## Estrutura de `game/`

```
game/
├── autoload/        # GameState (flags, save), Events (sinais globais)
├── scenes/
│   ├── chapters/    # capXX/ — uma pasta por capítulo
│   ├── locations/   # loc_XX — cenários reutilizáveis
│   ├── characters/  # chr_nome
│   ├── minigames/   # pintar, berço, massagem, QTE...
│   └── ui/          # HUD, diálogo, celular, provas, quadro
├── scripts/
│   ├── systems/     # analise, interrogatorio, furtividade, quadro...
│   ├── components/  # Interactable, Examinable, Evidence...
│   └── ui/
├── data/
│   ├── dialogue/    # falas por capítulo
│   ├── evidence/    # definição das provas
│   └── cases/       # suspeitos, culpado, condições de confissão
└── assets/
```
