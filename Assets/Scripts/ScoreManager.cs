using UnityEngine;

/// <summary>
/// Resumo de uma partida, entregue pelo GameManager quando ela termina.
/// </summary>
public struct MatchResult
{
    public GameMode mode;
    public bool victory;
    public int score;           // pontuacao final (ja com o bonus)
    public int bonus;           // bonus por tentativas que sobraram
    public int maxCombo;
    public int misses;
    public int stars;           // 0 (derrota) a 3
    public int bestScore;       // recorde do modo jogado depois desta partida
    public bool isNewRecord;
}

/// <summary>
/// Regras de pontuacao, combo, estrelas e recorde.
/// Nao e um MonoBehaviour: o GameManager cria uma instancia dele,
/// entao nao precisa de nada na cena.
///
/// Regras:
///  - Cada segmento quebrado vale 100 pontos.
///  - Acertos seguidos formam um combo: o multiplicador sobe 0.25 por acerto
///    (x1, x1.25, x1.5 ...) ate o maximo de x3.
///  - Errar zera o combo.
///  - Classico e Dificil: vitoria ganha +50 por tentativa que sobrou.
///  - Estrelas (so na vitoria): 0 erros = 3, ate 2 erros = 2, mais que isso = 1.
///  - Cada modo tem seu proprio recorde (PlayerPrefs).
/// </summary>
public class ScoreManager
{
    public const int PointsPerSegment = 100;
    public const int BonusPerRemainingAttempt = 50;
    public const float ComboStep = 0.25f;
    public const float MaxMultiplier = 3f;

    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int MaxCombo { get; private set; }
    public int Misses { get; private set; }

    public float Multiplier => GetMultiplier(Combo);

    // Gera "GlassBreaker.BestScore.Classic" (mesma chave da v1.1.0), ".Free" e ".Hard"
    private static string BestScoreKey(GameMode mode) => "GlassBreaker.BestScore." + mode;

    /// <summary>Recorde salvo do modo informado.</summary>
    public int GetBestScore(GameMode mode) => PlayerPrefs.GetInt(BestScoreKey(mode), 0);

    /// <summary>Apaga apenas os recordes salvos de todos os modos (sem afetar configuracoes).</summary>
    public void ClearRecords()
    {
        foreach (GameMode mode in System.Enum.GetValues(typeof(GameMode)))
        {
            PlayerPrefs.DeleteKey(BestScoreKey(mode));
        }

        PlayerPrefs.Save();
    }

    public static float GetMultiplier(int combo)
    {
        if (combo <= 1)
            return 1f;

        return Mathf.Min(1f + ComboStep * (combo - 1), MaxMultiplier);
    }

    public static int CalculateStars(int misses)
    {
        if (misses <= 0) return 3;
        if (misses <= 2) return 2;
        return 1;
    }

    public void StartMatch()
    {
        Score = 0;
        Combo = 0;
        MaxCombo = 0;
        Misses = 0;
    }

    /// <summary>
    /// Registra um acerto que quebrou "segments" segmentos novos.
    /// Retorna quantos pontos ele rendeu.
    /// </summary>
    public int RegisterHit(int segments)
    {
        if (segments <= 0)
            return 0;

        Combo++;
        if (Combo > MaxCombo)
            MaxCombo = Combo;

        int points = Mathf.RoundToInt(PointsPerSegment * segments * GetMultiplier(Combo));
        Score += points;
        return points;
    }

    public void RegisterMiss()
    {
        Misses++;
        Combo = 0;
    }

    public void ResetCombo()
    {
        Combo = 0;
    }

    /// <summary>
    /// Fecha a partida: aplica o bonus, atualiza o recorde do modo
    /// e devolve o resumo para a tela de resultado.
    /// </summary>
    public MatchResult FinishMatch(GameMode mode, bool victory, int attemptsLeft)
    {
        int bonus = 0;
        if (victory && mode != GameMode.Free)
            bonus = Mathf.Max(0, attemptsLeft) * BonusPerRemainingAttempt;

        Score += bonus;

        int bestScore = GetBestScore(mode);
        bool newRecord = Score > bestScore;
        if (newRecord)
        {
            bestScore = Score;
            PlayerPrefs.SetInt(BestScoreKey(mode), bestScore);
            PlayerPrefs.Save();
        }

        return new MatchResult
        {
            mode = mode,
            victory = victory,
            score = Score,
            bonus = bonus,
            maxCombo = MaxCombo,
            misses = Misses,
            stars = victory ? CalculateStars(Misses) : 0,
            bestScore = bestScore,
            isNewRecord = newRecord
        };
    }
}