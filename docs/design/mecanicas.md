# Mecânicas

Cada mecânica tem um ID (`MEC-xx`) usado nas issues e no roadmap. A coluna **1º uso** indica onde ela precisa estar pronta.

## Núcleo (obrigatório para o vertical slice)

| ID | Mecânica | Regras | 1º uso |
|---|---|---|---|
| MEC-01 | Movimento | WASD andar, Shift correr. Sem pulo. | Prólogo |
| MEC-02 | Interação | `E` toque = ação; `E` segurado = ação contínua (agarrar, abraçar, mostrar). | Prólogo |
| MEC-03 | Examinar objeto | `F` abre o objeto em close; mouse gira; `E` guarda (vira prova se for pista). Objetos examináveis têm brilho leve **só fora de investigação**. | Prólogo |
| MEC-04 | Diálogo | Falas com nome, rubrica opcional (ex: "baixinho"). Suporta falas condicionais por flag. | Prólogo |
| MEC-05 | Escolhas | 2–4 opções. Algumas com **tempo** (Interlúdio). Toda escolha grava flag. | Prólogo |
| MEC-06 | Missões | Texto "MISSÃO: ..." com contador opcional (ex: 0/3 paredes). Sem marcador no mapa. | Prólogo |
| MEC-07 | Modo Análise | `Q` segurado: cor some, som abafa, sangue vermelho, câmera gira pela cena. Pistas **guiadas** acendem em amarelo; pistas **ocultas** não acendem nunca. | Cap. 1 |
| MEC-08 | Inventário de provas | Provas guardadas com `E`. Sem contador de "pistas encontradas". | Cap. 1 |
| MEC-09 | Interrogatório | `1 2 3` perguntas; `TAB` mostrar prova (só as que o jogador achou). Respostas mudam conforme a prova. | Cap. 1 |
| MEC-10 | Algema / prender | Liberada desde o início: pode prender qualquer suspeito a qualquer hora. Prender encerra a investigação. | Cap. 1 |
| MEC-11 | Decisão de caso | Escolha final do caso (prender X, pedir exame, continuar investigando). | Cap. 1 |
| MEC-12 | Save / flags | Salvamento automático por cena; escolhas no `StoryState` e provas no inventário (D-15). | Prólogo |

## Investigação avançada

| ID | Mecânica | Regras | 1º uso |
|---|---|---|---|
| MEC-13 | Seguir suspeito | `Ctrl` abaixar, `E` esconder. Cone/raio de visão do NPC; perto demais = visto e o NPC muda de comportamento. | Cap. 2 |
| MEC-14 | Quadro de investigação | Clique e arrastar para ligar peças. Aceita ligação errada e **não avisa**. Peças novas entram por roteiro. | Cap. 5/6 |
| MEC-15 | Busca com tempo | Gavetas com `F` enquanto o tempo corre (Rui distraindo). | Cap. 4 |
| MEC-16 | Fotografar | `E` fotografa documento; foto vira prova (mas pode ser inválida juridicamente). | Cap. 4 |
| MEC-17 | Celular | Pode ser aberto a qualquer momento; histórico de chamadas e mensagens. Nada avisa quando há algo novo. | Prólogo / Cap. 6 |
| MEC-18 | Zoom em documento/vídeo | Mouse aproxima; `E` segurado melhora a imagem aos poucos. | Cap. 9 / 10 |

## Minigames de ação/vida

| ID | Mecânica | Regras | 1º uso |
|---|---|---|---|
| MEC-19 | Pintar parede | Clique no balde molha o rolo; arrastar pinta; progresso por parede. | Prólogo |
| MEC-20 | Montar berço | Pegar peça, encaixar com mouse, segurar clique e girar para parafusar. Pode montar errado (grade cai). | Prólogo |
| MEC-21 | Empurrar móvel | `E` segurado agarra, WASD empurra. | Prólogo |
| MEC-22 | Massagem cardíaca | `Espaço` no ritmo. Resultado é roteirizado (nunca salva). Só avança quando o jogador **solta**. | Interlúdio |
| MEC-23 | QTE | "Aperte E rápido": barra cai se parar. Sucesso/falha mudam o final. | Cap. 11 |
| MEC-24 | Binóculo / anotar placa | `F` binóculo, `E` anotar. | Cap. 9 (flashback) |

## Sistemas de narrativa/estado

| ID | Mecânica | Regras | 1º uso |
|---|---|---|---|
| MEC-25 | Input negado | Ação mostrada mas ignorada (ex: "Soltar" não solta; não existe botão "atender"). | Cap. 2 |
| MEC-26 | Dissociação (áudio/visual) | Som some, câmera fecha, pode sobrepor qualquer cena. Controlado por evento. | Cap. 2 |
| MEC-27 | Clima e cor dinâmicos | Chuva/sol, saturação e temperatura de luz controlados por cena. | Prólogo / Cap. 9 |
| MEC-28 | Cartelas | "Na tela: Primeira morte. Dia 1." / "Fim do Capítulo X." | Cap. 1 |
| MEC-29 | Cena condicional | Cenas extras que só aparecem com certas flags (jornal do preso injusto, falas extras). | Cap. 1 |
| MEC-30 | Sessão de terapia | Diálogo com Dra. Helena; ela anota (texto visível para o jogador). Frequência sobe com o tempo. | Interlúdio |
