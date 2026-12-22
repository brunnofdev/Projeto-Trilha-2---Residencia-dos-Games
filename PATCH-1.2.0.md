# Glass Breaker: patch 1.2.0

Modo Difícil, recorde em todos os modos e menu de pausa.
Base: branch `developer`, commit `012ef13` (v1.1.0).

## O que mudou para o jogador

### Modo Difícil (novo)
- Mesmas tentativas do Clássico, com pontuação, bônus por tentativa restante, estrelas e recorde.
- A cada 1 segundo, a área de acerto muda para um tamanho aleatório entre 70% e 140% do normal.
- No mesmo intervalo, o Cinzel e o Formão em L giram sozinhos para outra posição. A Goiva só muda de tamanho.
- A marca no vidro acompanha a mudança: o que aparece na tela é o que o golpe acerta.
- O giro manual (`R` / botão direito) continua funcionando até a próxima mudança.

### Recordes
- Clássico, Livre e Difícil têm recordes separados. O recorde do Clássico da v1.1.0 é mantido.
- No Livre, pular a forma com `N` agora **zera pontos, combo e erros** (antes zerava só o combo).
  Assim o recorde vale para uma forma só.
- O recorde é salvo quando a partida termina. Sair pelo menu de pausa não salva.

### Menu de pausa
- `Esc` pausa e retoma a partida, em todos os modos.
- Botões **Continuar** e **Menu inicial**.
- Pausado, o tempo para (inclusive o do Modo Difícil) e não dá para golpear, trocar de ferramenta ou pular a forma.

## Arquivos (em `Assets/Scripts/`)

| Arquivo | Mudança |
|---|---|
| `UI/PauseUI.cs` | **Novo.** Tela de pausa. |
| `GameMode.cs` | Modo `Hard`. |
| `GameManager.cs` | `IsHardMode`, `IsPaused`, `SetPaused`, `ReturnToMenu`; `SkipShape` zera a pontuação. |
| `ScoreManager.cs` | Recorde por modo (`GetBestScore`); bônus também no Difícil. |
| `ToolManager.cs` | Sorteio de tamanho e giro do Modo Difícil; ignora teclas na pausa. |
| `GlassController.cs` | Área de acerto usa o tamanho atual; não golpeia na pausa. |
| `UI/ModeSelectorUI.cs` | Terceiro botão e recorde do modo escolhido. |
| `UI/ScoreUI.cs` | Recorde do modo no placar e no resultado; aviso `Esc: pausa`. |
| `UI/TutorialUI.cs` | Textos dos modos e do bônus. |
| `UI/ExtraUIRoot.cs` | Cria o `PauseUI`. |

Cena e prefabs não foram alterados.

## Ajustar a dificuldade
No Inspector do objeto com o `ToolController`, seção **Modo Difícil**:
`Hard Change Interval` (1), `Hard Min Scale` (0.7) e `Hard Max Scale` (1.4).

## Como aplicar
1. Deixe a `developer` atualizada e crie uma branch local: `git checkout -b feature/modo-dificil`.
2. Extraia o zip na raiz do projeto, substituindo os arquivos.
3. Abra o Unity. Ele cria o `UI/PauseUI.cs.meta` sozinho; inclua esse arquivo quando fizer o commit.

## Verificação
Os scripts compilaram contra uma simulação das classes da Unity, e um teste confirmou os recordes e bônus por modo.
**O jogo não foi executado no Unity.** Antes de publicar, teste:

- [ ] O projeto abre sem erros no Console.
- [ ] Os três botões de modo aparecem alinhados no menu.
- [ ] No Difícil, a marca muda de tamanho e gira, e o golpe bate com ela.
- [ ] `Esc` pausa e retoma; **Menu inicial** volta ao menu sem o jogo ficar congelado.
- [ ] Os recordes continuam depois de fechar e abrir o jogo.
- [ ] O texto do placar e do tutorial cabe na tela.
- [ ] O equilíbrio do Difícil está bom (principalmente o tamanho em 140%).
