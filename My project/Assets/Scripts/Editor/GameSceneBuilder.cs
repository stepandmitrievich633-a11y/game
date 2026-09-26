#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class GameSceneBuilder
{
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ── Камера ──────────────────────────────────────────────────────────
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam   = camGO.AddComponent<Camera>();
        cam.clearFlags      = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.07f, 0.12f, 0.07f);
        cam.transform.position = new Vector3(0f, 18f, -6f);
        cam.transform.rotation = Quaternion.Euler(62f, 0f, 0f);
        cam.orthographic = false;
        cam.fieldOfView  = 55f;
        camGO.AddComponent<AudioListener>();

        // ── Свет ────────────────────────────────────────────────────────────
        var lightGO = new GameObject("Directional Light");
        var light   = lightGO.AddComponent<Light>();
        light.type      = LightType.Directional;
        light.color     = new Color(1f, 0.95f, 0.85f);
        light.intensity = 1.3f;
        lightGO.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        // ── Земля ────────────────────────────────────────────────────────────
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(4f, 1f, 4f);
        ground.layer = LayerMask.NameToLayer("Default");
        var groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(0.18f, 0.38f, 0.15f);
        ground.GetComponent<Renderer>().material = groundMat;
        AssetDatabase.CreateAsset(groundMat, "Assets/Materials/GroundMat.mat");

        // ── Путь (визуальный) ────────────────────────────────────────────────
        BuildPathVisual();

        // ── PathManager + Waypoints ──────────────────────────────────────────
        var pathManagerGO = new GameObject("PathManager");
        var pathManager   = pathManagerGO.AddComponent<PathManager>();

        Vector3[] waypointPositions = new Vector3[]
        {
            new Vector3(-15f, 0.1f,  12f),
            new Vector3(-15f, 0.1f,   0f),
            new Vector3( -5f, 0.1f,   0f),
            new Vector3( -5f, 0.1f, -10f),
            new Vector3(  5f, 0.1f, -10f),
            new Vector3(  5f, 0.1f,   5f),
            new Vector3( 15f, 0.1f,   5f),
        };

        for (int i = 0; i < waypointPositions.Length; i++)
        {
            var wp = new GameObject($"Waypoint_{i:00}");
            wp.transform.SetParent(pathManagerGO.transform);
            wp.transform.position = waypointPositions[i];
            pathManager.waypoints.Add(wp.transform);
        }

        // Spawn Point — у первого вейпоинта
        var spawnGO = new GameObject("SpawnPoint");
        spawnGO.transform.position = waypointPositions[0] + Vector3.back * 3f;

        // ── База игрока ──────────────────────────────────────────────────────
        var baseGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseGO.name = "PlayerBase";
        baseGO.transform.position   = waypointPositions[waypointPositions.Length - 1] + new Vector3(2f, 0.5f, 0f);
        baseGO.transform.localScale = new Vector3(2f, 1f, 2f);
        var baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.2f, 0.4f, 0.8f);
        baseGO.GetComponent<Renderer>().material = baseMat;
        AssetDatabase.CreateAsset(baseMat, "Assets/Materials/BaseMat.mat");

        // ── Менеджеры ────────────────────────────────────────────────────────
        var managersGO  = new GameObject("Managers");
        var gm  = managersGO.AddComponent<GameManager>();
        var wm  = managersGO.AddComponent<WaveManager>();
        var gold= managersGO.AddComponent<GoldManager>();
        var tp  = managersGO.AddComponent<TowerPlacer>();
        var ss  = managersGO.AddComponent<SplashScreen>();

        // Ссылки WaveManager
        wm.spawnPoint = spawnGO.transform;

        gm.waveManager  = wm;
        gm.goldManager  = gold;
        gm.splashScreen = ss;

        // Подключим Enemy prefab в WaveManager позже (из PrefabBuilder)
        // — автоматически через LinkPrefabs()

        // ── Canvas ───────────────────────────────────────────────────────────
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // EventSystem — без него кнопки не кликаются
        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<StandaloneInputModule>();

        // ── Splash Panel ─────────────────────────────────────────────────────
        var splashPanel = CreatePanel(canvasGO.transform, "SplashPanel", new Color(0f, 0f, 0f, 1f));
        var splashCG    = splashPanel.AddComponent<CanvasGroup>();

        var authorTMP = CreateTMP(splashPanel.transform, "AuthorText",
            "Rupakov S.", 72, TextAlignmentOptions.Center);
        authorTMP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);

        var groupTMP = CreateTMP(splashPanel.transform, "GroupText",
            "214.32", 48, TextAlignmentOptions.Center);
        groupTMP.color = new Color(0.6f, 0.9f, 0.6f);
        groupTMP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -10);

        var subtitleTMP = CreateTMP(splashPanel.transform, "Subtitle",
            "Tower Defense", 36, TextAlignmentOptions.Center);
        subtitleTMP.color = new Color(0.7f, 0.7f, 0.7f);
        subtitleTMP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -70);

        ss.splashCanvasGroup = splashCG;
        ss.authorText        = authorTMP;
        ss.groupText         = groupTMP;

        // ── HUD Panel ────────────────────────────────────────────────────────
        var hudPanel = new GameObject("HUD");
        hudPanel.transform.SetParent(canvasGO.transform, false);
        StretchFull(hudPanel.AddComponent<RectTransform>());

        // Top bar
        var topBar = CreatePanel(hudPanel.transform, "TopBar", new Color(0f, 0f, 0f, 0.65f));
        var topRect = topBar.GetComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0, 0.9f);
        topRect.anchorMax = Vector2.one;
        topRect.offsetMin = topRect.offsetMax = Vector2.zero;
        topBar.AddComponent<HorizontalLayoutGroup>().padding = new RectOffset(30, 30, 10, 10);
        topBar.GetComponent<HorizontalLayoutGroup>().spacing = 40;
        topBar.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;

        var goldTMP = CreateTMP(topBar.transform, "GoldText",   "150",  40, TextAlignmentOptions.Left);
        var hpTMP   = CreateTMP(topBar.transform, "HPText",     "20",   40, TextAlignmentOptions.Left);
        var waveTMP = CreateTMP(topBar.transform, "WaveText",   "Волна 1/5", 36, TextAlignmentOptions.Left);
        goldTMP.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 60);
        hpTMP.GetComponent<RectTransform>().sizeDelta   = new Vector2(150, 60);
        waveTMP.GetComponent<RectTransform>().sizeDelta = new Vector2(250, 60);

        // Bottom bar
        var bottomBar = CreatePanel(hudPanel.transform, "BottomBar", new Color(0f, 0f, 0f, 0.65f));
        var botRect   = bottomBar.GetComponent<RectTransform>();
        botRect.anchorMin = Vector2.zero;
        botRect.anchorMax = new Vector2(1, 0.09f);
        botRect.offsetMin = botRect.offsetMax = Vector2.zero;
        var botLayout = bottomBar.AddComponent<HorizontalLayoutGroup>();
        botLayout.childAlignment = TextAnchor.MiddleCenter;
        botLayout.spacing = 30;
        botLayout.padding = new RectOffset(30, 30, 10, 10);
        botLayout.childForceExpandWidth = false;

        var shopBtn  = CreateButton(bottomBar.transform, "ShopButton",  "Башни", new Vector2(200, 60), Vector2.zero);
        var pauseBtn = CreateButton(bottomBar.transform, "PauseButton", "Пауза",  new Vector2(180, 60), Vector2.zero);
        shopBtn.GetComponent<Image>().color  = new Color(0.2f, 0.4f, 0.2f);
        pauseBtn.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f);

        // Message Text
        var msgTMP = CreateTMP(hudPanel.transform, "MessageText", "", 44, TextAlignmentOptions.Center);
        msgTMP.color = Color.yellow;
        var msgRect = msgTMP.GetComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0, 0.4f);
        msgRect.anchorMax = new Vector2(1, 0.5f);
        msgRect.offsetMin = msgRect.offsetMax = Vector2.zero;
        msgTMP.gameObject.SetActive(false);

        // ── Shop Panel ───────────────────────────────────────────────────────
        var shopPanel = CreatePanel(hudPanel.transform, "ShopPanel", new Color(0.05f, 0.08f, 0.05f, 0.97f));
        shopPanel.SetActive(false);
        var shopRect  = shopPanel.GetComponent<RectTransform>();
        shopRect.anchorMin = new Vector2(0, 0.09f);
        shopRect.anchorMax = new Vector2(0.35f, 0.9f);
        shopRect.offsetMin = shopRect.offsetMax = Vector2.zero;

        CreateTMP(shopPanel.transform, "ShopTitle", "Башни", 48, TextAlignmentOptions.Center)
            .GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -40);

        // ScrollView
        var scrollGO   = new GameObject("ScrollView");
        scrollGO.transform.SetParent(shopPanel.transform, false);
        var scrollView  = scrollGO.AddComponent<ScrollRect>();
        var scrollRect2 = scrollGO.GetComponent<RectTransform>();
        scrollRect2.anchorMin = new Vector2(0.05f, 0.05f);
        scrollRect2.anchorMax = new Vector2(0.95f, 0.88f);
        scrollRect2.offsetMin = scrollRect2.offsetMax = Vector2.zero;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollGO.transform, false);
        StretchFull(viewport.AddComponent<RectTransform>());
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;

        var content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 1);
        contentRect.anchorMax = Vector2.one;
        contentRect.pivot     = new Vector2(0.5f, 1f);
        contentRect.offsetMin = contentRect.offsetMax = Vector2.zero;
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 12;
        vlg.padding = new RectOffset(15, 15, 15, 15);
        vlg.childControlWidth   = true;
        vlg.childControlHeight  = false;
        vlg.childForceExpandWidth = true;
        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollView.content  = contentRect;
        scrollView.viewport = viewport.GetComponent<RectTransform>();
        scrollView.horizontal = false;

        var shopUI = shopPanel.AddComponent<ShopUI>();
        shopUI.buttonContainer = contentRect;

        // Привязываем данные башен и кнопку прямо здесь,
        // чтобы магазин работал при любом способе запуска билда
        var btnPrefab    = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TowerShopButton.prefab");
        var arrowPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ArrowTower.prefab");
        var cannonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CannonTower.prefab");
        var icePrefab    = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/IceTower.prefab");

        if (btnPrefab != null)
            shopUI.towerButtonPrefab = btnPrefab;
        else
            Debug.LogWarning("[TD GameSceneBuilder] TowerShopButton.prefab не найден — сначала запусти PrefabBuilder.BuildAll()");

        shopUI.shopItems.Clear();
        if (arrowPrefab != null)
        {
            var t = arrowPrefab.GetComponent<TowerBase>();
            shopUI.shopItems.Add(new TowerShopItem { data = t?.data, prefab = arrowPrefab });
        }
        if (cannonPrefab != null)
        {
            var t = cannonPrefab.GetComponent<TowerBase>();
            shopUI.shopItems.Add(new TowerShopItem { data = t?.data, prefab = cannonPrefab });
        }
        if (icePrefab != null)
        {
            var t = icePrefab.GetComponent<TowerBase>();
            shopUI.shopItems.Add(new TowerShopItem { data = t?.data, prefab = icePrefab });
        }

        if (shopUI.shopItems.Count == 0)
            Debug.LogWarning("[TD GameSceneBuilder] Башни не привязаны к ShopUI — префабы башен не найдены. Запусти PrefabBuilder.BuildAll() до GameSceneBuilder.Build().");

        // ── Game Over / Win Panels ───────────────────────────────────────────
        var gameOverPanel = BuildEndPanel(hudPanel.transform, "GameOverPanel",
            "💀 Поражение", new Color(0.4f, 0f, 0f, 0.92f));
        gameOverPanel.SetActive(false);

        var winPanel = BuildEndPanel(hudPanel.transform, "WinPanel",
            "🏆 Победа!", new Color(0f, 0.3f, 0f, 0.92f));
        winPanel.SetActive(false);

        // ── Пауза ────────────────────────────────────────────────────────────
        var pausePanel = CreatePanel(hudPanel.transform, "PausePanel", new Color(0f, 0f, 0f, 0.75f));
        pausePanel.SetActive(false);
        CreateTMP(pausePanel.transform, "PauseTitle", "⏸ Пауза", 72, TextAlignmentOptions.Center);
        var resumeBtn = CreateButton(pausePanel.transform, "ResumeBtn", "Продолжить",
            new Vector2(400, 80), new Vector2(0, -50));

        // ── Привязка GameUI ──────────────────────────────────────────────────
        var gameUI = hudPanel.AddComponent<GameUI>();
        gameUI.goldText      = goldTMP;
        gameUI.hpText        = hpTMP;
        gameUI.waveText      = waveTMP;
        gameUI.messageText   = msgTMP;
        gameUI.gameOverPanel = gameOverPanel;
        gameUI.winPanel      = winPanel;
        gameUI.shopPanel     = shopPanel;
        gameUI.pausePanel    = pausePanel;
        gameUI.shopButton    = shopBtn.GetComponent<Button>();
        gameUI.pauseButton   = pauseBtn.GetComponent<Button>();
        gameUI.restartButton = gameOverPanel.GetComponentInChildren<Button>();
        gameUI.menuButton    = gameOverPanel.GetComponentsInChildren<Button>().Length > 1
                                ? gameOverPanel.GetComponentsInChildren<Button>()[1] : null;
        gameUI.winMenuButton = winPanel.GetComponentInChildren<Button>();
        gameUI.resumeButton  = resumeBtn.GetComponent<Button>();

        // ── Сохраняем сцену ──────────────────────────────────────────────────
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Game.unity");
        Debug.Log("[TD GameSceneBuilder] Сцена Game создана.");
    }

    // ── Path Visual ──────────────────────────────────────────────────────────
    static void BuildPathVisual()
    {
        // Простые Plane-сегменты для пути
        var pathParent = new GameObject("PathVisual");
        var pathMat    = new Material(Shader.Find("Standard"));
        pathMat.color  = new Color(0.55f, 0.45f, 0.3f);
        AssetDatabase.CreateAsset(pathMat, "Assets/Materials/PathMat.mat");

        Vector3[] segments = new Vector3[]
        {
            new Vector3(-15f, 0.02f, 6f),
            new Vector3(-10f, 0.02f, 0f),
            new Vector3(-5f,  0.02f, -5f),
            new Vector3(0f,   0.02f, -10f),
            new Vector3(5f,   0.02f, -2.5f),
            new Vector3(10f,  0.02f, 5f),
        };

        foreach (var pos in segments)
        {
            var seg = GameObject.CreatePrimitive(PrimitiveType.Plane);
            seg.name = "PathSegment";
            seg.transform.SetParent(pathParent.transform);
            seg.transform.position   = pos;
            seg.transform.localScale = new Vector3(0.3f, 1f, 0.3f);
            seg.layer = LayerMask.NameToLayer("Default");
            seg.GetComponent<Renderer>().material = pathMat;
            Object.DestroyImmediate(seg.GetComponent<MeshCollider>());
        }
    }

    // ── End Panel ────────────────────────────────────────────────────────────
    static GameObject BuildEndPanel(Transform parent, string name, string title, Color bg)
    {
        var panel = CreatePanel(parent, name, bg);
        var rect  = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.3f, 0.3f);
        rect.anchorMax = new Vector2(0.7f, 0.7f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        var titleTMP = CreateTMP(panel.transform, "Title", title, 64, TextAlignmentOptions.Center);
        titleTMP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);

        var restartBtn = CreateButton(panel.transform, "RestartBtn", "Заново",
            new Vector2(300, 70), new Vector2(0, -30));
        restartBtn.GetComponent<Image>().color = new Color(0.2f, 0.5f, 0.2f);

        var menuBtn = CreateButton(panel.transform, "MenuBtn", "Меню",
            new Vector2(300, 70), new Vector2(0, -120));
        menuBtn.GetComponent<Image>().color = new Color(0.3f, 0.2f, 0.1f);

        return panel;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        var go   = new GameObject(name);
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
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.alignment = align;
        tmp.color     = Color.white;
        var r = go.GetComponent<RectTransform>();
        r.sizeDelta = new Vector2(800, 80);
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        return tmp;
    }

    static GameObject CreateButton(Transform parent, string name, string label,
        Vector2 size, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f);
        go.AddComponent<Button>();
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta        = size;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;

        var tgo = new GameObject("Text");
        tgo.transform.SetParent(go.transform, false);
        var tmp = tgo.AddComponent<TextMeshProUGUI>();
        tmp.text      = label;
        tmp.fontSize  = 32;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color     = Color.white;
        StretchFull(tgo.GetComponent<RectTransform>());
        return go;
    }

    static void StretchFull(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }
}
#endif
