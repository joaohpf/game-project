# Registro de decisões

Decisões que travam a produção. Cada uma tem uma issue com label `decisao`. Quando fechar, preencha **Decisão** e a data; não apague o histórico.

| ID | Pergunta | Opções | Impacto | Status | Decisão |
|---|---|---|---|---|---|
| D-01 | **Perspectiva e estilo visual** | (a) HD-2D: mundo 3D + personagens sprite (em teste); (b) pixel art 2D top-down; (c) 3D low-poly 3ª pessoa | Câmera, movimento, examinar objeto (mouse gira), Modo Análise ("câmera gira pela cena"), todo o pipeline de arte | 🟢 Fechada (2026-12-21) | HD-2D, em Unity/URP (D-13). Antes: "Engine já decidida: Godot. Roteiro pede câmera que gira e objetos em close → favorece HD-2D ou 3D" |
| D-02 | Versão do Godot | 4.x estável mais recente na data de início | Compatibilidade de addons | ⚪ Substituída (2026-12-21) | Engine trocada; versão do Unity na D-13 |
| D-03 | Sistema de diálogo | (a) addon *Dialogue Manager* (nathanhoad); (b) sistema próprio com JSON/Resource; (c) Yarn Spinner | Velocidade de escrita das cenas, condicionais por flag | 🟢 Fechada (2026-12-21) | Yarn Spinner. As opções (a) e (b) eram para Godot |
| D-04 | Título do jogo | *While I Sleep* / *Enquanto Eu Durmo* / outro | Marca, página, logo | 🟡 Provisório | While I Sleep |
| D-05 | Nomes dos personagens | Roteiro atual usa **Daniel** e **Bruna** (ideia anterior: Jhon e Anna) | Todos os diálogos | 🟡 Provisório | Seguir o roteiro (Daniel/Bruna) |
| D-06 | Onde entram as consequências tardias | Jornal do preso injusto (Cap. 1), ameaça do Mendez (Cap. 2), filha do Thiago | Ritmo dos capítulos 2–8 | 🔴 Aberta | — |
| D-07 | Onde aconteceu a noite da perda | Santa Aurora (antes da mudança)? | Cenário do flashback (LOC-20) | 🔴 Aberta | — |
| D-08 | Cutscenes animadas (estilo anime, ex: Higgsfield) | Usar em momentos-chave / não usar | Orçamento, consistência visual | 🔴 Aberta | — |
| D-09 | Vozes | Sem voz / só reações / dublagem completa | Orçamento de áudio | 🟡 Provisório | Sem voz, só reações |
| D-10 | Suporte a controle (gamepad) | Sim / Não no lançamento | Mapeamento de input, UI de prompts | 🔴 Aberta | — |
| D-11 | Assets grandes (áudio, vídeo, modelos) | Git LFS / armazenamento externo | Tamanho do repositório | 🟢 Fechada (2026-12-21) | Git LFS com trava (`lockable`) em `.gitattributes`. Cota do GitHub Free: 10 GiB de armazenamento e 10 GiB/mês de banda |
| D-12 | Distribuição | itch.io / Steam / ambos | Build, página, preço | 🔴 Aberta | — |
| D-13 | **Engine** | Godot 4 / Unity / Unreal | Código, pipeline de arte, ferramentas | 🟢 Fechada (2026-12-21) | Unity 6.7 LTS com URP. Substitui o Godot (D-02); esqueleto Godot removido |
| D-14 | Controle de versão da equipe | Git + GitHub + LFS / Unity Version Control (3 vagas grátis; a 4ª é paga) | Fluxo de PR, travas, custo | 🟢 Fechada (2026-12-21) | Git + GitHub + LFS. Cenas e prefabs em texto (Force Text) com UnityYAMLMerge; binários travados |
| D-15 | Provas: flag ou inventário? | (a) manter as flags `capXX_prova_*` e o inventário `ev_*` sincronizados pelo código; (b) só o inventário, e as condições consultam o inventário | `escolhas-e-flags.md`, condições no Yarn | 🔴 Aberta | — |
| D-16 | Onde fica o repositório da equipe | Manter em `joaohpf/game-project` / mover para uma organização no GitHub | Permissões, CODEOWNERS, proteção da `main` | 🔴 Aberta | — |
| D-17 | Como instalar o Yarn Spinner (D-03) | (a) grátis pelo OpenUPM, com a versão fixa no `manifest.json` (quem clona já recebe); (b) Yarn Spinner+ pago (Asset Store ou itch.io), importado pelo Editor em `Assets/Plugins/`, com extras de apresentação | Custo, como cada pessoa recebe o pacote, tamanho do repositório | 🔴 Aberta | — |
| D-18 | Company Name (Player Settings) | Nome do estúdio ou da equipe / manter `DefaultCompany` até haver nome | Pasta do save de cada jogador (`AppData/LocalLow/<Company>/<Produto>/` no Windows) e propriedades do executável. Mudar depois do lançamento faz o jogador perder o save | 🔴 Aberta | — |
| D-19 | Pacote `com.unity.collab-proxy` (Unity Version Control), trazido pelo template | Remover (a equipe usa Git, D-14) / manter | Menu e avisos do Unity Version Control no Editor; mexe em `manifest.json` | 🔴 Aberta | — |
