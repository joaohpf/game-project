# Fluxo de trabalho

1. **Pegue uma issue** do milestone atual (coluna *A fazer*). Atribua a você.
2. **Crie a branch** com o prefixo certo (`docs/producao/convencoes.md`).
3. **Trave o que vai editar:** cena, arte, áudio ou modelo, com `git lfs lock <arquivo>`. `git lfs locks` mostra o que já está com outra pessoa.
4. **Trabalhe em pequenos commits**, sempre com os `.meta`.
5. **Abra um PR** para `main` usando o template. Ligue a issue com `Closes #N`.
6. **Teste** pela checklist do PR (abrir o projeto, jogar a cena, testar os ramos).
7. **Merge** com *Squash and merge*. Depois, destrave: `git lfs unlock <arquivo>`.

## Labels

| Grupo | Labels |
|---|---|
| Tipo | `sistema`, `conteudo`, `arte`, `audio`, `ui`, `bug`, `decisao`, `docs`, `infra` |
| Prioridade | `p0-critico`, `p1-alto`, `p2-medio`, `p3-baixo` |
| Capítulo | `cap-00-prologo`, `cap-01` … `cap-11`, `interludio` |
| Estado | `bloqueado`, `precisa-teste` |

## Trabalhando com IA

`AGENTS.md` na raiz tem as regras para qualquer IA (Claude Code, Codex, OMP, Antigravity); o `CLAUDE.md` só importa ele. Ao pedir uma cena, cite a issue e o capítulo; a IA deve seguir `escolhas-e-flags.md` e as convenções.
