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
| `chore/` | Infraestrutura e configuração | `chore/projeto-unity` |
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

## Nomes no Unity

| Item | Padrão | Exemplo |
|---|---|---|
| Pastas em `Assets/` | `PascalCase` | `Scenes/Chapters/Cap01/` |
| Cenas de capítulo | `CapXX_CenaYY_Nome.unity` | `Cap01_Cena03_Acougue.unity` |
| Locais | `LocXX_Nome.unity` | `Loc04_Acougue.unity` |
| Scripts C# | `PascalCase.cs`, mesmo nome da classe (o Unity exige) | `EvidenceInventory.cs` |
| Namespaces | `Game.<Área>` | `Game.Story`, `Game.Save` |
| Eventos C# | passado, `PascalCase` | `EvidenceCollected` |
| Prefabs | `PF_Nome` | `PF_Orelhao` |
| Materiais, texturas, sprites | `M_`, `T_`, `SPR_` | `M_ChaoMolhado`, `SPR_Daniel_Andando` |
| Áudio | `AMB_`, `MUS_`, `SFX_`, `VOX_` | `SFX_Algema` |
| Diálogo (Yarn) | arquivo `CapXX_CenaYY.yarn`; nó `CapXX_CenaYY_Nome` | `Cap01_Cena06_Tonho` |
| Flags | ver `docs/design/escolhas-e-flags.md` | `cap01_preso` |
| Provas (id e asset) | `ev_capXX_nome` | `ev_cap01_jaqueta` |
| Personagens (id) | `chr_nome` | `chr_rui` |

Árvore de pastas do projeto Unity: [`docs/tecnico/arquitetura.md`](../tecnico/arquitetura.md#pastas).
