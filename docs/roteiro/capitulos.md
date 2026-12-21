# Roteiro por capítulo (resumo de produção)

O texto completo, com todas as falas, está em [`historia-completa.pdf`](historia-completa.pdf). Este arquivo quebra cada capítulo em **cenas produzíveis**: local, mecânicas e flags. Cada cena vira uma issue/cena no Unity.

Legenda: `MEC-xx` = mecânica ([mecanicas.md](../design/mecanicas.md)) · `LOC-xx` = local ([locais.md](../design/locais.md)).

---

## Prólogo — Santa Aurora
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Cozinha: buscar a cerveja | LOC-01 | MEC-01, 02 | — |
| 2 | Sala: distintivo, celular, foto "México 2023"; pulso trava; Bruna | LOC-01 | MEC-03, 04, 05 | `cap00_bruna_resposta` |
| 3 | Quintal: churrasco, missão do gelo, "garganta do dente" | LOC-01 | MEC-06, 01 (correr) | — |
| 4 | Quarto: caixinha do teste | LOC-01 | MEC-02 | — |
| 5 | Anúncio da gravidez | LOC-01 | MEC-02 (segurar) | — |
| 6 | Quartinho: pintar 3 paredes, berço, móbile | LOC-01 | MEC-19, 20, 21 | — |
| 7 | Caixas: desmontar tudo, mudança | LOC-01 | MEC-02 | — |

## Capítulo 1 — O açougueiro da Rua 9
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Apartamento: ligação do Rui, café | LOC-02 | MEC-05, 17 | `cap01_cafe` |
| 2 | Carro com Rui | LOC-03 | MEC-04 | — |
| 3 | Cena do crime + beco | LOC-04 | MEC-07, 03, 08 | provas `cap01_prova_*` |
| 4 | Testemunhas: Dona Rosa, Márcio | LOC-04 | MEC-05, 09 | `cap01_rosa_educado` |
| 5 | Envelope do Márcio pro Rui | LOC-04 | MEC-04 | — |
| 6 | Suspeitos: Márcio, Jéferson, Tonho | LOC-09 | MEC-09, 10 | `cap01_mostrou_gancho` |
| 7 | Decisão + Finais A/B/C | LOC-09 | MEC-11 | `cap01_preso`, `cap01_preso_errado` |
| 8 | Volta pra casa 23h40 | LOC-02 | MEC-05 | `cap01_volta` |
| + | *Condicional:* jornal do preso injusto | LOC-02 | MEC-29 | requer `cap01_preso_errado` |

## Capítulo 2 — O corpo no canal
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Porto: relógio 2h17, fitinha azul, comanda, mochila oculta | LOC-05 | MEC-07, 03 | `cap02_prova_mochila` |
| 2 | Testemunhas: Seu Antero, Kelly | LOC-05 | MEC-04 | — |
| 3 | Três suspeitos; "no Mendez a gente não mexe" | LOC-09 | MEC-04 | — |
| 4 | Seguir um suspeito | LOC-06 | MEC-13 | `cap02_seguiu`, `cap02_visto_seguindo` |
| 5 | Interrogatórios; Daniel agarra Matias | LOC-09 | MEC-09, 25, 26 | `cap02_prova_fitinha` |
| 6 | Decisão | LOC-09 | MEC-11 | `cap02_preso` |
| 7 | Volta: Bruna, Dona Cida bate na parede | LOC-02 | MEC-04 | — |

## Interlúdio — A casa da Rua das Acácias
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Negociação com Gabriel (tempo) | LOC-07 | MEC-05 (tempo) | `int_negociacao` |
| 2 | Massagem cardíaca na Letícia | LOC-07 | MEC-22, 25 | — |
| 3 | Quatro meses depois: manchete + Dra. Helena | LOC-08 | MEC-30 | `int_sono` |

## Capítulo 3 — O pai que sumiu
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Volta ao trabalho | LOC-09 | MEC-04 | — |
| 2 | Apartamento da Jéssica | LOC-10 | MEC-07 | `cap03_promessa_jessica` |
| 3 | Nestor, o agiota | LOC-11 | MEC-04 | — |
| 4 | Diego, o amigo | — | MEC-04 | — |
| 5 | Casa da Dona Lurdes (explorar) | LOC-12 | MEC-01, 03 | `cap03_pegou_cartao` |
| 6 | Seguir Dona Lurdes | LOC-06 | MEC-13 | `cap03_visto_seguindo` |
| 7 | Pensão: Rafael; som some | LOC-13 | MEC-26 | — |
| 8 | Escada: prender / deixar / vender | LOC-13 | MEC-11 | `cap03_destino_rafael` |
| 9 | Em casa: ligação da Jéssica | LOC-02 | MEC-17 | `cap03_atendeu_jessica` |

## Capítulo 4 — A clínica da Avenida Leste
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Recepção: cheiro de álcool, Everton | LOC-14 | MEC-26 | — |
| 2 | Recepcionista Rose | LOC-14 | MEC-04 | — |
| 3 | Enfermeiro Marcos | LOC-14 | MEC-04 | — |
| 4 | Arquivo com tempo (Rui se joga no chão) | LOC-14 | MEC-15, 16 | `cap04_prova_*` |
| 5 | Dr. Brandão; envelope pro Rui | LOC-14 | MEC-09, 26 | `cap04_brandao_reacao` |
| 6 | Arquivamento; Everton | LOC-09 | MEC-05 | `cap04_resposta_everton` |
| 7 | Noite: insônia, coração disparado | LOC-02 | MEC-04 | — |

## Capítulo 5 — O primeiro
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Manhã: botas sumidas (pista visual na área de serviço) | LOC-02 | MEC-28, 01 | — |
| 2 | Rodoviária: Marina, costelas | LOC-15 | MEC-07 | — |
| 3 | Ninguém viu | LOC-15 | MEC-04 | — |
| 4 | Pegadas até o orelhão (oculta) | LOC-15 | MEC-07, 14 | `cap05_seguiu_pegadas` |
| 5 | Paulo e Jonas | LOC-09 | MEC-09 | — |
| 6 | Sexta: Dra. Helena | LOC-08 | MEC-30 | — |
| 7 | Decisão | LOC-09 | MEC-11 | `cap05_preso` |
| 8 | Jantar com Bruna | LOC-02 | — | — |

## Capítulo 6 — O segundo
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Notícia do Marcos; chamada perdida no celular | LOC-09 | MEC-28, 17 | `cap06_viu_chamada_marcos` |
| 2 | Estacionamento do Hospital Central | LOC-16 | MEC-07 | — |
| 3 | Aline, a esposa | — | MEC-05 | `cap06_resposta_aline` |
| 4 | Quadro: ligar os casos; "Orelhão" | LOC-09 | MEC-14 | `quadro_ligacoes` |
| 5 | Brandão, Everton, Paulo | LOC-09 | MEC-09 | — |
| 6 | Decisão | LOC-09 | MEC-11 | `cap06_preso` |
| 7 | Em casa; Dona Cida reclama da TV | LOC-02 | — | — |

## Capítulo 7 — O terceiro
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Porta do hospital: casal com bebê (sem destaque) | LOC-16, 03 | — | `cap07_viu_familia_hospital` |
| 2 | Manhã: "Cê levantou essa noite?" | LOC-02 | MEC-28 | — |
| 3 | Rua atrás da farmácia: Caio | LOC-17 | MEC-07 | — |
| 4 | Renata e o bebê; som some | — | MEC-05, 26 | `cap07_renata` |
| 5 | Quadro: "Assassino do Orelhão" | LOC-09 | MEC-14 | — |
| 6 | Dra. Helena: "Fala dele no presente" | LOC-08 | MEC-30 | — |
| 7 | Caixa "Quarto do bebê" | LOC-02 | MEC-05 | `cap07_sentou_bruna` |

## Capítulo 8 — O que voltou
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Rafael voltou e morreu | LOC-09 | MEC-28 | — |
| 2 | Beco: pulseira de maternidade, passagem cancelada | LOC-18 | MEC-07 | — |
| 3 | Jéssica | LOC-10 | MEC-04 | condicional `cap03_*` |
| 4 | Dona Nair: "uma voz tipo a sua" | — | MEC-04 | — |
| 5 | Carro: Rui quieto | LOC-03 | — | — |
| 6 | Nestor e Diego; decisão | LOC-11 | MEC-09, 11 | `cap08_preso` |
| 7 | Rui visita; conversa ouvida da cozinha | LOC-02 | câmera fixa | — |
| 8 | Daniel confere a tranca duas vezes | LOC-02 | — | — |

## Capítulo 9 — A vizinha
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Hospital: Dona Cida na fila | LOC-16 | — | — |
| 2 | Manhã: sirene, Dona Cida | LOC-02 | MEC-28 | — |
| 3 | Esquina: mão esquerda por cima | LOC-19 | MEC-07 | — |
| 4 | Síndico e filho | — | MEC-04 | — |
| 5 | Hospital: livro da portaria (assinatura do Daniel) | LOC-16 | MEC-18 | `cap09_viu_assinatura` |
| 6 | Decisão | LOC-09 | MEC-11 | `cap09_preso` |
| 7 | Bruna tranca a porta | LOC-02 | — | — |
| 8 | "Aquele dia" + **flashback jogável** (tocaia, 11 chamadas, corredor) | LOC-02, 20, 16 | MEC-24, 25 | — |
| 9 | Ligação do Rui: atender / deixar (noite de paz) | LOC-02 | MEC-27 | `cap09_atendeu_rui` |

## Capítulo 10 — O vídeo
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Galpão sem câmera | LOC-05 | — | — |
| 2 | A gravação: zoom revela Daniel | LOC-05 | MEC-18, 26 | — |
| 3 | Memórias jogáveis (massagem, 190, botas) | LOC-15, 19, 02 | MEC-22, 02 | — |
| 4 | Chantagem: 50 mil, três dias | LOC-05 | — | — |
| 5 | Carro: Bruna liga; atender no primeiro toque | LOC-03 | MEC-17 | — |

## Capítulo 11 — Três dias
| # | Cena | Local | Mecânicas | Flags |
|---|---|---|---|---|
| 1 | Jantar; terceiro dia; escolha | LOC-02 | MEC-05 | `cap11_escolha` |
| F1 | A carta (delegacia, cela, visita) | LOC-09 | narração | — |
| F2/F3 | Galpão: matar / pagar + QTE | LOC-05 | MEC-23 | `cap11_galpao`, `cap11_qte_sucesso` |
