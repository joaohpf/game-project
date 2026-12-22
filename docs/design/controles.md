# Controles (teclado e mouse)

Actions do **Input System** do Unity, no asset `Assets/_Game/Input/GameControls.inputactions`. Action Map `Gameplay` para jogar; `UI` para menus.

> Hoje o asset ainda tem as actions do template do Unity (Move, Look, Attack, Jump…). A tabela abaixo é o alvo; a troca é pendência da [arquitetura](../tecnico/arquitetura.md#pendências).

| Tecla | Ação | Action (Input System) |
|---|---|---|
| W A S D | Andar / empurrar | `Move` (Vector2) |
| Shift | Correr | `Run` |
| Ctrl | Abaixar | `Crouch` |
| E (toque) | Interagir / pegar / guardar / atender | `Interact` |
| E (segurar) | Agarrar, abraçar, mostrar, melhorar imagem | `InteractHold` (interação *Hold*) |
| F | Examinar / procurar / binóculo | `Examine` |
| Q (segurar) | Modo Análise | `AnalysisMode` |
| 1 2 3 4 | Perguntas no interrogatório / escolhas | `Choice1` … `Choice4` |
| TAB | Mostrar prova | `ShowEvidence` |
| Espaço | Massagem cardíaca (ritmo) | `Rhythm` |
| Mouse | Girar objeto, câmera, arrastar no quadro | `Look`, `Point` |
| Roda do mouse | Zoom em documento/vídeo | `Zoom` |
| Clique | Selecionar, pintar, jogar tinta | `Click` |
| Esc | Pausa | `Pause` |

Pendente: suporte a controle (gamepad), decisão D-10 em `docs/producao/decisoes.md`. Com o Input System, isso é acrescentar bindings de gamepad às mesmas actions.
