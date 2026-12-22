using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mostra a pontuacao:
///  - durante a partida: PONTOS, COMBO, "+pontos" e modo/recorde, no topo central da tela;
///  - ao terminar: cartao de resultado (estrelas, pontuacao, combo maximo, erros, recorde)
///    colado na borda direita, ao lado da caixa de vitoria/derrota que ja existe.
///
/// Tudo e atualizado por eventos do GameManager (OnStateChanged, OnScoreChanged,
/// OnPointsScored, OnMatchEnded, OnModeChanged).
/// </summary>
public class ScoreUI : MonoBehaviour
{
    // ---- Layout (ajuste aqui se precisar) ----
    private static readonly Vector2 HudSize = new Vector2(700f, 170f);
    private static readonly Vector2 CardSize = new Vector2(400f, 600f);
    private const float CardMarginRight = 30f;

    private static readonly Color EmptyStarColor = new Color(0.30f, 0.27f, 0.25f, 0.9f);

    private GameManager gm;

    // HUD
    private RectTransform hud;
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI comboText;
    private TextMeshProUGUI popupText;
    private TextMeshProUGUI modeText;
    private Vector2 popupStartPos;
    private Coroutine popupRoutine;

    // Resultado
    private RectTransform card;
    private Image[] stars;
    private TextMeshProUGUI cardScoreValue;
    private TextMeshProUGUI cardStats;
    private TextMeshProUGUI cardRecord;
    private Coroutine starsRoutine;

    public void Init(RectTransform canvasRoot, GameManager gameManager)
    {
        gm = gameManager;

        BuildHud(canvasRoot);
        BuildResultCard(canvasRoot);

        gm.OnStateChanged += HandleStateChanged;
        gm.OnScoreChanged += RefreshHud;
        gm.OnModeChanged += HandleModeChanged;
        gm.OnPointsScored += HandlePointsScored;
        gm.OnMatchEnded += HandleMatchEnded;

        HandleStateChanged(gm.CurrentState);
    }

    private void OnDestroy()
    {
        if (gm == null)
            return;

        gm.OnStateChanged -= HandleStateChanged;
        gm.OnScoreChanged -= RefreshHud;
        gm.OnModeChanged -= HandleModeChanged;
        gm.OnPointsScored -= HandlePointsScored;
        gm.OnMatchEnded -= HandleMatchEnded;
    }

    // ------------------------------------------------------------------
    // Construcao
    // ------------------------------------------------------------------

    private void BuildHud(RectTransform canvasRoot)
    {
        hud = UIBuilder.CreateRect("ScoreHUD", canvasRoot);
        UIBuilder.Place(hud, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), HudSize);

        Vector2 topCenter = new Vector2(0.5f, 1f);

        scoreText = UIBuilder.CreateText("Pontos", hud, "", 52f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(scoreText.rectTransform, topCenter, topCenter, new Vector2(0f, 0f), new Vector2(700f, 64f));

        comboText = UIBuilder.CreateText("Combo", hud, "", 32f, UIBuilder.AccentText,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(comboText.rectTransform, topCenter, topCenter, new Vector2(0f, -66f), new Vector2(700f, 40f));

        modeText = UIBuilder.CreateText("Modo", hud, "", 24f, UIBuilder.SoftWhite,
            TextAlignmentOptions.Center);
        UIBuilder.Place(modeText.rectTransform, topCenter, topCenter, new Vector2(0f, -112f), new Vector2(700f, 34f));

        popupStartPos = new Vector2(250f, -8f);
        popupText = UIBuilder.CreateText("PontosGanhos", hud, "", 40f, UIBuilder.Gold,
            TextAlignmentOptions.Left, FontStyles.Bold);
        UIBuilder.Place(popupText.rectTransform, topCenter, topCenter, popupStartPos, new Vector2(200f, 50f));
        popupText.alpha = 0f;
    }

    private void BuildResultCard(RectTransform canvasRoot)
    {
        card = UIBuilder.CreateRect("ResultCard", canvasRoot);
        UIBuilder.Place(card, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-CardMarginRight, 0f), CardSize);

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 topCenter = new Vector2(0.5f, 1f);

        // Borda laranja + fundo escuro
        Image border = UIBuilder.CreateImage("Borda", card, UIBuilder.Accent, false);
        UIBuilder.Place(border.rectTransform, center, center, Vector2.zero, CardSize + new Vector2(10f, 10f));

        Image bg = UIBuilder.CreateImage("Fundo", card, UIBuilder.PanelDark, true);
        UIBuilder.Place(bg.rectTransform, center, center, Vector2.zero, CardSize);

        TextMeshProUGUI title = UIBuilder.CreateText("Titulo", card, "RESULTADO", 38f, UIBuilder.AccentText,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(title.rectTransform, topCenter, topCenter, new Vector2(0f, -26f), new Vector2(380f, 50f));

        // Tres estrelas
        stars = new Image[3];
        for (int i = 0; i < stars.Length; i++)
        {
            Image star = UIBuilder.CreateImage("Estrela" + (i + 1), card, EmptyStarColor, false);
            star.sprite = UIBuilder.GetStarSprite();
            star.preserveAspect = true;
            UIBuilder.Place(star.rectTransform, topCenter, center, new Vector2((i - 1) * 105f, -135f), new Vector2(90f, 90f));
            stars[i] = star;
        }

        TextMeshProUGUI scoreLabel = UIBuilder.CreateText("PontuacaoLabel", card, "PONTUAÇÃO", 24f,
            UIBuilder.SoftWhite, TextAlignmentOptions.Center);
        UIBuilder.Place(scoreLabel.rectTransform, topCenter, topCenter, new Vector2(0f, -200f), new Vector2(380f, 30f));

        cardScoreValue = UIBuilder.CreateText("PontuacaoValor", card, "0", 68f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(cardScoreValue.rectTransform, topCenter, topCenter, new Vector2(0f, -232f), new Vector2(380f, 84f));

        cardStats = UIBuilder.CreateText("Estatisticas", card, "", 26f, Color.white,
            TextAlignmentOptions.Top);
        UIBuilder.Place(cardStats.rectTransform, topCenter, topCenter, new Vector2(0f, -330f), new Vector2(380f, 130f));

        cardRecord = UIBuilder.CreateText("Recorde", card, "", 32f, UIBuilder.Gold,
            TextAlignmentOptions.Top, FontStyles.Bold);
        UIBuilder.Place(cardRecord.rectTransform, topCenter, topCenter, new Vector2(0f, -480f), new Vector2(380f, 100f));
    }

    // ------------------------------------------------------------------
    // Eventos
    // ------------------------------------------------------------------

    private void HandleStateChanged(GameManager.GameState state)
    {
        hud.gameObject.SetActive(state == GameManager.GameState.Playing);

        // O cartao de resultado so aparece quando OnMatchEnded chegar
        if (state != GameManager.GameState.Ended)
            card.gameObject.SetActive(false);

        if (state == GameManager.GameState.Playing)
            RefreshHud();
    }

    private void HandleModeChanged(GameMode mode)
    {
        RefreshHud();
    }

    private void RefreshHud()
    {
        ScoreManager score = gm.Score;

        scoreText.text = $"PONTOS  {score.Score:N0}";

        comboText.text = score.Combo >= 2
            ? $"COMBO {score.Combo}  (×{score.Multiplier:0.##})"
            : "";

        modeText.text = gm.IsFreeMode
            ? "Modo Livre  •  sem recorde"
            : $"Modo Clássico  •  Recorde: {score.BestScore:N0}";
    }

    private void HandlePointsScored(int points)
    {
        if (points <= 0)
            return;

        if (popupRoutine != null)
            StopCoroutine(popupRoutine);

        popupRoutine = StartCoroutine(PopupRoutine("+" + points.ToString("N0")));
    }

    private void HandleMatchEnded(MatchResult result)
    {
        card.gameObject.SetActive(true);

        cardScoreValue.text = result.score.ToString("N0");

        string stats = $"Combo máximo: {result.maxCombo}\nErros: {result.misses}";
        if (result.bonus > 0)
            stats += $"\nBônus de tentativas: +{result.bonus:N0}";
        cardStats.text = stats;

        if (result.mode == GameMode.Free)
        {
            cardRecord.color = UIBuilder.SoftWhite;
            cardRecord.fontStyle = FontStyles.Normal;
            cardRecord.text = "Modo Livre\nsem recorde";
        }
        else if (result.isNewRecord)
        {
            cardRecord.color = UIBuilder.Gold;
            cardRecord.fontStyle = FontStyles.Bold;
            cardRecord.text = "NOVO RECORDE!";
        }
        else
        {
            cardRecord.color = UIBuilder.AccentText;
            cardRecord.fontStyle = FontStyles.Bold;
            cardRecord.text = $"Recorde: {result.bestScore:N0}";
        }

        if (starsRoutine != null)
            StopCoroutine(starsRoutine);

        starsRoutine = StartCoroutine(RevealStarsRoutine(result.stars));
    }

    // ------------------------------------------------------------------
    // Animacoes
    // ------------------------------------------------------------------

    private IEnumerator PopupRoutine(string text)
    {
        popupText.text = text;

        float duration = 0.9f;
        float t = 0f;
        while (t < duration)
        {
            float k = t / duration;
            popupText.alpha = 1f - (k * k);
            popupText.rectTransform.anchoredPosition = popupStartPos + new Vector2(0f, 40f * k);

            t += Time.deltaTime;
            yield return null;
        }

        popupText.alpha = 0f;
        popupText.rectTransform.anchoredPosition = popupStartPos;
    }

    private IEnumerator RevealStarsRoutine(int count)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = EmptyStarColor;
            stars[i].rectTransform.localScale = Vector3.one;
        }

        for (int i = 0; i < count && i < stars.Length; i++)
        {
            yield return new WaitForSeconds(0.3f);

            stars[i].color = UIBuilder.Gold;

            float duration = 0.25f;
            float t = 0f;
            while (t < duration)
            {
                float scale = Mathf.Lerp(1.7f, 1f, t / duration);
                stars[i].rectTransform.localScale = new Vector3(scale, scale, 1f);

                t += Time.deltaTime;
                yield return null;
            }

            stars[i].rectTransform.localScale = Vector3.one;
        }
    }
}
