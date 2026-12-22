# Changelog

Todas as mudanças importantes do **Glass Breaker** são registradas aqui.
O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e as versões seguem o padrão `MAIOR.MENOR.CORREÇÃO`
(1.1.0 = funcionalidades novas que não quebram o que já existia).

## [1.2.0] - não publicado

Atualização: **Modo Difícil, recorde em todos os modos e menu de pausa**. Detalhes em [PATCH-1.2.0.md](PATCH-1.2.0.md).

## [1.1.0] - 2026-12-19

Atualização: **Modo Livre, Sistema de Pontuação e Tutorial**.

### Funcionalidades novas

- **Modo Livre**: tentativas ilimitadas e sem derrota, para treinar. A partida só termina quando a forma é completada.
  Durante o jogo, a tecla `N` pula para outra forma. No modo Livre a pontuação não conta para o recorde.
- **Modo Clássico**: é o jogo de antes (tentativas limitadas), agora com pontuação e recorde.
- **Seletor de modo** no menu principal (botões *Clássico* e *Livre*). A escolha fica salva entre partidas.
- **Sistema de pontuação**:
  - cada segmento quebrado vale 100 pontos;
  - acertos seguidos formam um **combo** e aumentam o multiplicador (×1,25, ×1,5 ... até ×3); errar zera o combo;
  - no modo Clássico, cada tentativa que sobra na vitória dá +50 de bônus.
- **Recorde** do modo Clássico, salvo no computador (`PlayerPrefs`) e mostrado no menu e na tela de resultado.
- **Estrelas** na vitória: 3 sem erros, 2 com até 2 erros, 1 com mais erros.
- **HUD de pontuação** durante a partida (pontos, combo, pontos ganhos em cada acerto, modo e recorde).
- **Cartão de resultado** ao fim da partida (estrelas, pontuação, combo máximo, erros, bônus e recorde).
- **Tutorial "Como jogar"** com 4 páginas (objetivo, ferramentas, modos, pontuação). Abre sozinho na primeira vez
  que o jogo é aberto e depois fica no botão *Como jogar* do menu. Setas ← → mudam de página e `Esc` fecha.

### Arquivos novos

Todos em `Assets/Scripts/`:

| Arquivo | Para que serve |
|---|---|
| `GameMode.cs` | Enum dos modos de jogo (`Classic`, `Free`). |
| `ScoreManager.cs` | Regras de pontuação, combo, estrelas e recorde. Classe comum (não é MonoBehaviour); também define o `MatchResult`, o resumo de uma partida. |
| `UI/GameBootstrap.cs` | Cria o objeto `ExtraUI` automaticamente quando a cena do jogo carrega. É por isso que **não foi preciso editar a cena**. |
| `UI/ExtraUIRoot.cs` | Raiz da UI nova: cria um Canvas próprio e monta os três módulos abaixo. |
| `UI/UIBuilder.cs` | Funções auxiliares para criar texto, botões, painéis e a estrela por código. |
| `UI/ModeSelectorUI.cs` | Botões Clássico / Livre, descrição do modo e recorde no menu. |
| `UI/ScoreUI.cs` | HUD de pontuação e cartão de resultado. |
| `UI/TutorialUI.cs` | Tela "Como jogar". |

### Arquivos alterados

| Arquivo | O que mudou e por quê |
|---|---|
| `Assets/Scripts/GameManager.cs` | Guarda o modo atual (`CurrentMode`) e o `ScoreManager`. No modo Livre, errar não gasta tentativa e não há derrota (`RegisterMiss`). `RegisterHit` recebe a quantidade de segmentos quebrados para pontuar. Novos métodos `SetMode` e `SkipShape` (tecla `N`). Novos eventos (`OnStateChanged`, `OnModeChanged`, `OnScoreChanged`, `OnPointsScored`, `OnMatchEnded`) que a UI nova escuta, para a lógica do jogo não depender da interface. |
| `Assets/Scripts/GlassController.cs` | Uma linha: passa `newlyCompleted` (segmentos quebrados no golpe) para `RegisterHit`, usado no cálculo de pontos. |
| `Assets/Scripts/UIManager.cs` | `UpdateHUD` ganhou o parâmetro opcional `unlimitedAttempts`, para mostrar `Tentativas: --` no modo Livre. Quem já chamava `UpdateHUD` continua funcionando. |

### Não alterado

- `Assets/Scenes/Gameplay.unity` e todos os prefabs: a UI nova é criada por código na hora de jogar.

### Observações para quem for dar continuidade

- Para zerar o recorde durante testes: no Unity, **Edit > Clear All PlayerPrefs**.
- As posições da UI nova estão em constantes no topo de cada arquivo em `Assets/Scripts/UI/` (veja "Layout").
- Se for criar mais telas, use o `UIBuilder` e escute os eventos do `GameManager`.

## [1.0.0]

Versão base do projeto (Trilha 2 - Residência dos Games):

- Jogo de quebrar vidro seguindo o contorno de formas (30 formas diferentes).
- Três ferramentas (Goiva, Cinzel e Formão em L) com rotação, martelo animado e pré-visualização do golpe.
- Sistema de tentativas, HUD, menu principal e tela de vitória/derrota.
- Música, efeitos sonoros, partículas, rachaduras e tremor de câmera.
