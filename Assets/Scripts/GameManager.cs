using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Menu,
        Playing,
        Ended
    }

    [Header("Ref")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GlassController glassController;
    [SerializeField] private CameraShake cameraShake;

    [Header("Prefabs")]
    [SerializeField] private GameObject[] shapePrefabs;

    [SerializeField] private AudioManager audioManager;

    [Header("Regras da Partida")]
    [SerializeField] private int maxAttempts = 3;

    private const string ModeKey = "GlassBreaker.Mode";

    private int remainingAttempts;
    private int lastShapeIndex = -1;

    public GameState CurrentState { get; private set; }
    public bool IsPlaying => CurrentState == GameState.Playing;

    // ---- v1.1.0: modo de jogo e pontuacao ----
    public GameMode CurrentMode { get; private set; }
    public bool IsFreeMode => CurrentMode == GameMode.Free;
    public ScoreManager Score { get; private set; }
    public int MaxAttempts => maxAttempts;
    public int RemainingAttempts => remainingAttempts;

    // Eventos para a UI (ver Assets/Scripts/UI). Quem quiser reagir ao jogo
    // so precisa se inscrever aqui, sem mexer neste arquivo.
    public event System.Action<GameState> OnStateChanged;
    public event System.Action<GameMode> OnModeChanged;
    public event System.Action OnScoreChanged;
    public event System.Action<int> OnPointsScored;
    public event System.Action<MatchResult> OnMatchEnded;

    private void Awake()
    {
        Score = new ScoreManager();

        CurrentMode = (GameMode)PlayerPrefs.GetInt(ModeKey, (int)GameMode.Classic);
        if (!System.Enum.IsDefined(typeof(GameMode), CurrentMode))
            CurrentMode = GameMode.Classic;
    }

    private void Start()
    {
        SetState(GameState.Menu);
        remainingAttempts = maxAttempts;
        if (audioManager != null)
            audioManager.PlayLofiMusic();
    }

    private void Update()
    {
        // Modo Livre: [N] pula para outra forma
        if (IsPlaying && IsFreeMode && Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame)
            SkipShape();
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }

    /// <summary>Troca o modo de jogo (so no menu) e salva a escolha.</summary>
    public void SetMode(GameMode mode)
    {
        if (IsPlaying || CurrentMode == mode)
            return;

        CurrentMode = mode;
        PlayerPrefs.SetInt(ModeKey, (int)mode);
        PlayerPrefs.Save();
        OnModeChanged?.Invoke(mode);
    }

    // Atalhos sem parametro, para poder ligar em botoes pelo Inspector (UnityEvent).
    public void SetClassicMode() => SetMode(GameMode.Classic);
    public void SetFreeMode() => SetMode(GameMode.Free);

    public void StartGame()
    {
        if (IsPlaying)
            return;

        if (shapePrefabs == null || shapePrefabs.Length == 0)
        {
            Debug.LogError("Nenhum Prefab");
            return;
        }

        remainingAttempts = maxAttempts;
        Score.StartMatch();
        SetState(GameState.Playing);

        if (audioManager != null)
            audioManager.PlayLofiMusic();

        glassController.LoadShape(GetRandomShape());

        uiManager.ShowGameHUD();
        RefreshHUD();
    }

    /// <summary>Modo Livre: troca a forma atual por outra (zera so o combo).</summary>
    public void SkipShape()
    {
        if (!IsPlaying || !IsFreeMode)
            return;

        Score.ResetCombo();
        glassController.LoadShape(GetRandomShape());
        RefreshHUD();
    }

    private GameObject GetRandomShape()
    {
        if (shapePrefabs.Length == 1)
            return shapePrefabs[0];

        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, shapePrefabs.Length);
        }
        while (randomIndex == lastShapeIndex);

        lastShapeIndex = randomIndex;
        return shapePrefabs[randomIndex];
    }

    public void RegisterHit(bool doubleHit = false, int segmentsCompleted = 1)
    {
        if (!IsPlaying)
            return;

        if (audioManager != null)
            audioManager.PlayHitSound(doubleHit);

        if (cameraShake != null)
            cameraShake.ShakeLight(doubleHit);

        int points = Score.RegisterHit(segmentsCompleted);
        OnPointsScored?.Invoke(points);

        int current = glassController.CompletedSegments;
        int total = glassController.TotalSegments;

        Debug.Log($"Acerto registrado! Progresso: {current}/{total} (+{points} pontos)");
        RefreshHUD();

        if (current >= total)
        {
            EndGame(true);
        }
    }

    public void RegisterMiss()
    {
        if (!IsPlaying)
            return;

        if (audioManager != null)
            audioManager.PlayMissSound();

        if (cameraShake != null)
            cameraShake.ShakeHeavy();

        Score.RegisterMiss();

        // Modo Livre: errar nao gasta tentativa
        if (!IsFreeMode)
            remainingAttempts--;

        Debug.Log(IsFreeMode
            ? "Erro registrado! (Modo Livre: tentativas ilimitadas)"
            : $"Erro registrado! Tentativas restantes: {remainingAttempts}");
        RefreshHUD();

        if (!IsFreeMode && remainingAttempts <= 0)
        {
            EndGame(false);
        }
    }

    private void RefreshHUD()
    {
        uiManager.UpdateHUD(
            remainingAttempts,
            maxAttempts,
            glassController.CompletedSegments,
            glassController.TotalSegments,
            IsFreeMode
        );

        OnScoreChanged?.Invoke();
    }

    private void EndGame(bool victory)
    {
        if (audioManager != null)
        {
            if (victory)
            {
                audioManager.PlayVictoryMusic();
            }
            else
            {
                audioManager.StopMusic();
                audioManager.PlayShatterSound();
            }
        }

        if (!victory && cameraShake != null)
            cameraShake.ShakeDefeat();

        int attemptsLeft = IsFreeMode ? 0 : Mathf.Max(0, remainingAttempts);
        MatchResult result = Score.FinishMatch(CurrentMode, victory, attemptsLeft);

        SetState(GameState.Ended);
        uiManager.ShowResult(victory);
        OnMatchEnded?.Invoke(result);
    }
}
