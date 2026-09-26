using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Главное меню Tower Defense.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button quitButton;
    public Button settingsButton;

    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public Button closeSettingsButton;
    public Slider musicSlider;

    [Header("Author")]
    public TextMeshProUGUI authorLabel;

    private void Start()
    {
        if (authorLabel) authorLabel.text = "Rupakov S. | 214.32";

        playButton?.onClick.AddListener(() => SceneManager.LoadScene("Game"));
        quitButton?.onClick.AddListener(QuitGame);
        settingsButton?.onClick.AddListener(() => settingsPanel?.SetActive(true));
        closeSettingsButton?.onClick.AddListener(() => settingsPanel?.SetActive(false));
        settingsPanel?.SetActive(false);

        if (musicSlider)
        {
            musicSlider.value = PlayerPrefs.GetFloat("music_vol", 1f);
            musicSlider.onValueChanged.AddListener(v =>
            {
                PlayerPrefs.SetFloat("music_vol", v);
                AudioListener.volume = v;
            });
        }
    }
    private void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // останавливает Play Mode
    #else
        Application.Quit();
    #endif
    }
}
