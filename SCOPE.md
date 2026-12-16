# Escopo Técnico e Game Design: Projeto "A Última Centelha" (Plataforma 2D)

## 1. Visão Geral e Premissa
* **Gênero:** Plataforma 2D de ação e precisão.
* **Engine / Linguagem:** Unity (2D URP ou Built-in) / C#.
* **Narrativa:** Você controla **Kael**, um autômato explorador em uma antiga instalação subterrânea movida a energia cristalina. Após uma falha no reator central, Kael precisa atravessar 4 setores da instalação coletando **Núcleos de Energia** para reativar o sistema antes do colapso total.
* **Objetivo:** Atender a todos os requisitos acadêmicos e servir como peça de portfólio com código limpo, modular e escalável.

---

## 2. Arquitetura de Código e Padrões (Diretrizes para Implementação)
* **Organização de Pastas:**
  * `Assets/_Project/Scripts/` (`Core`, `Player`, `Enemies`, `Interactables`, `UI`, `Audio`, `Managers`)
  * `Assets/_Project/Prefabs/`
  * `Assets/_Project/ScriptableObjects/`
  * `Assets/_Project/Scenes/` (`MainMenu`, `Level_01`, `Level_02`, `Level_03`, `Level_04`, `Victory`)
  * `Assets/_Project/Animations/`
  * `Assets/_Project/Art/`
  * `Assets/_Project/Audio/`
* **Padrões Obrigatórios:**
  * **Finite State Machine (FSM):** Para controlar os estados do Player (`Idle`, `Run`, `Sprint`, `Jump`, `Fall`, `Climb`, `Hurt`, `Dead`) e dos Inimigos (`Patrol`, `Chase`, `Attack`).
  * **Observer Pattern (C# Events / Actions):** Desacoplar lógica de gameplay da UI e do Áudio (ex: `OnHealthChanged`, `OnItemCollected`, `OnPlayerDied`).
  * **ScriptableObjects:** Usar para configurações de atributos do Player (`PlayerStatsSO`: velocidades, força do pulo, gravidade) e dados de áudio (`AudioCueSO`).
  * **Input System:** Utilizar o novo `Unity Input System` (ou abstrair a leitura de input em uma classe `InputReader` dedicada).

---

## 3. Mecânicas Principais (Core Gameplay)

### 3.1. Movimentação do Jogador (`PlayerController`)
* **Andar e Correr (Sprint):** Movimentação horizontal com aceleração e desaceleração suaves (evitar movimento robótico). Botão dedicado (Shift/Trigger) para corrida com aumento de velocidade.
* **Pulo Responsivo (Game Feel):**
  * *Variable Jump Height:* Pulo mais curto se soltar o botão rápido; pulo alto se segurar.
  * *Coyote Time:* Tolerância de ~0.12s para pular após sair da borda de uma plataforma.
  * *Jump Buffering:* Registrar o input de pulo ~0.12s antes de tocar o chão.
* **Escalada (`LadderClimb`):**
  * Detecção via Trigger em escadas/cipós (`Layer: Climbable`).
  * Ao pressionar Cima/Baixo na área da escada, desativa a gravidade, centraliza o personagem no eixo X da escada e permite subida/descida controlada. Pular cancela a escalada.

### 3.2. Interatividade e Ambiente
* **Coletáveis (`Collectible`):**
  * *Fragmentos de Cristal:* Pontuação/moeda padrão.
  * *Núcleo de Energia:* Item obrigatório para abrir o portal de saída da fase.
  * *Célula de Reparo:* Recupera 1 ponto de vida.
  * **Feedback:** Ao coletar, instanciar sistema de partículas simples (burst), tocar SFX correspondente e disparar evento para a UI.
* **Obstáculos e Perigos:**
  * *Espinhos / Ácido:* Dano instantâneo ou morte com respawn no último checkpoint.
  * *Plataformas Móveis:* Movimentam-se entre waypoints (parentar o Player à plataforma enquanto estiver sobre ela).
  * *Plataformas Temporárias:* Tremem e caem após 1.5s do contato do jogador, regenerando após 3s.
* **Checkpoints:** Bandeiras/terminais que salvam a posição de respawn na fase atual e mudam de cor/animação ao serem ativados.

### 3.3. Inimigos (IA Básica)
* **Drone Patrulheiro (Voador ou Terrestre):** Patrulha entre dois pontos (`Waypoint A` e `Waypoint B`), invertendo o sprite (`FlipX`). Causa dano ao tocar no jogador (com *knockback* e invulnerabilidade temporária de 1s no player).
* **Sentinela Estática (Opcional para Níveis 3-4):** Dispara projéteis em intervalos regulares em uma direção fixa.

---

## 4. Design de Níveis (Progressão em 4 Fases)
Cada fase deve usar `Tilemap` (com `TilemapCollider2D` e `CompositeCollider2D`) e seguir esta curva de aprendizado:

1. **Nível 01 - O Despertar (Tutorial Implícito):**
   * *Foco:* Andar, pular e coletar itens.
   * *Elementos:* Plataformas seguras, pequenos vãos, 1 Núcleo de Energia, sem inimigos (apenas 1 fosso para testar respawn).
2. **Nível 02 - Os Dutos Verticais:**
   * *Foco:* Introdução à mecânica de **Escalada** e **Corrida** (pulos mais longos).
   * *Elementos:* Escadas verticais, espinhos no chão, 2 Drones patrulheiros simples, 2 Núcleos de Energia.
3. **Nível 03 - A Forja Instável:**
   * *Foco:* Timing e precisão.
   * *Elementos:* Plataformas móveis, plataformas que caem, combinação de escalada + pulo para desviar de inimigos, 3 Núcleos de Energia.
4. **Nível 04 - O Núcleo do Reator (Desafio Final):**
   * *Foco:* Domínio de todas as mecânicas juntas.
   * *Elementos:* Trechos exigindo corrida + pulo longo, escalada sob ameaça de projéteis/drones, checkpoints estratégicos e 3 Núcleos de Energia para abrir o portal final.

---

## 5. Interface (UI / HUD) e Fluxo de Telas
* **Menu Principal (`MainMenu`):** Título do jogo, Botão "Jogar", Botão "Controles" (painel simples explicando teclas), Botão "Sair".
* **HUD (In-Game):**
  * Canto superior esquerdo: Ícones de Vida (ex: 3 corações/baterias).
  * Canto superior direito: Contador de Fragmentos coletados (`00/15`) e Contador de Núcleos da Fase (`1/3`).
* **Menu de Pausa (Tecla ESC):** Pausar `Time.timeScale = 0`, opções de Continuar, Reiniciar Fase e Voltar ao Menu.
* **Telas de Fim:** Tela de Game Over (com botão de Restart rápido) e Tela de Vitória ao concluir o Nível 04.

---

## 6. Arte, Animação e Áudio (Placeholders e Integração)
* **Arte e Animação:**
  * Preparar `Animator Controllers` completos com parâmetros configurados (`Speed`, `IsGrounded`, `IsClimbing`, `VerticalVelocity`, `Hurt`).
  * Caso não haja sprites importados ainda, gerar sprites geométricos estilizados proceduralmente via script de editor ou usar formas básicas coloridas com pivô configurado para validar toda a física e animação antes da troca de assets.
* **Sistema de Áudio (`AudioManager`):**
  * Singleton persistente (`DontDestroyOnLoad`) com dois `AudioSources`: um para **BGM (Trilha Sonora em loop)** e outro para **SFX (`PlayOneShot`)**.
  * Eventos mapeados para SFX: Pulo, Aterrissagem, Coleta de Fragmento, Coleta de Núcleo, Dano recebido, Checkpoint ativado e Portal aberto.

---

## 7. Plano de Execução Sugerido (Passo a Passo)
1. **Fase 1 (Core):** Configurar estrutura de pastas, `ScriptableObjects`, `InputReader` e `PlayerController` (movimento, pulo com Coyote Time/Buffer e escalada).
2. **Fase 2 (Ambiente e Sistemas):** Criar `HealthSystem`, `Collectibles`, `Checkpoints`, `MovingPlatforms` e `AudioManager`.
3. **Fase 3 (Inimigos e UI):** Implementar IA de patrulha, `HUDController` conectado aos eventos e fluxos de Menu/Pausa/GameOver.
4. **Fase 4 (Level Design):** Montar a estrutura base das cenas `Level_01` a `Level_04` com Tilemaps, regras de desbloqueio do portal e transições de cena.
