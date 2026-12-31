using UnityEngine;

/// <summary>
/// Raiz da UI adicionada na versao 1.1.0.
/// Cria um Canvas proprio (por cima do Canvas da cena) e monta os cinco modulos:
///   - ScoreUI        : pontuacao/combo durante o jogo e cartao de resultado
///   - ModeSelectorUI : botoes Classico / Livre / Dificil no menu principal
///   - TutorialUI     : tela "Como jogar"
///   - PauseUI        : menu de pausa (Esc)
///   - SettingsUI     : menu de configuracoes (menu principal e pausa)
///
/// Quem cria este objeto e o GameBootstrap.
/// </summary>
public class ExtraUIRoot : MonoBehaviour
{
    private AudioManager audioManager;

    private void Awake()
    {
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
        {
            Destroy(gameObject);
            return;
        }

        audioManager = FindFirstObjectByType<AudioManager>();
        CameraShake cameraShake = FindFirstObjectByType<CameraShake>();

        Canvas canvas = UIBuilder.CreateOverlayCanvas(transform, "ExtraUI Canvas", 50);
        RectTransform root = (RectTransform)canvas.transform;

        SettingsUI settingsUI = gameObject.AddComponent<SettingsUI>();

        // A ordem importa: o que e criado por ultimo fica por cima.
        gameObject.AddComponent<ScoreUI>().Init(root, gameManager);
        gameObject.AddComponent<ModeSelectorUI>().Init(root, gameManager, this);
        gameObject.AddComponent<TutorialUI>().Init(root, gameManager, this, settingsUI);
        gameObject.AddComponent<PauseUI>().Init(root, gameManager, this, settingsUI);
        settingsUI.Init(root, gameManager, this, audioManager, cameraShake);
    }

    /// <summary>Toca o mesmo som de clique dos botoes que ja existem.</summary>
    public void PlayClick()
    {
        if (audioManager != null)
            audioManager.PlayUIClick();
    }
}