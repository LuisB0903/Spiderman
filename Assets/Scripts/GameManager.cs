using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public RectTransform settingsPanel;
    public RectTransform pausePanel;
    public RectTransform mainMenuPanel;

    private Vector2 originalSettings;
    private Vector2 originalPause;
    private Vector2 originalMainMenu;
    private Vector2 centerPosition = Vector2.zero;
    private bool isPaused = false;


    void Start()
    {
        // Guardamos las posiciones originales
        originalSettings = settingsPanel.anchoredPosition;
        originalPause = pausePanel.anchoredPosition;
        originalMainMenu = mainMenuPanel.anchoredPosition;
        // Nos aseguramos que los paneles estén en sus posiciones originales
        settingsPanel.anchoredPosition = originalSettings;
        pausePanel.anchoredPosition = originalPause;
        mainMenuPanel.anchoredPosition = originalMainMenu;
        DontDestroyOnLoad(gameObject);
        mainMenuPanel.DOAnchorPos(centerPosition, 0.5f).SetUpdate(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().buildIndex == 1)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        pausePanel.DOAnchorPos(originalPause, 0.5f).SetUpdate(true);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        pausePanel.DOAnchorPos(centerPosition, 0.5f).SetUpdate(true);
    }

    public void LoadGame()
    {
        mainMenuPanel.DOAnchorPos(originalMainMenu, 0.5f).SetUpdate(true);
        SceneManager.LoadScene(1);
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.DOAnchorPos(originalPause, 0.5f).SetUpdate(true);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.DOAnchorPos(originalPause, 0.5f).SetUpdate(true);
    }

    public void OpenSettings()
    {
        mainMenuPanel.DOAnchorPos(originalSettings, 0.5f).SetUpdate(true);
        settingsPanel.DOAnchorPos(centerPosition, 0.5f).SetUpdate(true);
    }

    public void CloseSettings()
    {
        settingsPanel.DOAnchorPos(originalSettings, 0.5f).SetUpdate(true);
        mainMenuPanel.DOAnchorPos(centerPosition, 0.5f).SetUpdate(true);
    }

    public void Exit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Para detener el juego en el editor
#endif
    }
}
