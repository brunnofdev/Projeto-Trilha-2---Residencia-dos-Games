using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [Header("Painéis de UI")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject resultPanel;

    [Header("Textos da HUD")]
    [SerializeField] private TextMeshProUGUI textAttempts;
    [SerializeField] private TextMeshProUGUI textProgress;
    [SerializeField] private TextMeshProUGUI textCurrentTool;
    [SerializeField] private GameObject controlsPanel;

    [Header("Imagem de Resultado")]
    [SerializeField] private Image resultTitleImage;
    [SerializeField] private Sprite victorySprite;
    [SerializeField] private Sprite defeatSprite;

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        hudPanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    public void ShowGameHUD()
    {
        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(true);
        resultPanel.SetActive(false);
    }

    public void UpdateHUD(int currentAttempts, int maxAttempts, int currentProgress, int totalProgress, bool unlimitedAttempts = false)
    {
        // Modo Livre: tentativas ilimitadas (texto curto para caber na caixa da HUD)
        textAttempts.text = unlimitedAttempts
            ? "Tentativas: --"
            : $"Tentativas: {currentAttempts}/{maxAttempts}";
        textProgress.text = $"Progresso: {currentProgress}/{totalProgress}";
    }

    public void UpdateToolUI(string toolName)
{
    if (textCurrentTool != null)
    {
        textCurrentTool.text = $"Ferramenta: {toolName}";
    }
}

void Update()
{
    if (hudPanel.activeSelf && Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
    {
        ToggleControlsPanel();
    }
}
public void ToggleControlsPanel()
{
    if (controlsPanel != null)
    {
        controlsPanel.SetActive(!controlsPanel.activeSelf);
    }
}

    public void ShowResult(bool victory)
    {
        hudPanel.SetActive(false);
        resultPanel.SetActive(true);

        if (victory)
        {
            resultTitleImage.sprite = victorySprite;
        }
        else
        {
            resultTitleImage.sprite = defeatSprite;
        }
    }

    public void RestartGame()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public void QuitGame()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}