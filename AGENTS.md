# Instruções para a IA e para a equipe

**While I Sleep** (título provisório): jogo narrativo de investigação em **Unity 6.7 LTS (URP) / C#**, visual **HD-2D**, em português (BR). Equipe de 4 pessoas. Projeto Unity em `game/`, documentação em `docs/`.

## Antes de escrever qualquer cena ou sistema

- Roteiro: `docs/roteiro/capitulos.md` (resumo) e `docs/roteiro/historia-completa.pdf` (falas completas). **Não invente falas**: use as do roteiro.
- Flags: `docs/design/escolhas-e-flags.md` é a fonte da verdade. Use os nomes exatos, no C# e no Yarn (`$cap01_preso`).
- Mecânicas: `docs/design/mecanicas.md` (IDs `MEC-xx`). Controles: `docs/design/controles.md`.
- Arquitetura, pastas e sistemas do Unity: `docs/tecnico/arquitetura.md`.
- Decisões em aberto: `docs/producao/decisoes.md`. Se a tarefa depende de uma decisão aberta, pergunte antes.

## Regras do jogo

- Pistas ocultas nunca brilham; o jogo nunca avisa erro do jogador (pilar 1 do GDD).
- Edite só o que foi pedido. Marque o que for suposição sua; decisão é do dono.

## Regras do Unity

- Todo arquivo e pasta em `game/Assets/` tem um `.meta`, e os dois entram juntos no commit. Arquivo criado fora do Editor só vai para o commit depois que o Unity gerar o `.meta`.
- Não edite à mão `.unity`, `.prefab`, `.asset` nem `.meta`: mude pelo Editor.
- Arquivo travado por outra pessoa (`git lfs locks`) não se edita. Cena em que você vai mexer: `git lfs lock` antes (`docs/producao/fluxo-de-trabalho.md`).
- Use a versão exata do Unity de `game/ProjectSettings/ProjectVersion.txt`. Atualizar o Unity ou pacotes (`game/Packages/manifest.json`) exige decisão registrada.

## Regras de Git

1. Commits em português, Conventional Commits (`docs/producao/convencoes.md`), uma mudança lógica por commit. **Proibido coautor**: nenhuma linha `Co-authored-by` nem rodapé de autoria de IA. O hook `commit-msg` bloqueia.
2. A IA só faz commit, `push`, `pull` ou `merge` quando a pessoa pedir explicitamente. Nada entra na `main` sem PR (`docs/producao/fluxo-de-trabalho.md`).
3. Nunca contorne as proteções: nada de `--no-verify`, mudar `core.hooksPath`, editar ou apagar os hooks de `.githooks/`, `push --force`, `reset --hard`, `clean -fd`, `branch -D` ou reescrita de histórico sem pedido explícito. Hook bloqueou? Pare e avise; não procure outro caminho.
4. Segredos (chaves de Steam, analytics, tokens) nunca entram no git; `.env` fica fora. O hook `pre-commit` roda o Gitleaks quando ele está instalado.
5. Imagem, modelo, áudio, vídeo e fonte vão pelo Git LFS (`.gitattributes`). Mudar esses padrões é decisão da equipe.

Máquina nova: `bash .ferramentas/setup.sh` (guia em `docs/equipe/onboarding.md`).

## Comandos

- **Abrir:** Unity Hub → Add → pasta `game/`. Cena de entrada: `Assets/_Game/Scenes/Boot.unity`.
- **Editor pela linha de comando (`<Unity>`):** no Linux, `~/Unity/Hub/Editor/<versão>/Editor/Unity`; a versão está em `game/ProjectSettings/ProjectVersion.txt`.
- **Testar (EditMode):** no Editor, Window → General → Test Runner. Linha de comando:
  `<Unity> -batchmode -nographics -projectPath game -runTests -testPlatform EditMode -testResults game/Logs/testes-editmode.xml`
- Antes de dizer que terminou, rode o teste que cobre a mudança.

## Geral

- Responda e escreva em português do Brasil. Código (classes, métodos, variáveis) em inglês; comentários em português.
