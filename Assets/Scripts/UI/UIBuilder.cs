using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Funcoes auxiliares para montar a UI nova por codigo (sem mexer na cena).
/// Usado pelo ModeSelectorUI, ScoreUI, TutorialUI, PauseUI e SettingsUI.
/// </summary>
public static class UIBuilder
{
    // Paleta fiel a cena (MainMenuPanel, ControlsPanel, ResultPanel, Text_tools e botoes)
    public static readonly Color Accent = new Color32(234, 88, 12, 255);             // #EA580C (normal dos botoes)
    public static readonly Color AccentText = new Color32(251, 191, 36, 255);        // #FBBF24 (igual a Text_tools)
    public static readonly Color Gold = new Color32(251, 191, 36, 255);              // #FBBF24
    public static readonly Color PanelDark = new Color32(201, 130, 59, 255);         // #C9823B (igual ao MainMenuPanel)
    public static readonly Color PanelTranslucent = new Color32(201, 130, 59, 225);  // #C9823BE1 (~88%, igual ao ControlsPanel)
    public static readonly Color PanelBorder = new Color32(110, 58, 24, 255);        // #6E3A18 (bordas sobre o ambar)
    public static readonly Color Muted = new Color32(110, 58, 24, 255);              // #6E3A18 (botoes inativos)
    public static readonly Color TrackDark = new Color32(74, 37, 16, 255);           // #4A2510 (trilhas e divisorias)
    public static readonly Color SoftWhite = new Color32(255, 247, 237, 245);        // branco quente com mais contraste no ambar

    // Estados exatos do ColorBlock dos botoes da cena
    public static readonly Color BtnHover = new Color32(249, 115, 22, 255);          // #F97316
    public static readonly Color BtnPressed = new Color32(194, 65, 12, 255);         // #C2410C
    public static readonly Color BtnDisabled = new Color32(200, 200, 200, 128);      // #C8C8C880

    // Centro horizontal da faixa do menu principal.
    // O MainMenuPanel da cena tem 650 de largura e fica colado na esquerda.
    public const float MenuCenterX = 325f;

    private static Sprite starSprite;
    private static Sprite buttonSprite;
    private static Sprite panelSprite;

    // ------------------------------------------------------------------
    // Canvas e retangulos
    // ------------------------------------------------------------------

    public static Canvas CreateOverlayCanvas(Transform parent, string name, int sortingOrder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        // Mesma configuracao do Canvas que ja existe na cena (1920x1080, match 0.5)
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    public static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    /// <summary>Posiciona um retangulo com ancora unica (min = max).</summary>
    public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // ------------------------------------------------------------------
    // Elementos
    // ------------------------------------------------------------------

    public static Image CreateImage(string name, Transform parent, Color color, bool blocksRaycast)
    {
        RectTransform rt = CreateRect(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = blocksRaycast;
        return img;
    }

    /// <summary>
    /// Aplica o mesmo sprite arredondado (Background, Sliced) do MainMenuPanel e ControlsPanel.
    /// Opcional: no ResultPanel da cena o fundo usa Type: Simple (cantos retos).
    /// </summary>
    public static void ApplyPanelSprite(Image image)
    {
        if (image == null)
            return;

        Sprite sprite = GetPanelSprite();
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
        }
    }

    public static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize,
        Color color, TextAlignmentOptions alignment, FontStyles style = FontStyles.Normal)
    {
        RectTransform rt = CreateRect(name, parent);
        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.fontStyle = style;
        tmp.raycastTarget = false; // texto nunca bloqueia o clique no vidro
        return tmp;
    }

    /// <summary>
    /// Cria um botao no padrao visual da cena (UISprite Sliced + ColorTint no ColorBlock).
    /// O Image.color fica branco para evitar multiplicacao com as cores de estado.
    /// </summary>
    public static Button CreateButton(string name, Transform parent, string label, Vector2 size,
        float fontSize, Color color, UnityAction onClick)
    {
        RectTransform rt = CreateRect(name, parent);
        rt.sizeDelta = size;

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;

        Sprite sprite = GetButtonSprite();
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }

        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };

        SetButtonColor(btn, color);

        TextMeshProUGUI txt = CreateText("Text (TMP)", rt, label, fontSize, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform);

        if (onClick != null)
            btn.onClick.AddListener(onClick);

        return btn;
    }

    public static void SetButtonColor(Button button, Color color)
    {
        if (button == null || button.targetGraphic == null)
            return;

        button.targetGraphic.color = Color.white;

        bool isAccent = ColorsMatch(color, Accent);
        Color hover = isAccent ? BtnHover : TintKeepAlpha(color, Color.white, 0.14f);
        Color pressed = isAccent ? BtnPressed : TintKeepAlpha(color, Color.black, 0.22f);

        ColorBlock cb = button.colors;
        cb.normalColor = color;
        cb.highlightedColor = hover;
        cb.pressedColor = pressed;
        cb.selectedColor = color;
        cb.disabledColor = BtnDisabled;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.1f;
        button.colors = cb;
    }

    public static void SetButtonLabel(Button button, string label)
    {
        if (button == null)
            return;

        TextMeshProUGUI txt = button.GetComponentInChildren<TextMeshProUGUI>(true);
        if (txt != null)
            txt.text = label;
    }

    // ------------------------------------------------------------------
    // Sprites reutilizados da cena (funcionam no Editor e na Build)
    // ------------------------------------------------------------------

    private static Sprite GetButtonSprite()
    {
        if (buttonSprite != null)
            return buttonSprite;

        buttonSprite = FindSceneSprite("UISprite");
        return buttonSprite;
    }

    private static Sprite GetPanelSprite()
    {
        if (panelSprite != null)
            return panelSprite;

        panelSprite = FindSceneSprite("Background");
        return panelSprite;
    }

    private static Sprite FindSceneSprite(string spriteName)
    {
        Image[] images = Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].sprite != null && images[i].sprite.name == spriteName)
                return images[i].sprite;
        }
        return null;
    }

    private static bool ColorsMatch(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.01f
            && Mathf.Abs(a.g - b.g) < 0.01f
            && Mathf.Abs(a.b - b.b) < 0.01f
            && Mathf.Abs(a.a - b.a) < 0.01f;
    }

    private static Color TintKeepAlpha(Color source, Color target, float amount)
    {
        Color result = Color.Lerp(source, target, amount);
        result.a = source.a;
        return result;
    }

    // ------------------------------------------------------------------
    // Estrela desenhada por codigo (a fonte padrao do TextMeshPro nao tem o caractere de estrela)
    // ------------------------------------------------------------------

    public static Sprite GetStarSprite()
    {
        // "!= null" do Unity tambem detecta objeto destruido (ex.: depois de recarregar a cena)
        if (starSprite != null)
            return starSprite;

        const int size = 128;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        // 10 vertices: pontas (raio externo) alternando com reentrancias (raio interno)
        Vector2[] poly = new Vector2[10];
        float center = size * 0.5f;
        float outer = size * 0.48f;
        float inner = outer * 0.42f;
        for (int i = 0; i < poly.Length; i++)
        {
            float radius = (i % 2 == 0) ? outer : inner;
            float angle = (Mathf.PI * 0.5f) + (i * Mathf.PI / 5f); // comeca apontando para cima
            poly[i] = new Vector2(center + Mathf.Cos(angle) * radius, center + Mathf.Sin(angle) * radius);
        }

        // 3x3 amostras por pixel para suavizar a borda
        const int samples = 3;
        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int hits = 0;
                for (int sy = 0; sy < samples; sy++)
                {
                    for (int sx = 0; sx < samples; sx++)
                    {
                        Vector2 p = new Vector2(x + (sx + 0.5f) / samples, y + (sy + 0.5f) / samples);
                        if (PointInPolygon(p, poly))
                            hits++;
                    }
                }

                byte alpha = (byte)(255 * hits / (samples * samples));
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        starSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        starSprite.hideFlags = HideFlags.HideAndDontSave;
        return starSprite;
    }

    private static bool PointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            bool crosses = (poly[i].y > p.y) != (poly[j].y > p.y);
            if (crosses && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                inside = !inside;
        }
        return inside;
    }
}