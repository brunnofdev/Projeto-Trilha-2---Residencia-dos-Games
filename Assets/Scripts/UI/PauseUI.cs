using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Menu de pausa (tecla Esc), disponivel em todos os modos durante a partida.
/// Permite continuar, abrir configuracoes ou voltar ao menu inicial.
/// </summary>
public class PauseUI : MonoBehaviour
{
    private GameManager gm;
    private ExtraUIRoot root;
    private SettingsUI settingsUI;
    private GameObject overlay;

    public void Init(RectTransform canvasRoot, GameManager gameManager, ExtraUIRoot uiRoot, SettingsUI settings)
    {
        gm = gameManager;
        root = uiRoot;
        settingsUI = settings;

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 cardSize = new Vector2(560f, 510f);
        Vector2 buttonSize = new Vector2(340f, 72f);

        // Fundo que escurece a tela e bloqueia cliques no que esta atras
        Image dim = UIBuilder.CreateImage("PauseOverlay", canvasRoot, new Color(0f, 0f, 0f, 0.75f), true);
        UIBuilder.Stretch(dim.rectTransform);
        overlay = dim.gameObject;

        Image border = UIBuilder.CreateImage("Borda", dim.transform, UIBuilder.Accent, false);
        UIBuilder.Place(border.rectTransform, center, center, Vector2.zero, cardSize + new Vector2(10f, 10f));

        Image card = UIBuilder.CreateImage("Card", dim.transform, UIBuilder.PanelDark, true);
        UIBuilder.Place(card.rectTransform, center, center, Vector2.zero, cardSize);

        TextMeshProUGUI title = UIBuilder.CreateText("Titulo", card.transform, "PAUSADO", 54f,
            UIBuilder.AccentText, TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(title.rectTransform, center, center, new Vector2(0f, 175f), new Vector2(500f, 70f));

        Button resume = UIBuilder.CreateButton("Btn_Continuar", card.transform, "Continuar", buttonSize, 30f,
            UIBuilder.Accent, Resume);
        UIBuilder.Place((RectTransform)resume.transform, center, center, new Vector2(0f, 65f), buttonSize);

        Button settingsBtn = UIBuilder.CreateButton("Btn_ConfiguracoesPausa", card.transform, "Configurações", buttonSize, 30f,
            UIBuilder.Muted, OpenSettings);
        UIBuilder.Place((RectTransform)settingsBtn.transform, center, center, new Vector2(0f, -25f), buttonSize);

        Button menu = UIBuilder.CreateButton("Btn_MenuInicial", card.transform, "Menu inicial", buttonSize, 30f,
            UIBuilder.Muted, BackToMenu);
        UIBuilder.Place((RectTransform)menu.transform, center, center, new Vector2(0f, -115f), buttonSize);

        TextMeshProUGUI hint = UIBuilder.CreateText("Aviso", card.transform,
            "Voltar ao menu abandona a partida atual.", 22f, UIBuilder.SoftWhite, TextAlignmentOptions.Center);
        UIBuilder.Place(hint.rectTransform, center, center, new Vector2(0f, -200f), new Vector2(520f, 34f));

        gm.OnPauseChanged += HandlePauseChanged;
        overlay.SetActive(false);
    }

    private void OnDestroy()
    {
        if (gm != null)
            gm.OnPauseChanged -= HandlePauseChanged;
    }

    private void Update()
    {
        if (gm == null || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (settingsUI != null && settingsUI.BlocksEscape)
            return;

        if (gm.IsPlaying)
            gm.SetPaused(!gm.IsPaused);
    }

    private void HandlePauseChanged(bool paused)
    {
        overlay.SetActive(paused);
    }

    private void Resume()
    {
        root.PlayClick();
        gm.SetPaused(false);
    }

    private void OpenSettings()
    {
        root.PlayClick();
        if (settingsUI != null)
            settingsUI.Open();
    }

    private void BackToMenu()
    {
        root.PlayClick();
        gm.ReturnToMenu();
    }
}