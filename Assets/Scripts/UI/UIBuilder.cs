using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Funcoes auxiliares para montar a UI nova por codigo (sem mexer na cena).
/// Usado pelo ModeSelectorUI, ScoreUI e TutorialUI.
/// </summary>
public static class UIBuilder
{
    // Paleta (combina com as cores ja usadas na cena)
    public static readonly Color Accent = new Color(0.918f, 0.345f, 0.047f, 1f);      // laranja dos botoes
    public static readonly Color AccentText = new Color(1f, 0.478f, 0f, 1f);          // laranja do texto da HUD
    public static readonly Color Gold = new Color(1f, 0.82f, 0.25f, 1f);
    public static readonly Color PanelDark = new Color(0.07f, 0.05f, 0.04f, 0.92f);
    public static readonly Color Muted = new Color(0.36f, 0.28f, 0.22f, 1f);
    public static readonly Color SoftWhite = new Color(1f, 1f, 1f, 0.88f);

    // Centro horizontal da faixa do menu principal.
    // O MainMenuPanel da cena tem 650 de largura e fica colado na esquerda.
    public const float MenuCenterX = 325f;

    private static Sprite starSprite;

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
    /// Cria um botao simples. A cor "de verdade" fica no Image (use SetButtonColor para mudar);
    /// o ColorBlock so escurece um pouco ao passar o mouse / clicar.
    /// </summary>
    public static Button CreateButton(string name, Transform parent, string label, Vector2 size,
        float fontSize, Color color, UnityAction onClick)
    {
        RectTransform rt = CreateRect(name, parent);
        rt.sizeDelta = size;

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;

        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };

        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        cb.selectedColor = Color.white;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.08f;
        btn.colors = cb;

        TextMeshProUGUI txt = CreateText("Text (TMP)", rt, label, fontSize, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform);

        if (onClick != null)
            btn.onClick.AddListener(onClick);

        return btn;
    }

    public static void SetButtonColor(Button button, Color color)
    {
        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = color;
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
