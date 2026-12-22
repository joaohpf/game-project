# Escolhas e flags

Fonte única da verdade sobre **o que o jogo precisa lembrar**. Toda flag vive no estado da história (`StoryState`, ver [`arquitetura.md`](../tecnico/arquitetura.md)) com o nome exato desta tabela. No Yarn Spinner, a flag é a variável de mesmo nome com `$` (`$cap01_preso`).

Convenção: `capXX_assunto` em `snake_case`. Prólogo = `cap00`, Interlúdio = `int`.
Tipos: `bool`, `int` (índice da opção, começando em 1) ou `String` (um dos valores listados na linha da flag, em minúsculas: `tonho`, `dna`, `nenhum`, `galpao`…; não é o id `chr_nome` de [`convencoes.md`](../producao/convencoes.md#nomes-no-unity)).

## Prólogo

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap00_bruna_resposta` | int 1–3 | Escolha após "Olha a boca!" | Ramo de diálogo; 3 = fala extra "Quer dizer, tava, até agora." |

## Capítulo 1 — O açougueiro da Rua 9

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap01_cafe` | int 1–2 | Comer ou não antes de sair | Fala da Bruna |
| `cap01_rosa_educado` | bool | Escolha com Dona Rosa | `false`: Rui precisa comprar 6 pães |
| `cap01_prova_gancho` | bool | Examinar gancho vazio | Necessária p/ confissão no Final B |
| `cap01_prova_bota` | bool | Marca de bota na serragem | Necessária p/ confissão no Final B |
| `cap01_prova_mao_beco` | bool | Mão de sangue no beco | — |
| `cap01_prova_jaqueta` | bool | **Pista oculta** no portão | Libera "Pedir DNA" |
| `cap01_mostrou_gancho` | bool | TAB no interrogatório do Tonho | Final B |
| `cap01_preso` | String | `marcio` / `jeferson` / `tonho` / `dna` | Define final A/B/C |
| `cap01_preso_errado` | bool | Final C ou Final B sem provas | Libera cena do jornal (capítulo futuro) |
| `cap01_volta` | int 1–3 | Escolha com Bruna | Fala; 2 = Rui liga |

## Capítulo 2 — O corpo no canal

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap02_prova_mochila` | bool | **Pista oculta** sob a marca de pneu | Digital no zíper → confissão direta |
| `cap02_seguiu` | String | `mendez` / `thiago` / `matias` | O que o jogador vê |
| `cap02_visto_seguindo` | bool | Furtividade | Matias foge; não vê a fitinha |
| `cap02_viu_rui_envelope` | bool | Seguiu Mendez | Corrupção do Rui (pista narrativa) |
| `cap02_prova_fitinha` | bool | Notou falta da fitinha | Confissão sem mochila |
| `cap02_preso` | String | `matias` / `thiago` / `mendez` | Consequência (filha do Thiago, ameaça do Mendez) |

## Interlúdio — A casa da Rua das Acácias

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `int_negociacao` | int 1–3 | Escolha com tempo | Muda a conversa; todas terminam em tiro |
| `int_sono` | int 1–3 | Dra. Helena | Fala |

## Capítulo 3 — O pai que sumiu

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap03_promessa_jessica` | int 1–2 | "Vou achar ele" / "Ainda não sei" | Fala |
| `cap03_pegou_cartao` | bool | Cartão da Pensão Aurora | Plano B se for visto seguindo Lurdes |
| `cap03_visto_seguindo` | bool | Furtividade | Sem cartão = caso arquivado |
| `cap03_achou_rafael` | bool | Derivada | — |
| `cap03_destino_rafael` | String | `preso` / `livre` / `vendido` | `vendido`: fala extra da Jéssica no Cap. 8; dinheiro no bolso do Daniel |
| `cap03_atendeu_jessica` | bool | Celular em casa | Fala da Jéssica no Cap. 8 ("Eu te liguei um monte") |

## Capítulo 4 — A clínica

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap04_prova_folha` | bool | Arquivo com tempo | Se `false`, Brandão manda cesta pra delegacia |
| `cap04_prova_comanda` | bool | Arquivo | — |
| `cap04_brandao_reacao` | int 1–3 | Sair / encarar / bater na mesa | Fala |
| `cap04_resposta_everton` | int 1–2 | "Arquivaram" / "Ainda tô vendo" | Fala |

## Capítulo 5 — O primeiro

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap05_seguiu_pegadas` | bool | **Pista oculta** | Libera ligar pegadas ↔ orelhão no quadro |
| `cap05_preso` | String | `paulo` / `jonas` / `nenhum` | "Caso resolvido" falso |

## Capítulo 6 — O segundo

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap06_viu_chamada_marcos` | bool | Abrir histórico do celular | Pista narrativa |
| `cap06_resposta_aline` | int 1–2 | "Vou" / "Vou tentar" | Fala |
| `cap06_preso` | String | `brandao` / `everton` / `paulo` / `nenhum` | `paulo`: preso durante o Cap. 7 |
| `quadro_ligacoes` | Lista de pares | Quadro (MEC-14) | Registro livre, não valida. Só no C#; não existe no Yarn. Formato do par: definir na issue do MEC-14 |

## Capítulo 7 — O terceiro

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap07_viu_familia_hospital` | bool | Olhou o casal na Cena 1 | Reconhece o Caio na foto |
| `cap07_renata` | int 1–2 | Continuar / sair pra tomar ar | Cena com Rui na calçada |
| `cap07_sentou_bruna` | bool | Caixa "Quarto do bebê" | Fala |

## Capítulo 8 — O que voltou

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap08_preso` | String | `nestor` / `diego` / `nenhum` | Solto depois |

## Capítulo 9 — A vizinha

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap09_viu_assinatura` | bool | Zoom no livro da portaria | Pista do Daniel no hospital |
| `cap09_preso` | String | `osvaldo` / `wagner` / `nenhum` | — |
| `cap09_atendeu_rui` | bool | Ligação após o abraço | `false`: noite de paz (sol, cor, pagode) |

## Capítulo 11 — Três dias

| Flag | Tipo | Origem | Efeito |
|---|---|---|---|
| `cap11_escolha` | String | `entregar` / `galpao` | Final 1 ou galpão |
| `cap11_galpao` | String | `matar` / `pagar` | Final 2 ou 3 |
| `cap11_qte_sucesso` | bool | QTE do Final 3 | Rui morre / Daniel morre |

## Finais

| Final | Condição | Resumo |
|---|---|---|
| 1 — A carta | `cap11_escolha == "entregar"` | Daniel se entrega; carta; Bruna leva o móbile na visita |
| 2 — Vida normal | `galpao` + `matar` | Rui "transferido"; madrugada, o lado da cama vazio |
| 3a — O pagamento | `galpao` + `pagar` + QTE ok | Rui morre; orelhão toca, Daniel passa direto |
| 3b — Fim de jogo | `galpao` + `pagar` + QTE falha | Daniel morre; "Bruna chamando", sem botão para atender |

## Pontas a definir

- Onde entra a cena do **jornal** (`cap01_preso_errado`)? O roteiro diz "capítulos futuros" — ver decisão D-06.
- `cap02_preso == "mendez"`: a ameaça "Sei onde você mora" tem retorno? (D-06)
- Flags dos Caps. 5–9 que não mudam nada (prender errado) — confirmar se algum preso deveria voltar depois.
