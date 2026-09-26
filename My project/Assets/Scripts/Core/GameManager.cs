using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton — управляет общим состоянием Tower Defense.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public WaveManager    waveManager;
    public GoldManager    goldManager;
    public SplashScreen   splashScreen;

    [Header("Base HP")]
    public int baseHP    = 20;
    public int currentHP;

    public bool IsGameOver { get; private set; }
    public bool IsGameWon  { get; private set; }

    public event System.Action<int> OnHPChanged;
    public event System.Action      OnGameOver;
    public event System.Action      OnGameWon;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        currentHP = baseHP;

        if (splashScreen != null)
            splashScreen.OnSplashFinished += StartGame;
        else
            StartGame();
    }

    private void StartGame()
    {
        waveManager?.StartWaves();
    }

    /// <summary>Враг добрался до базы — снимаем HP.</summary>
    public void DamageBase(int amount)
    {
        if (IsGameOver || IsGameWon) return;
        currentHP = Mathf.Max(0, currentHP - amount);
        OnHPChanged?.Invoke(currentHP);

        if (currentHP <= 0) TriggerGameOver();
    }

    private void TriggerGameOver()
    {
        IsGameOver = true;
        Time.timeScale = 0f;
        OnGameOver?.Invoke();
    }

    public void TriggerWin()
    {
        IsGameWon = true;
        Time.timeScale = 0f;
        OnGameWon?.Invoke();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame() => Application.Quit();
}
