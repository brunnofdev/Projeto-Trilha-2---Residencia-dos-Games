using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Tutorial "Como jogar" em 4 paginas.
///  - Abre sozinho na primeira vez que o jogo e aberto (guardado em PlayerPrefs).
///  - Depois, fica disponivel no botao "Como jogar" do menu principal.
///  - Teclado: setas esquerda/direita mudam de pagina, Esc fecha.
///
/// Os textos das paginas estao em BuildPages(). As quebras de linha (\n) sao manuais
/// para o texto caber na caixa sem depender de configuracao de quebra automatica.
/// </summary>
public class TutorialUI : MonoBehaviour
{
    private const string SeenKey = "GlassBreaker.TutorialSeen";

    // ---- Layout (ajuste aqui se precisar) ----
    private static readonly Vector2 CardSize = new Vector2(1100f, 640f);
    private static readonly Vector2 MenuButtonSize = new Vector2(200f, 70f);
    private const float MenuButtonY = -334f;

    private GameManager gm;
    private ExtraUIRoot root;
    private SettingsUI settingsUI;

    private string[] titles;
    private string[] bodies;
    private int page;

    private Button openButton;
    private GameObject overlay;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI bodyText;
    private TextMeshProUGUI pageText;
    private Button backButton;
    private Button nextButton;

    public void Init(RectTransform canvasRoot, GameManager gameManager, ExtraUIRoot uiRoot, SettingsUI settings)
    {
        gm = gameManager;
        root = uiRoot;
        settingsUI = settings;

        BuildPages();
        BuildOpenButton(canvasRoot);
        BuildOverlay(canvasRoot);

        gm.OnStateChanged += HandleStateChanged;
        HandleStateChanged(gm.CurrentState);

        // Primeira vez que o jogo e aberto: mostra o tutorial automaticamente
        if (PlayerPrefs.GetInt(SeenKey, 0) == 0 && gm.CurrentState == GameManager.GameState.Menu)
            Open();
    }

    private void OnDestroy()
    {
        if (gm != null)
            gm.OnStateChanged -= HandleStateChanged;
    }

    private void Update()
    {
        if (overlay == null || !overlay.activeSelf || Keyboard.current == null)
            return;

        if (settingsUI != null && settingsUI.BlocksEscape)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) Close();
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame) Next();
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame) Back();
    }

    // ------------------------------------------------------------------
    // Conteudo
    // ------------------------------------------------------------------

    private void BuildPages()
    {
        titles = new[]
        {
            "Objetivo",
            "Ferramentas",
            "Modos de jogo",
            "Pontuação"
        };

        bodies = new[]
        {
            "Quebre o vidro acertando todos os segmentos da forma.\n\n" +
            "Mire com o mouse: a marca na superfície mostra\n" +
            "onde a pancada vai acertar. Clique com o botão\n" +
            "esquerdo para golpear.\n\n" +
            "Errou? O vidro racha e você perde uma tentativa.\n" +
            "Complete a forma antes de acabarem as tentativas!",

            "<b>[1] Goiva</b>: acerta um único ponto.\n" +
            "<b>[2] Cinzel</b>: acerta três pontos em linha.\n" +
            "<b>[3] Formão em L</b>: acerta quatro pontos\n" +
            "em L, com golpe duplo.\n\n" +
            "<b>[R]</b> ou botão direito do mouse: gira a ferramenta.\n" +
            "O cinzel gira de 45° em 45°\n" +
            "e o formão em L de 90° em 90°.\n\n" +
            "<b>[H]</b> mostra os controles durante a partida.",

            "<b>Clássico</b>\n" +
            "Você tem " + gm.MaxAttempts + " tentativas para completar a forma.\n\n" +
            "<b>Livre</b>\n" +
            "Sem limite de tentativas. <b>[N]</b> troca a forma e zera os pontos.\n\n" +
            "<b>Difícil</b>\n" +
            "Como o Clássico, mas a ferramenta muda de tamanho e gira.\n\n" +
            "Cada modo tem seu recorde. <b>[Esc]</b> pausa a partida.",

            "Cada segmento quebrado vale 100 pontos.\n\n" +
            "Acertos seguidos formam um combo e aumentam o\n" +
            "multiplicador: ×1,25, ×1,5... até ×3.\n" +
            "Errar zera o combo.\n\n" +
            "No Clássico e no Difícil, tentativas que sobram viram bônus.\n\n" +
            "<b>Estrelas</b>: 3 sem erros, 2 com até 2 erros,\n" +
            "1 com mais erros. Derrota não ganha estrela."
        };
    }

    // ------------------------------------------------------------------
    // Construcao da UI
    // ------------------------------------------------------------------

    private void BuildOpenButton(RectTransform canvasRoot)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);

        openButton = UIBuilder.CreateButton("Btn_ComoJogar", canvasRoot, "Como jogar", MenuButtonSize, 28f,
            UIBuilder.Accent, OpenFromButton);

        // Mesma coluna do menu (meio-esquerda), abaixo do botao "Sair"
        UIBuilder.Place((RectTransform)openButton.transform, new Vector2(0f, 0.5f), center,
            new Vector2(UIBuilder.MenuCenterX, MenuButtonY), MenuButtonSize);
    }

    private void BuildOverlay(RectTransform canvasRoot)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 bottomCenter = new Vector2(0.5f, 0f);
        Vector2 topRight = new Vector2(1f, 1f);

        // Fundo escurecido que cobre a tela inteira e bloqueia cliques no que esta atras
        Image dim = UIBuilder.CreateImage("TutorialOverlay", canvasRoot, new Color(0f, 0f, 0f, 0.8f), true);
        UIBuilder.Stretch(dim.rectTransform);
        overlay = dim.gameObject;

        Image border = UIBuilder.CreateImage("Borda", dim.transform, UIBuilder.Accent, false);
        UIBuilder.Place(border.rectTransform, center, center, Vector2.zero, CardSize + new Vector2(10f, 10f));

        Image card = UIBuilder.CreateImage("Card", dim.transform, new Color(0.10f, 0.075f, 0.06f, 1f), true);
        UIBuilder.Place(card.rectTransform, center, center, Vector2.zero, CardSize);

        titleText = UIBuilder.CreateText("Titulo", card.transform, "", 54f, UIBuilder.AccentText,
            TextAlignmentOptions.Center, FontStyles.Bold);
        UIBuilder.Place(titleText.rectTransform, topCenter, topCenter, new Vector2(0f, -32f), new Vector2(900f, 72f));

        bodyText = UIBuilder.CreateText("Texto", card.transform, "", 30f, Color.white,
            TextAlignmentOptions.TopLeft);
        UIBuilder.Place(bodyText.rectTransform, topCenter, topCenter, new Vector2(0f, -125f), new Vector2(980f, 375f));

        pageText = UIBuilder.CreateText("Pagina", card.transform, "", 26f, UIBuilder.SoftWhite,
            TextAlignmentOptions.Center);
        UIBuilder.Place(pageText.rectTransform, bottomCenter, bottomCenter, new Vector2(0f, 100f), new Vector2(200f, 30f));

        backButton = UIBuilder.CreateButton("Btn_Voltar", card.transform, "Voltar", new Vector2(200f, 64f), 28f,
            UIBuilder.Muted, Back);
        UIBuilder.Place((RectTransform)backButton.transform, bottomCenter, bottomCenter,
            new Vector2(-250f, 30f), new Vector2(200f, 64f));

        nextButton = UIBuilder.CreateButton("Btn_Proximo", card.transform, "Próximo", new Vector2(200f, 64f), 28f,
            UIBuilder.Accent, Next);
        UIBuilder.Place((RectTransform)nextButton.transform, bottomCenter, bottomCenter,
            new Vector2(250f, 30f), new Vector2(200f, 64f));

        Button skipButton = UIBuilder.CreateButton("Btn_Pular", card.transform, "Pular", new Vector2(130f, 50f), 24f,
            UIBuilder.Muted, Close);
        UIBuilder.Place((RectTransform)skipButton.transform, topRight, topRight,
            new Vector2(-24f, -24f), new Vector2(130f, 50f));

        overlay.SetActive(false);
    }

    // ------------------------------------------------------------------
    // Navegacao
    // ------------------------------------------------------------------

    private void HandleStateChanged(GameManager.GameState state)
    {
        // O botao "Como jogar" so existe no menu principal
        if (openButton != null)
            openButton.gameObject.SetActive(state == GameManager.GameState.Menu);

        // Se a partida comecar com o tutorial aberto, fecha
        if (state != GameManager.GameState.Menu && overlay != null && overlay.activeSelf)
            Close();
    }

    private void OpenFromButton()
    {
        root.PlayClick();
        Open();
    }

    private void Open()
    {
        page = 0;
        ShowPage();
        overlay.SetActive(true);
    }

    private void Close()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();

        if (overlay.activeSelf)
            root.PlayClick();

        overlay.SetActive(false);
    }

    private void Next()
    {
        if (page >= titles.Length - 1)
        {
            Close();
            return;
        }

        root.PlayClick();
        page++;
        ShowPage();
    }

    private void Back()
    {
        if (page <= 0)
            return;

        root.PlayClick();
        page--;
        ShowPage();
    }

    private void ShowPage()
    {
        titleText.text = titles[page];
        bodyText.text = bodies[page];
        pageText.text = $"{page + 1} / {titles.Length}";

        backButton.gameObject.SetActive(page > 0);
        UIBuilder.SetButtonLabel(nextButton, page == titles.Length - 1 ? "Entendi!" : "Próximo");
    }
}