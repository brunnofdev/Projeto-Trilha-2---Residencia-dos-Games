using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Menu de configuracoes compartilhado entre o Menu Principal e o Menu de Pausa (Esc).
/// Salva preferencias em PlayerPrefs (volume de musica/efeitos, mudo e tremor de camera)
/// e oferece limpeza de recordes com confirmacao em 2 cliques.
/// </summary>
public class SettingsUI : MonoBehaviour
{
    private const string MusicVolumeKey = "GlassBreaker.Settings.MusicVolume";
    private const string SfxVolumeKey = "GlassBreaker.Settings.SfxVolume";
    private const string MutedKey = "GlassBreaker.Settings.Muted";
    private const string ShakeKey = "GlassBreaker.Settings.ShakeEnabled";

    // ---- Layout (ajuste aqui se precisar) ----
    private static readonly Vector2 CardSize = new Vector2(680f, 612f);
    private static readonly Vector2 MenuButtonSize = new Vector2(230f, 62f);
    private static readonly Vector2 MenuButtonOffset = new Vector2(-30f, -30f);

    private static readonly Color SliderTrackColor = new Color(0.20f, 0.16f, 0.13f, 1f);
    private static readonly Color DangerColor = new Color(0.72f, 0.16f, 0.14f, 1f);

    public static float MusicVolume => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
    public static float SfxVolume => Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 1f));
    public static bool IsMuted => PlayerPrefs.GetInt(MutedKey, 0) == 1;
    public static bool IsShakeEnabled => PlayerPrefs.GetInt(ShakeKey, 1) == 1;

    private GameManager gm;
    private ExtraUIRoot root;
    private AudioManager audioManager;
    private CameraShake cameraShake;

    private Button openButton;
    private GameObject overlay;

    private Slider musicSlider;
    private TextMeshProUGUI musicValueText;
    private Slider sfxSlider;
    private TextMeshProUGUI sfxValueText;

    private Button muteButton;
    private Button shakeButton;
    private Button clearRecordsButton;

    private bool awaitingClearConfirm;
    private Coroutine clearResetRoutine;
    private int lastClosedFrame = -1;

    public bool IsOpen => overlay != null && overlay.activeSelf;

    /// <summary>
    /// Verdadeiro enquanto o painel esta aberto ou no mesmo frame em que fechou,
    /// impedindo que PauseUI/TutorialUI consumam o mesmo pressionamento de Esc.
    /// </summary>
    public bool BlocksEscape => IsOpen || Time.frameCount == lastClosedFrame;

    public void Init(
        RectTransform canvasRoot,
        GameManager gameManager,
        ExtraUIRoot uiRoot,
        AudioManager audio,
        CameraShake shake)
    {
        gm = gameManager;
        root = uiRoot;
        audioManager = audio;
        cameraShake = shake;

        BuildOpenButton(canvasRoot);
        BuildOverlay(canvasRoot);

        // Mantem o botao do menu atras dos overlays (ex.: Tutorial na 1a abertura)
        // e o overlay de configuracoes por cima de tudo.
        openButton.transform.SetAsFirstSibling();
        overlay.transform.SetAsLastSibling();

        ApplyAudio();
        SyncVisuals();

        gm.OnStateChanged += HandleStateChanged;
        HandleStateChanged(gm.CurrentState);
    }

    private void OnDestroy()
    {
        if (gm != null)
            gm.OnStateChanged -= HandleStateChanged;
    }

    private void Update()
    {
        if (!IsOpen || Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Close(true);
    }

    // ------------------------------------------------------------------
    // Construcao da UI
    // ------------------------------------------------------------------

    private void BuildOpenButton(RectTransform canvasRoot)
    {
        openButton = UIBuilder.CreateButton(
            "Btn_Configuracoes",
            canvasRoot,
            "Configurações",
            MenuButtonSize,
            26f,
            UIBuilder.Muted,
            OpenFromButton);

        // Canto superior direito (livre no menu principal)
        UIBuilder.Place(
            (RectTransform)openButton.transform,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            MenuButtonOffset,
            MenuButtonSize);
    }

    private void BuildOverlay(RectTransform canvasRoot)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 topCenter = new Vector2(0.5f, 1f);

        Image dim = UIBuilder.CreateImage("SettingsOverlay", canvasRoot, new Color(0f, 0f, 0f, 0.8f), true);
        UIBuilder.Stretch(dim.rectTransform);
        overlay = dim.gameObject;

        Image border = UIBuilder.CreateImage("Borda", dim.transform, UIBuilder.Accent, false);
        UIBuilder.Place(border.rectTransform, center, center, Vector2.zero, CardSize + new Vector2(10f, 10f));

        Image card = UIBuilder.CreateImage("Card", dim.transform, UIBuilder.PanelDark, true);
        UIBuilder.Place(card.rectTransform, center, center, Vector2.zero, CardSize);

        TextMeshProUGUI title = UIBuilder.CreateText(
            "Titulo", card.transform, "CONFIGURAÇÕES", 44f,
            UIBuilder.AccentText, TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(title.rectTransform, topCenter, topCenter, new Vector2(0f, -28f), new Vector2(600f, 60f));

        BuildSliderRow(card.transform, "Musica", "Música", -143f, out musicSlider, out musicValueText, OnMusicChanged);
        BuildSliderRow(card.transform, "Efeitos", "Efeitos", -213f, out sfxSlider, out sfxValueText, OnSfxChanged);

        muteButton = BuildToggleRow(card.transform, "Mutar", "Mutar áudio", -289f, ToggleMute);
        shakeButton = BuildToggleRow(card.transform, "Tremor", "Tremor de câmera", -357f, ToggleShake);

        Image divider = UIBuilder.CreateImage("Divisor", card.transform, new Color(1f, 1f, 1f, 0.14f), false);
        UIBuilder.Place(divider.rectTransform, topCenter, topCenter, new Vector2(0f, -410f), new Vector2(600f, 2f));

        clearRecordsButton = UIBuilder.CreateButton(
            "Btn_LimparRecordes",
            card.transform,
            "Limpar recordes",
            new Vector2(340f, 58f),
            26f,
            UIBuilder.Muted,
            OnClearRecordsClicked);
        UIBuilder.Place((RectTransform)clearRecordsButton.transform, topCenter, topCenter,
            new Vector2(0f, -437f), new Vector2(340f, 58f));

        Button closeButton = UIBuilder.CreateButton(
            "Btn_FecharConfig",
            card.transform,
            "Fechar",
            new Vector2(260f, 62f),
            28f,
            UIBuilder.Accent,
            () => Close(true));
        UIBuilder.Place((RectTransform)closeButton.transform, topCenter, topCenter,
            new Vector2(0f, -517f), new Vector2(260f, 62f));

        overlay.SetActive(false);
    }

    private void BuildSliderRow(
        Transform parent,
        string nameSuffix,
        string label,
        float centerY,
        out Slider slider,
        out TextMeshProUGUI valueText,
        UnityEngine.Events.UnityAction<float> onChanged)
    {
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 middle = new Vector2(0.5f, 0.5f);

        TextMeshProUGUI lbl = UIBuilder.CreateText(
            "Label_" + nameSuffix, parent, label, 26f, Color.white,
            TextAlignmentOptions.Left);
        UIBuilder.Place(lbl.rectTransform, topCenter, middle, new Vector2(-195f, centerY), new Vector2(210f, 44f));

        slider = CreateSlider("Slider_" + nameSuffix, parent, topCenter, new Vector2(65f, centerY), new Vector2(280f, 36f));
        slider.onValueChanged.AddListener(onChanged);

        valueText = UIBuilder.CreateText(
            "Valor_" + nameSuffix, parent, "100%", 24f, UIBuilder.SoftWhite,
            TextAlignmentOptions.Right, FontStyles.Bold);
        UIBuilder.Place(valueText.rectTransform, topCenter, middle, new Vector2(257.5f, centerY), new Vector2(85f, 44f));
    }

    private Slider CreateSlider(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        RectTransform rootRt = UIBuilder.CreateRect(name, parent);
        UIBuilder.Place(rootRt, anchor, new Vector2(0.5f, 0.5f), pos, size);

        // Area clicavel transparente cobrindo toda a altura do slider
        Image hitArea = rootRt.gameObject.AddComponent<Image>();
        hitArea.color = new Color(0f, 0f, 0f, 0f);
        hitArea.raycastTarget = true;

        Image bg = UIBuilder.CreateImage("Background", rootRt, SliderTrackColor, true);
        bg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        bg.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        bg.rectTransform.offsetMin = new Vector2(0f, -7f);
        bg.rectTransform.offsetMax = new Vector2(0f, 7f);

        RectTransform fillArea = UIBuilder.CreateRect("Fill Area", rootRt);
        fillArea.anchorMin = new Vector2(0f, 0.5f);
        fillArea.anchorMax = new Vector2(1f, 0.5f);
        fillArea.offsetMin = new Vector2(0f, -7f);
        fillArea.offsetMax = new Vector2(0f, 7f);

        Image fill = UIBuilder.CreateImage("Fill", fillArea, UIBuilder.Accent, false);
        UIBuilder.Stretch(fill.rectTransform);

        RectTransform handleArea = UIBuilder.CreateRect("Handle Slide Area", rootRt);
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(12f, 0f);
        handleArea.offsetMax = new Vector2(-12f, 0f);

        Image handle = UIBuilder.CreateImage("Handle", handleArea, Color.white, true);
        handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        handle.rectTransform.sizeDelta = new Vector2(24f, 34f);
        handle.rectTransform.anchoredPosition = Vector2.zero;

        Slider slider = rootRt.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };

        ColorBlock cb = slider.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        cb.selectedColor = Color.white;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.08f;
        slider.colors = cb;

        return slider;
    }

    private Button BuildToggleRow(
        Transform parent,
        string nameSuffix,
        string label,
        float centerY,
        UnityEngine.Events.UnityAction onClick)
    {
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 middle = new Vector2(0.5f, 0.5f);

        TextMeshProUGUI lbl = UIBuilder.CreateText(
            "Label_" + nameSuffix, parent, label, 26f, Color.white,
            TextAlignmentOptions.Left);
        UIBuilder.Place(lbl.rectTransform, topCenter, middle, new Vector2(-85f, centerY), new Vector2(430f, 48f));

        Button btn = UIBuilder.CreateButton(
            "Toggle_" + nameSuffix,
            parent,
            "",
            new Vector2(150f, 48f),
            22f,
            UIBuilder.Muted,
            onClick);
        UIBuilder.Place((RectTransform)btn.transform, topCenter, middle, new Vector2(225f, centerY), new Vector2(150f, 48f));

        return btn;
    }

    // ------------------------------------------------------------------
    // Abrir / Fechar / Eventos
    // ------------------------------------------------------------------

    private void HandleStateChanged(GameManager.GameState state)
    {
        bool inMenu = state == GameManager.GameState.Menu;

        if (openButton != null)
            openButton.gameObject.SetActive(inMenu);

        if (!inMenu && IsOpen && !gm.IsPaused)
            Close(false);
    }

    private void OpenFromButton()
    {
        root.PlayClick();
        Open();
    }

    public void Open()
    {
        if (overlay == null)
            return;

        SyncVisuals();
        overlay.SetActive(true);
    }

    public void Close(bool playClick = false)
    {
        if (!IsOpen)
            return;

        if (clearResetRoutine != null)
        {
            StopCoroutine(clearResetRoutine);
            clearResetRoutine = null;
        }

        awaitingClearConfirm = false;
        ResetClearButtonVisual();

        if (playClick && root != null)
            root.PlayClick();

        overlay.SetActive(false);
        lastClosedFrame = Time.frameCount;
    }

    // ------------------------------------------------------------------
    // Callbacks das opcoes
    // ------------------------------------------------------------------

    private void OnMusicChanged(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
        musicValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
        ApplyAudio();
    }

    private void OnSfxChanged(float value)
    {
        PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
        sfxValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
        ApplyAudio();
    }

    private void ToggleMute()
    {
        bool next = !IsMuted;
        PlayerPrefs.SetInt(MutedKey, next ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudio();
        RefreshToggleVisuals();

        if (!next)
            root.PlayClick();
    }

    private void ToggleShake()
    {
        root.PlayClick();
        bool next = !IsShakeEnabled;
        PlayerPrefs.SetInt(ShakeKey, next ? 1 : 0);
        PlayerPrefs.Save();

        if (!next && cameraShake != null)
            cameraShake.StopShake();

        RefreshToggleVisuals();
    }

    private void OnClearRecordsClicked()
    {
        root.PlayClick();

        if (clearResetRoutine != null)
        {
            StopCoroutine(clearResetRoutine);
            clearResetRoutine = null;
        }

        if (!awaitingClearConfirm)
        {
            awaitingClearConfirm = true;
            UIBuilder.SetButtonLabel(clearRecordsButton, "Confirmar?");
            UIBuilder.SetButtonColor(clearRecordsButton, DangerColor);
            clearResetRoutine = StartCoroutine(ResetClearButtonAfterDelay(3f));
            return;
        }

        awaitingClearConfirm = false;
        gm.ClearRecords();
        UIBuilder.SetButtonLabel(clearRecordsButton, "Recordes limpos!");
        UIBuilder.SetButtonColor(clearRecordsButton, UIBuilder.Muted);
        clearResetRoutine = StartCoroutine(ResetClearButtonAfterDelay(2f));
    }

    private IEnumerator ResetClearButtonAfterDelay(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        awaitingClearConfirm = false;
        ResetClearButtonVisual();
        clearResetRoutine = null;
    }

    private void ResetClearButtonVisual()
    {
        if (clearRecordsButton == null)
            return;

        UIBuilder.SetButtonLabel(clearRecordsButton, "Limpar recordes");
        UIBuilder.SetButtonColor(clearRecordsButton, UIBuilder.Muted);
    }

    // ------------------------------------------------------------------
    // Sincronizacao
    // ------------------------------------------------------------------

    private void SyncVisuals()
    {
        float music = MusicVolume;
        float sfx = SfxVolume;

        musicSlider.SetValueWithoutNotify(music);
        musicValueText.text = $"{Mathf.RoundToInt(music * 100f)}%";

        sfxSlider.SetValueWithoutNotify(sfx);
        sfxValueText.text = $"{Mathf.RoundToInt(sfx * 100f)}%";

        RefreshToggleVisuals();
        ResetClearButtonVisual();
    }

    private void RefreshToggleVisuals()
    {
        bool muted = IsMuted;
        UIBuilder.SetButtonLabel(muteButton, muted ? "SIM" : "NÃO");
        UIBuilder.SetButtonColor(muteButton, muted ? DangerColor : UIBuilder.Muted);

        bool shake = IsShakeEnabled;
        UIBuilder.SetButtonLabel(shakeButton, shake ? "SIM" : "NÃO");
        UIBuilder.SetButtonColor(shakeButton, shake ? UIBuilder.Accent : UIBuilder.Muted);
    }

    private void ApplyAudio()
    {
        if (audioManager != null)
            audioManager.ApplyVolumeSettings(MusicVolume, SfxVolume, IsMuted);
    }
}