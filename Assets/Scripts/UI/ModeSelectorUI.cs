using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Botoes "Classico" / "Livre" / "Dificil" no menu principal, com a descricao do modo
/// e o recorde. So aparece enquanto o jogo esta no menu.
///
/// As posicoes (em unidades do canvas 1920x1080) foram calculadas a partir do
/// MainMenuPanel da cena: titulo em y=+300, "Iniciar" em y=-128, "Sair" em y=-231
/// (todos relativos ao meio da tela). Se mudarem o layout do menu, ajuste os
/// numeros abaixo.
/// </summary>
public class ModeSelectorUI : MonoBehaviour
{
    // ---- Layout (ajuste aqui se precisar) ----
    private static readonly Vector2 ButtonSize = new Vector2(200f, 64f);
    private const float ButtonsY = 45f;
    private const float ButtonsOffsetX = 210f;
    private const float DescriptionY = -22f;
    private const float RecordY = -430f;

    private GameManager gm;
    private ExtraUIRoot root;

    private RectTransform group;
    private Button classicButton;
    private Button freeButton;
    private Button hardButton;
    private TextMeshProUGUI descriptionText;
    private TextMeshProUGUI recordText;

    public void Init(RectTransform canvasRoot, GameManager gameManager, ExtraUIRoot uiRoot)
    {
        gm = gameManager;
        root = uiRoot;

        // Grupo ancorado no meio-esquerda da tela, centralizado na faixa do menu
        group = UIBuilder.CreateRect("ModeSelector", canvasRoot);
        UIBuilder.Place(group, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(UIBuilder.MenuCenterX, 0f), new Vector2(650f, 1000f));

        Vector2 center = new Vector2(0.5f, 0.5f);

        classicButton = UIBuilder.CreateButton("Btn_ModoClassico", group, "Clássico", ButtonSize, 30f,
            UIBuilder.Muted, () => SelectMode(GameMode.Classic));
        UIBuilder.Place((RectTransform)classicButton.transform, center, center,
            new Vector2(-ButtonsOffsetX, ButtonsY), ButtonSize);

        freeButton = UIBuilder.CreateButton("Btn_ModoLivre", group, "Livre", ButtonSize, 30f,
            UIBuilder.Muted, () => SelectMode(GameMode.Free));
        UIBuilder.Place((RectTransform)freeButton.transform, center, center,
            new Vector2(0f, ButtonsY), ButtonSize);

        hardButton = UIBuilder.CreateButton("Btn_ModoDificil", group, "Difícil", ButtonSize, 30f,
            UIBuilder.Muted, () => SelectMode(GameMode.Hard));
        UIBuilder.Place((RectTransform)hardButton.transform, center, center,
            new Vector2(ButtonsOffsetX, ButtonsY), ButtonSize);

        descriptionText = UIBuilder.CreateText("Descricao", group, "", 24f, UIBuilder.SoftWhite,
            TextAlignmentOptions.Center);
        UIBuilder.Place(descriptionText.rectTransform, center, center,
            new Vector2(0f, DescriptionY), new Vector2(620f, 70f));

        recordText = UIBuilder.CreateText("Recorde", group, "", 28f, UIBuilder.Gold,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(recordText.rectTransform, center, center,
            new Vector2(0f, RecordY), new Vector2(620f, 40f));

        gm.OnModeChanged += HandleModeChanged;
        gm.OnStateChanged += HandleStateChanged;
        gm.OnRecordsCleared += RefreshMode;

        RefreshMode();
        HandleStateChanged(gm.CurrentState);
    }

    private void OnDestroy()
    {
        if (gm == null)
            return;

        gm.OnModeChanged -= HandleModeChanged;
        gm.OnStateChanged -= HandleStateChanged;
        gm.OnRecordsCleared -= RefreshMode;
    }

    private void SelectMode(GameMode mode)
    {
        root.PlayClick();
        gm.SetMode(mode);
    }

    private void HandleModeChanged(GameMode mode)
    {
        RefreshMode();
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        if (group != null)
            group.gameObject.SetActive(state == GameManager.GameState.Menu);

        if (state == GameManager.GameState.Menu)
            RefreshMode();
    }

    private void RefreshMode()
    {
        GameMode mode = gm.CurrentMode;

        UIBuilder.SetButtonColor(classicButton, mode == GameMode.Classic ? UIBuilder.Accent : UIBuilder.Muted);
        UIBuilder.SetButtonColor(freeButton, mode == GameMode.Free ? UIBuilder.Accent : UIBuilder.Muted);
        UIBuilder.SetButtonColor(hardButton, mode == GameMode.Hard ? UIBuilder.Accent : UIBuilder.Muted);

        string name;
        switch (mode)
        {
            case GameMode.Free:
                name = "Livre";
                descriptionText.text = "Tentativas ilimitadas e sem derrota.\n[N] pula a forma e zera os pontos.";
                break;
            case GameMode.Hard:
                name = "Difícil";
                descriptionText.text = $"{gm.MaxAttempts} tentativas.\nA ferramenta muda de tamanho e gira sozinha!";
                break;
            default:
                name = "Clássico";
                descriptionText.text = $"{gm.MaxAttempts} tentativas, pontuação e recorde.";
                break;
        }

        recordText.text = $"Recorde ({name}): {gm.Score.GetBestScore(mode):N0}";
    }
}