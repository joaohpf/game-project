# Fluxo de trabalho

1. **Pegue uma issue** do milestone atual (coluna *A fazer*). Atribua a você.
2. **Crie a branch** com o prefixo certo (`docs/producao/convencoes.md`).
3. **Trabalhe em pequenos commits.**
4. **Abra um PR** para `main` usando o template. Ligue a issue com `Closes #N`.
5. **Teste** pela checklist do PR (abrir o projeto, jogar a cena, testar os ramos).
6. **Merge** com *Squash and merge*.

## Labels

| Grupo | Labels |
|---|---|
| Tipo | `sistema`, `conteudo`, `arte`, `audio`, `ui`, `bug`, `decisao`, `docs`, `infra` |
| Prioridade | `p0-critico`, `p1-alto`, `p2-medio`, `p3-baixo` |
| Capítulo | `cap-00-prologo`, `cap-01` … `cap-11`, `interludio` |
| Estado | `bloqueado`, `precisa-teste` |

## Trabalhando com Claude

O arquivo `CLAUDE.md` na raiz dá contexto do projeto para o Claude (Claude Code ou chat com o repositório). Ao pedir uma cena, cite a issue e o capítulo; o Claude deve seguir `escolhas-e-flags.md` e as convenções.
