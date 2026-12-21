# Registro de decisões

Decisões que travam a produção. Cada uma tem uma issue com label `decisao`. Quando fechar, preencha **Decisão** e a data; não apague o histórico.

| ID | Pergunta | Opções | Impacto | Status | Decisão |
|---|---|---|---|---|---|
| D-01 | **Perspectiva e estilo visual** | (a) HD-2D: mundo 3D + personagens sprite (em teste); (b) pixel art 2D top-down; (c) 3D low-poly 3ª pessoa | Câmera, movimento, examinar objeto (mouse gira), Modo Análise ("câmera gira pela cena"), todo o pipeline de arte | 🔴 Aberta | Engine já decidida: Godot. Roteiro pede câmera que gira e objetos em close → favorece HD-2D ou 3D |
| D-02 | Versão do Godot | 4.x estável mais recente na data de início | Compatibilidade de addons | 🔴 Aberta | — |
| D-03 | Sistema de diálogo | (a) addon *Dialogue Manager* (nathanhoad); (b) sistema próprio com JSON/Resource | Velocidade de escrita das cenas, condicionais por flag | 🔴 Aberta | — |
| D-04 | Título do jogo | *While I Sleep* / *Enquanto Eu Durmo* / outro | Marca, página, logo | 🟡 Provisório | While I Sleep |
| D-05 | Nomes dos personagens | Roteiro atual usa **Daniel** e **Bruna** (ideia anterior: Jhon e Anna) | Todos os diálogos | 🟡 Provisório | Seguir o roteiro (Daniel/Bruna) |
| D-06 | Onde entram as consequências tardias | Jornal do preso injusto (Cap. 1), ameaça do Mendez (Cap. 2), filha do Thiago | Ritmo dos capítulos 2–8 | 🔴 Aberta | — |
| D-07 | Onde aconteceu a noite da perda | Santa Aurora (antes da mudança)? | Cenário do flashback (LOC-20) | 🔴 Aberta | — |
| D-08 | Cutscenes animadas (estilo anime, ex: Higgsfield) | Usar em momentos-chave / não usar | Orçamento, consistência visual | 🔴 Aberta | — |
| D-09 | Vozes | Sem voz / só reações / dublagem completa | Orçamento de áudio | 🟡 Provisório | Sem voz, só reações |
| D-10 | Suporte a controle (gamepad) | Sim / Não no lançamento | Mapeamento de input, UI de prompts | 🔴 Aberta | — |
| D-11 | Assets grandes (áudio, vídeo, modelos) | Git LFS / armazenamento externo | Tamanho do repositório | 🟡 Provisório | Git LFS configurado em `.gitattributes` |
| D-12 | Distribuição | itch.io / Steam / ambos | Build, página, preço | 🔴 Aberta | — |
