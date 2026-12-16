# A Última Centelha

Jogo de plataforma 2D de ação e precisão feito em Unity.

O reator central de uma instalação subterrânea movida a cristais falhou. **Kael**, um autômato explorador, desperta para atravessar quatro setores, recuperar os Núcleos de Energia e religar o sistema antes do colapso total.

## Mecânicas

### Movimentação

- Andar e correr.
- Pulo de altura variável: segure o botão para pular mais alto.
- *Coyote time* (ainda dá para pular um instante depois de sair da beirada) e *jump buffer* (o pulo apertado um pouco antes de tocar o chão é aproveitado).
- Subir e descer escadas, com a opção de pular delas.

### Itens

| Item | Efeito |
|------|--------|
| Núcleo de Energia | Obrigatório. O portal só abre com todos os núcleos da fase. |
| Fragmento | Coletável opcional, contado no HUD. |
| Célula de reparo | Recupera 1 ponto de vida. Só é consumida se Kael estiver ferido. |

### Perigos

- **Espinhos:** causam dano e empurram Kael.
- **Ácido:** causa dano e devolve Kael ao último checkpoint.
- **Drones:** patrulham, perseguem e avisam antes de investir.
- **Sentinelas:** torretas fixas que disparam em intervalos regulares.
- **Plataformas móveis** e **plataformas que desmoronam** e reaparecem depois de alguns segundos.

Não há ataque: os inimigos devem ser evitados.

### Vida e progresso

Kael tem 3 pontos de vida e fica invulnerável por um instante após sofrer dano. Os checkpoints guardam o ponto de retorno das quedas no ácido. Ao perder toda a vida, aparece a tela de Game Over, e a fase recomeça do início.

### Fases

| Fase | Núcleos | Destaques |
|------|---------|-----------|
| 1 | 1 | Introdução aos movimentos |
| 2 | 2 | Drones, escadas, espinhos e um vão que exige corrida |
| 3 | 3 | Plataformas móveis e que desmoronam |
| 4 | 3 | Sentinelas e drones perseguidores |

## Controles

| Ação | Teclado | Controle |
|------|---------|----------|
| Mover | `A` / `D` ou setas | Analógico esquerdo |
| Correr | `Shift` esquerdo | Gatilho direito ou clique do analógico esquerdo |
| Pular | `Espaço` | Botão `A` |
| Escalar | `W` / `S` ou setas | Analógico esquerdo |
| Pausar | `Esc` | `Start` |

No prólogo, `Espaço` ou `A` avança o texto, e `Esc` ou `Start` pula direto para a Fase 1.

## Como executar

### Pelo editor do Unity

1. Instale o **Unity 6000.4.10f1** pelo Unity Hub.
2. No Unity Hub, adicione a pasta do projeto e abra.
3. Confira se o pacote de arte está em `Assets/AtomicRealm`. Se não estiver, adicione o [Industrial Tileset - Free](https://assetstore.unity.com/packages/2d/environments/industrial-tileset-free-418542) à sua conta e importe-o em **Window > Package Manager > My Assets**.
4. Abra a cena `Assets/_Project/Scenes/MainMenu.unity`.
5. Aperte **Play**.

### Gerar o executável (Windows)

1. Abra **File > Build Profiles** e selecione **Windows**.
2. As cenas do jogo já estão na lista de build.
3. Clique em **Build** e escolha a pasta de saída, por exemplo `Release`.
4. Execute `JogoPlataforma.exe`. Para distribuir o jogo, envie a pasta inteira, sem a subpasta `JogoPlataforma_BurstDebugInformation_DoNotShip`.

## Tecnologias e arquitetura

- Unity 6 com URP 2D, C#, Input System, uGUI e TextMeshPro.
- Máquina de estados para o jogador e os drones.
- Eventos C# (padrão Observer) para ligar jogo, interface e áudio.
- ScriptableObjects para atributos do jogador, sons e leitura de controles.

```
Assets/_Project/
├── Scripts/            Core, Player, Enemies, Interactables, UI, Audio, Managers
├── Scenes/             MainMenu, Prologue, Level_01 a Level_04, Victory
├── Prefabs/
├── ScriptableObjects/
├── Animations/
├── Art/
└── Audio/
```

O planejamento do projeto está em [SCOPE.md](SCOPE.md).

## Créditos

Cenários e personagem: [Industrial Tileset - Free](https://assetstore.unity.com/packages/2d/environments/industrial-tileset-free-418542), da **Atomic Realm**, sob a [EULA da Unity Asset Store](https://unity.com/legal/as-terms). A licença não permite redistribuir os arquivos do pacote, por isso deixe `Assets/AtomicRealm` fora de repositórios públicos.
