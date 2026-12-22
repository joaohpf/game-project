# Changelog

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).

## [Não lançado]

### Adicionado
- Estrutura inicial do repositório, documentação de produção e esqueleto do projeto Godot.
- Infraestrutura para a equipe: Git LFS com travas, hooks (`commit-msg`, Gitleaks, Git LFS), `.ferramentas/setup.sh` e UnityYAMLMerge.
- `docs/tecnico/arquitetura.md` (Unity) e `docs/equipe/onboarding.md`.

### Alterado
- Engine trocada de Godot para Unity 6.7 LTS (URP), com visual HD-2D e diálogo em Yarn Spinner (D-01, D-03, D-13).
- Regras para IA e equipe em `AGENTS.md`; `CLAUDE.md` só importa esse arquivo.
- Controles descritos como actions do Input System.

### Removido
- Esqueleto do projeto Godot (`game/`).
