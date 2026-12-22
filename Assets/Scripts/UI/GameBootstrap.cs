using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Cria sozinho o objeto "ExtraUI" sempre que uma cena com GameManager carrega.
/// Por isso a atualizacao 1.1.0 NAO precisa editar Gameplay.unity nem criar prefabs:
/// basta os scripts existirem em Assets/Scripts.
///
/// Roda no inicio do jogo e de novo a cada carregamento de cena
/// (o botao "Menu" recarrega a cena, entao a UI e recriada).
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        // "-=" antes do "+=" evita se inscrever duas vezes (Editor com Domain Reload desligado)
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        Spawn();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Spawn();
    }

    private static void Spawn()
    {
        GameManager gameManager = Object.FindFirstObjectByType<GameManager>();
        if (gameManager == null)
            return;

        // Ja existe (por exemplo, alguem colocou o ExtraUIRoot na cena manualmente)
        if (Object.FindFirstObjectByType<ExtraUIRoot>() != null)
            return;

        GameObject go = new GameObject("ExtraUI");
        SceneManager.MoveGameObjectToScene(go, gameManager.gameObject.scene);
        go.AddComponent<ExtraUIRoot>(); // o Awake do ExtraUIRoot monta a UI
    }
}
