# Changelog

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).

## [Não lançado]

### Adicionado
- Estrutura inicial do repositório, documentação de produção e esqueleto do projeto Godot.
- Infraestrutura para a equipe: Git LFS com travas, hooks (`commit-msg`, Gitleaks, Git LFS), `.ferramentas/setup.sh` e UnityYAMLMerge.
- `docs/tecnico/arquitetura.md` (Unity) e `docs/equipe/onboarding.md`.
- Projeto Unity em `game/` (6000.7.1f1, URP): pastas de `docs/tecnico/arquitetura.md`, cena `Boot.unity` vazia, assemblies `Game.Runtime`, `Game.Editor` e `Game.Tests.EditMode`, pacotes Cinemachine, Newtonsoft Json e Test Framework.
- Decisões D-17 (instalação do Yarn Spinner), D-18 (Company Name) e D-19 (`com.unity.collab-proxy`), em aberto.

### Alterado
- Engine trocada de Godot para Unity 6.7 LTS (URP), com visual HD-2D e diálogo em Yarn Spinner (D-01, D-03, D-13).
- Regras para IA e equipe em `AGENTS.md`; `CLAUDE.md` só importa esse arquivo.
- Controles descritos como actions do Input System.
- Onboarding: o passo a passo de criação do projeto virou o registro de como ele foi criado; versão exata do Unity e pacotes do Arch Linux.
- `StoryState` no lugar de `GameState` (MEC-12); tipo das flags `String` e de `quadro_ligacoes` alinhados com a arquitetura.
- README reescrito: o jogo, tecnologia, por onde começar, mapa da documentação, estrutura e roadmap.

### Removido
- Esqueleto do projeto Godot (`game/`).
