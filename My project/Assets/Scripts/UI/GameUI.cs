using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// HUD игры: золото, HP базы, номер волны, сообщения.
/// </summary>
public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI messageText;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject shopPanel;
    public GameObject pausePanel;

    [Header("Buttons")]
    public Button shopButton;
    public Button pauseButton;
    public Button restartButton;
    public Button menuButton;
    public Button winMenuButton;
    public Button resumeButton;

    private Coroutine messageCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (GoldManager.Instance)  GoldManager.Instance.OnGoldChanged   += UpdateGold;
        if (GameManager.Instance)
        {
            GameManager.Instance.OnHPChanged  += UpdateHP;
            GameManager.Instance.OnGameOver   += ShowGameOver;
            GameManager.Instance.OnGameWon    += ShowWin;
        }
        if (WaveManager.Instance)
        {
            WaveManager.Instance.OnWaveStarted   += UpdateWave;
            WaveManager.Instance.OnWaveCompleted += OnWaveComplete;
        }
    }

    private void OnDisable()
    {
        if (GoldManager.Instance)  GoldManager.Instance.OnGoldChanged   -= UpdateGold;
        if (GameManager.Instance)
        {
            GameManager.Instance.OnHPChanged  -= UpdateHP;
            GameManager.Instance.OnGameOver   -= ShowGameOver;
            GameManager.Instance.OnGameWon    -= ShowWin;
        }
        if (WaveManager.Instance)
        {
            WaveManager.Instance.OnWaveStarted   -= UpdateWave;
            WaveManager.Instance.OnWaveCompleted -= OnWaveComplete;
        }
    }

    private void Start()
    {
        gameOverPanel?.SetActive(false);
        winPanel?.SetActive(false);
        pausePanel?.SetActive(false);
        shopPanel?.SetActive(false);

        shopButton?.onClick.AddListener(ToggleShop);
        pauseButton?.onClick.AddListener(TogglePause);
        restartButton?.onClick.AddListener(() => GameManager.Instance.RestartGame());
        menuButton?.onClick.AddListener(() => GameManager.Instance.GoToMainMenu());
        winMenuButton?.onClick.AddListener(() => GameManager.Instance.GoToMainMenu());
        resumeButton?.onClick.AddListener(TogglePause);

        UpdateGold(GoldManager.Instance?.Gold ?? 0);
        UpdateHP(GameManager.Instance?.currentHP ?? 20);
        UpdateWave(0, WaveManager.Instance?.waves.Count ?? 0);
    }

    private void UpdateGold(int amount)
    {
        if (goldText) goldText.text = $" {amount}";
    }

    private void UpdateHP(int hp)
    {
        if (hpText) hpText.text = $" {hp}";
        if (hp <= 5 && hpText) hpText.color = Color.red;
    }

    private void UpdateWave(int index, int total)
    {
        if (waveText) waveText.text = $"Волна {index + 1} / {total}";
    }

    private void OnWaveComplete(int index)
    {
        ShowMessage($"Волна {index + 1} пройдена!");
    }

    private void ShowGameOver()
    {
        gameOverPanel?.SetActive(true);
        shopPanel?.SetActive(false);
    }

    private void ShowWin()
    {
        winPanel?.SetActive(true);
        shopPanel?.SetActive(false);
    }

    private void ToggleShop()
    {
        bool active = shopPanel != null && shopPanel.activeSelf;
        shopPanel?.SetActive(!active);
    }

    private void TogglePause()
    {
        bool paused = Time.timeScale == 0f;
        Time.timeScale = paused ? 1f : 0f;
        pausePanel?.SetActive(!paused);
    }

    public void ShowMessage(string msg, float duration = 2.5f)
    {
        if (messageText == null) return;
        if (messageCoroutine != null) StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(ShowMessageRoutine(msg, duration));
    }

    private IEnumerator ShowMessageRoutine(string msg, float duration)
    {
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        messageText.gameObject.SetActive(false);
    }
}
