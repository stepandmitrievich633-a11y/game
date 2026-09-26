#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class MainMenuSceneBuilder
{
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Камера
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags      = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.08f, 0.04f);
        camGO.AddComponent<AudioListener>();

        // Свет
        var lightGO = new GameObject("Directional Light");
        lightGO.AddComponent<Light>().intensity = 1f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // EventSystem — без него кнопки не кликаются
        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<StandaloneInputModule>();

        // Фон
        CreatePanel(canvasGO.transform, "Background", new Color(0.04f, 0.09f, 0.04f));

        // Заголовок
        var titleTMP = CreateTMP(canvasGO.transform, "Title", "🏰 TOWER DEFENSE", 96, TextAlignmentOptions.Center);
        SetAnchored(titleTMP.GetComponent<RectTransform>(), new Vector2(0.5f, 0.78f), new Vector2(1100, 120));

        var subTMP = CreateTMP(canvasGO.transform, "Subtitle", "Защити свою базу!", 40, TextAlignmentOptions.Center);
        subTMP.color = new Color(0.6f, 0.9f, 0.6f);
        SetAnchored(subTMP.GetComponent<RectTransform>(), new Vector2(0.5f, 0.70f), new Vector2(800, 60));

        // Кнопки
        var playBtn  = CreateMenuBtn(canvasGO.transform, "PlayBtn",  "▶  Играть",      new Vector2(0.5f, 0.54f), new Color(0.15f, 0.45f, 0.15f));
        var setBtn   = CreateMenuBtn(canvasGO.transform, "SettBtn",  "⚙  Настройки",   new Vector2(0.5f, 0.44f), new Color(0.2f, 0.2f, 0.2f));
        var quitBtn  = CreateMenuBtn(canvasGO.transform, "QuitBtn",  "✕  Выход",       new Vector2(0.5f, 0.34f), new Color(0.35f, 0.1f, 0.1f));

        // Settings Panel
        var settingsPanel = CreatePanel(canvasGO.transform, "SettingsPanel", new Color(0.05f, 0.1f, 0.05f, 0.97f));
        settingsPanel.SetActive(false);

        var stTitle = CreateTMP(settingsPanel.transform, "Title", "⚙ Настройки", 64, TextAlignmentOptions.Center);
        SetAnchored(stTitle.GetComponent<RectTransform>(), new Vector2(0.5f, 0.65f), new Vector2(700, 80));

        CreateLabel(settingsPanel.transform, "🎵 Громкость", new Vector2(0.5f, 0.55f));
        var musicSlider = CreateSlider(settingsPanel.transform, new Vector2(0.5f, 0.48f));

        var closeStBtn = CreateMenuBtn(settingsPanel.transform, "CloseBtn", "✕ Закрыть",
            new Vector2(0.5f, 0.38f), new Color(0.4f, 0.1f, 0.1f));

        // Авторская строка
        var authorTMP = CreateTMP(canvasGO.transform, "AuthorLabel",
            "Rupakov S. | 214.32", 30, TextAlignmentOptions.Center);
        authorTMP.color = new Color(0.5f, 0.7f, 0.5f);
        var aRect = authorTMP.GetComponent<RectTransform>();
        aRect.anchorMin = new Vector2(0, 0);
        aRect.anchorMax = new Vector2(1, 0.06f);
        aRect.offsetMin = aRect.offsetMax = Vector2.zero;

        // MainMenuUI
        var mmUI = canvasGO.AddComponent<MainMenuUI>();
        mmUI.playButton           = playBtn.GetComponent<Button>();
        mmUI.settingsButton       = setBtn.GetComponent<Button>();
        mmUI.quitButton           = quitBtn.GetComponent<Button>();
        mmUI.settingsPanel        = settingsPanel;
        mmUI.closeSettingsButton  = closeStBtn.GetComponent<Button>();
        mmUI.musicSlider          = musicSlider;
        mmUI.authorLabel          = authorTMP;

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        Debug.Log("[TD MainMenuSceneBuilder] Сцена MainMenu создана.");
    }

    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;
        StretchFull(go.GetComponent<RectTransform>());
        return go;
    }

    static TextMeshProUGUI CreateTMP(Transform parent, string name, string text,
        float size, TextAlignmentOptions align)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size; tmp.alignment = align; tmp.color = Color.white;
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 90);
        return tmp;
    }

    static GameObject CreateMenuBtn(Transform parent, string name, string label,
        Vector2 anchor, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;
        go.AddComponent<Button>();
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = new Vector2(550, 80);
        rect.anchoredPosition = Vector2.zero;

        var tgo = new GameObject("Text");
        tgo.transform.SetParent(go.transform, false);
        var tmp = tgo.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 40; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
        StretchFull(tgo.GetComponent<RectTransform>());
        return go;
    }

    static void CreateLabel(Transform parent, string text, Vector2 anchor)
    {
        var go  = new GameObject("Label");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = 36; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = anchor;
        r.sizeDelta = new Vector2(600, 50);
    }

    static Slider CreateSlider(Transform parent, Vector2 anchor)
    {
        var go = new GameObject("MusicSlider", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var slider = go.AddComponent<Slider>();
        var rect   = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = new Vector2(500, 40);
        slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;

        var bg = new GameObject("BG", typeof(RectTransform));
        bg.transform.SetParent(go.transform, false);
        bg.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
        StretchFull(bg.GetComponent<RectTransform>());

        var fillArea = new GameObject("FillArea", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        StretchFull(fillArea.GetComponent<RectTransform>());
        var fill = new GameObject("Fill", typeof(RectTransform));
        fill.transform.SetParent(fillArea.transform, false);
        fill.AddComponent<Image>().color = new Color(0.2f, 0.6f, 0.2f);
        StretchFull(fill.GetComponent<RectTransform>());

        var handleArea = new GameObject("HandleArea", typeof(RectTransform));
        handleArea.transform.SetParent(go.transform, false);
        StretchFull(handleArea.GetComponent<RectTransform>());
        var handle = new GameObject("Handle", typeof(RectTransform));
        handle.transform.SetParent(handleArea.transform, false);
        var handleImg = handle.AddComponent<Image>(); handleImg.color = Color.white;
        handle.GetComponent<RectTransform>().sizeDelta = new Vector2(40, 40);

        slider.fillRect      = fill.GetComponent<RectTransform>();
        slider.handleRect    = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handleImg;
        return slider;
    }

    static void SetAnchored(RectTransform r, Vector2 anchor, Vector2 size)
    {
        r.anchorMin = r.anchorMax = anchor;
        r.sizeDelta = size;
        r.anchoredPosition = Vector2.zero;
    }

    static void StretchFull(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }
}
#endif
