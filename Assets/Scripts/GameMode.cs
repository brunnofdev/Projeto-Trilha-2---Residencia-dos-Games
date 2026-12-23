/// <summary>
/// Modos de jogo disponiveis.
/// Classic: tentativas limitadas, pontuacao com recorde.
/// Free:    tentativas ilimitadas, sem derrota (modo treino), com recorde proprio.
/// Hard:    como o Classico, mas a ferramenta muda de tamanho e gira sozinha.
/// </summary>
public enum GameMode
{
    Classic = 0,
    Free = 1,
    Hard = 2
}
