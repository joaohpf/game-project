# GDD — While I Sleep

## 1. Visão em uma frase

Um detetive que não dorme investiga mortes em série numa cidade onde sempre chove, até descobrir num vídeo que o homem no orelhão é ele.

## 2. Pilares

1. **O jogador descobre sozinho.** Pista escondida não brilha, o jogo não avisa erro, não há contador de provas. Quem presta atenção é recompensado (e quem não presta paga depois).
2. **Toda escolha deixa marca.** Prender o errado tem consequência capítulos depois (jornal, morte na cela, testemunha que volta).
3. **Controle como narrativa.** Quando Daniel perde o controle, o jogador também perde: botão que não responde, som que some, cor que vai embora.
4. **Casa é o termômetro.** Cada capítulo termina em casa com a Bruna. A relação mostra o estado mental do Daniel antes de qualquer revelação.

## 3. Ficha

| Item | Definição |
|---|---|
| Gênero | Narrativo / investigação / thriller psicológico |
| Engine | Unity 6.7 LTS, URP (D-13) |
| Visual | HD-2D: cenário 3D, personagens em sprite (D-01) |
| Plataforma | PC (Windows) primeiro |
| Idioma | Português (BR) |
| Duração estimada | 5 a 7 horas |
| Público | 16+ (violência, linguagem, luto) |

## 4. Estrutura

| Parte | Capítulos | Função |
|---|---|---|
| Prólogo | Santa Aurora | Felicidade, gravidez, quarto do bebê. Única parte com sol e cor. |
| Ato 1 — O detetive | 1 a 4 + interlúdio | Casos isolados. Ensina mecânicas. Mostra Rui corrupto e Daniel instável. |
| Ato 2 — O Assassino do Orelhão | 5 a 8 | Mortes em série ligadas aos casos anteriores e ao Hospital Central. |
| Ato 3 — A verdade | 9 a 11 | Flashback da noite da perda, o vídeo, chantagem e 3 finais (o Final 3 tem duas saídas: 3a e 3b). |

Detalhe de cada cena: [`docs/roteiro/capitulos.md`](../roteiro/capitulos.md).

## 5. Loop de um capítulo de caso

```
Ligação do Rui → Cena do crime (Modo Análise) → Testemunhas
→ Suspeitos (interrogatório + provas) → [Seguir suspeito / Quadro]
→ Decisão (prender / exame / continuar) → Consequência → Volta pra casa (Bruna)
```

## 6. Mecânicas

Lista completa com regras: [`mecanicas.md`](mecanicas.md). Controles: [`controles.md`](controles.md).

## 7. Personagens e locais

[`personagens.md`](personagens.md) · [`locais.md`](locais.md)

## 8. Linguagem visual e sonora da dissociação

| Estado | Efeito |
|---|---|
| Normal (Vale Cinza) | Paleta fria, chuva constante |
| Modo Análise | Dessatura tudo, só sangue fica vermelho; pistas guiadas em amarelo |
| Gatilho emocional | Som abafa/some, câmera fecha, input pode ser ignorado |
| Memória reprimida | Cena jogável curta, sem UI |
| Noite de paz (Cap. 9, opção 2) | Cor e luz quente voltam, chuva para, pagode do prólogo ao longe |

## 9. Escopo fora (por enquanto)

- Dublagem completa (avaliar só gritos/respirações)
- Múltiplos idiomas
- Mundo aberto: cada cena é um mapa fechado
