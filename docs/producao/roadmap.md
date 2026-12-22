# Roadmap

Cada fase é um **Milestone** no GitHub. As tarefas estão nas Issues, com labels de tipo, área e capítulo.

| Fase | Milestone | Objetivo | Pronto quando... |
|---|---|---|---|
| 0 | **M0 · Pré-produção** | Fechar decisões e provar o estilo | Todas as decisões `D-xx` críticas fechadas; protótipo de 1 rua no estilo final rodando |
| 1 | **M1 · Vertical slice (Prólogo + Cap. 1)** | Jogo jogável do começo ao fim do Cap. 1 com sistemas núcleo | Dá pra jogar Prólogo + Cap. 1 inteiros, com escolhas e os 3 finais do caso, salvando |
| 2 | **M2 · Ato 1 (Caps. 2–4 + Interlúdio)** | Furtividade, input negado, dissociação, terapia, busca com tempo | Caps. 2, Interlúdio, 3 e 4 jogáveis |
| 3 | **M3 · Ato 2 (Caps. 5–8)** | Quadro de investigação, série de mortes, ecos das escolhas | Caps. 5–8 jogáveis; flags do Ato 1 aparecendo |
| 4 | **M4 · Ato 3 (Caps. 9–11 + finais)** | Flashback, vídeo, QTE, finais 1, 2, 3a e 3b | Jogo completo do início ao fim |
| 5 | **M5 · Polimento e lançamento** | Áudio final, arte final, QA, build, página do jogo | Build Windows estável publicada (itch.io/Steam) |

## Ordem de trabalho recomendada

1. **Decisões primeiro** (M0). Engine, visual e diálogo já fechados (D-13, D-01, D-03) e projeto Unity criado (2026-12-21). Falta provar o HD-2D no Unity: câmera, Modo Análise e examinar objeto, no protótipo de 1 rua.
2. **Sistemas antes de conteúdo.** Diálogo + escolhas + flags + save precisam existir antes de montar cenas no Unity.
3. **Cinza antes de arte.** Cada capítulo é montado com blocos (greybox), testado e só depois recebe arte.
4. **Um capítulo fechado por vez.** Não abrir o Cap. N+1 antes do Cap. N estar jogável de ponta a ponta.

## Definição de pronto (para qualquer cena)

- [ ] Jogável do começo ao fim sem travar
- [ ] Todas as falas do roteiro presentes (conferidas com o PDF)
- [ ] Flags gravadas conforme `docs/design/escolhas-e-flags.md`
- [ ] Ramos testados (cada opção de escolha pelo menos uma vez)
- [ ] Sem placeholders de texto ("TODO", "lorem")
