# Glass Breaker

Jogo 3D feito na Unity para a **Trilha 2 da Residência dos Games**. O jogador usa martelo e cinzéis para quebrar um vidro,
acertando todos os segmentos de uma forma, antes que as tentativas acabem.

**Versão atual: 1.1.0** (Modo Livre, Sistema de Pontuação e Tutorial). Veja o histórico completo e a lista de arquivos
alterados em [CHANGELOG.md](CHANGELOG.md).

## Como jogar

1. No menu, escolha o modo (**Clássico**, **Livre** ou **Difícil**) e clique em **Iniciar**.
2. Mire com o mouse: a marca na superfície mostra onde a pancada vai acertar.
3. Clique com o botão esquerdo para golpear. Cada segmento acertado conta; errar racha o vidro.
4. Quebre todos os segmentos da forma para vencer.

Na primeira vez que o jogo é aberto, um tutorial aparece sozinho. Depois, ele fica disponível no botão **Como jogar** do menu.

### Controles

| Ação | Controle |
|---|---|
| Golpear | Botão esquerdo do mouse |
| Trocar de ferramenta | `1` Goiva, `2` Cinzel, `3` Formão em L |
| Girar a ferramenta | `R` ou botão direito do mouse |
| Mostrar/esconder controles | `H` |
| Pular a forma (só no modo Livre) | `N` |
| Pausar / voltar ao menu | `Esc` |

### Modos de jogo

| Modo | Tentativas | Pontuação | Recorde |
|---|---|---|---|
| **Clássico** | Limitadas (derrota ao acabarem) | Sim | Sim |
| **Livre** | Ilimitadas, sem derrota | Sim | Sim |
| **Difícil** | Limitadas, ferramenta muda de tamanho e gira | Sim | Sim |

### Pontuação

- Cada segmento quebrado vale **100 pontos**.
- Acertos seguidos formam um **combo** e aumentam o multiplicador: ×1,25, ×1,5 ... até ×3. Errar zera o combo.
- Nos modos Clássico e Difícil, cada tentativa que sobra na vitória dá **+50** de bônus.
- **Estrelas** na vitória: 3 sem erros, 2 com até 2 erros, 1 com mais erros.
- Cada modo tem seu recorde salvo no computador.

## Requisitos para abrir o projeto

- Unity **6000.6.1f1** (veja `ProjectSettings/ProjectVersion.txt`)
- Render pipeline: URP. Entrada: novo Input System.
- O repositório usa **Git LFS** para imagens e outros arquivos grandes: instale o Git LFS antes de clonar.

Abra a pasta do projeto pelo Unity Hub e carregue a cena `Assets/Scenes/Gameplay.unity`.

## Estrutura dos scripts (`Assets/Scripts`)

| Arquivo | Função |
|---|---|
| `GameManager.cs` | Estado da partida, regras dos modos, tentativas e eventos |
| `GameMode.cs` | Modos de jogo (Clássico / Livre) |
| `ScoreManager.cs` | Pontuação, combo, estrelas e recorde |
| `GlassController.cs` | Mira, golpes no vidro e carregamento das formas |
| `ToolManager.cs` | Ferramentas (`ToolController`): hitboxes, rotação e visual |
| `SegmentScript.cs` | Cada segmento quebrável de uma forma |
| `UIManager.cs` | Menu, HUD e tela de resultado da cena |
| `AudioManager.cs` | Música e efeitos sonoros |
| `CameraShake.cs` | Tremor de câmera |
| `ShapePivot.cs` | Utilitário do editor para centralizar o pivô de uma forma |
| `UI/*` | UI da versão 1.1.0, criada por código: seletor de modo, placar, resultado e tutorial |

## Como contribuir (fluxo do grupo)

1. Crie uma branch a partir da `main`: `git checkout -b feature/nome-da-sua-atualizacao`.
2. Prefira criar **arquivos novos em pasta própria** em vez de editar os compartilhados.
3. Registre o que mudou no [CHANGELOG.md](CHANGELOG.md) (arquivo por arquivo, e o motivo).
4. Abra um Pull Request para a `main`. Depois do merge, o número da versão é definido e a tag é criada (`v1.2.0`, `v1.3.0`...).
5. Quem ainda não fez o merge deve atualizar a branch com `git merge main` antes de mexer em `Gameplay.unity`.
