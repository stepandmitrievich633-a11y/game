#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// ══════════════════════════════════════════════════════
///  Tower Defense — ОДНА КНОПКА СОБИРАЕТ ВЕСЬ ПРОЕКТ
///  Меню: Tools → Tower Defense → 🚀 Setup Full Project
/// ══════════════════════════════════════════════════════
/// </summary>
public class ProjectSetup : EditorWindow
{
    [MenuItem("Tools/Tower Defense/🚀 Setup Full Project", priority = 1)]
    public static void ShowWindow()
    {
        var win = GetWindow<ProjectSetup>("TD Setup");
        win.minSize = new Vector2(460, 400);
    }

    private string log = "";
    private Vector2 scroll;

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("🏰  Tower Defense — Project Setup", EditorStyles.boldLabel);
        GUILayout.Label("Rupakov S. | 214.32", EditorStyles.miniLabel);
        GUILayout.Space(5);

        EditorGUILayout.HelpBox(
            "Одна кнопка создаёт: папки, префабы, сцены MainMenu и Game, " +
            "добавляет сцены в Build Settings и открывает Game. " +
            "После — импортируй Mixamo-персонажа в Assets/Animations/ и назначь клипы.",
            MessageType.Info);

        GUILayout.Space(8);
        GUI.backgroundColor = new Color(0.3f, 0.7f, 0.3f);
        if (GUILayout.Button("🚀  Создать полный проект", GUILayout.Height(52)))
            RunFullSetup();
        GUI.backgroundColor = Color.white;

        GUILayout.Space(8);
        GUILayout.Label("Отдельные шаги:", EditorStyles.boldLabel);
        if (GUILayout.Button("📁  Создать папки"))             { CreateFolders(); }
        if (GUILayout.Button("📦  Создать Prefab-ы"))          { PrefabBuilder.BuildAll();          Log("Prefab-ы созданы."); }
        if (GUILayout.Button("🏠  Собрать сцену MainMenu"))    { MainMenuSceneBuilder.Build();       Log("MainMenu собрана."); }
        if (GUILayout.Button("🎮  Собрать сцену Game"))        { GameSceneBuilder.Build();           Log("Game собрана.");     }
        if (GUILayout.Button("⚙️  Добавить в Build Settings")) { AddToBuild();                       }
        if (GUILayout.Button("🔗  Привязать Enemy prefab"))    { LinkEnemyPrefab(); }

        GUILayout.Space(6);
        GUILayout.Label("Лог:", EditorStyles.boldLabel);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(110));
        GUILayout.TextArea(log, GUILayout.ExpandHeight(true));
        GUILayout.EndScrollView();
    }

    private void RunFullSetup()
    {
        log = "";
        Log("=== Tower Defense — Full Setup ===");
        Log("1/5 Папки...");       CreateFolders();
        Log("2/5 Prefab-ы...");    PrefabBuilder.BuildAll();
        Log("3/5 MainMenu...");    MainMenuSceneBuilder.Build();
        Log("4/5 Game...");        GameSceneBuilder.Build();
        Log("5/5 Build Settings..."); AddToBuild();
        LinkEnemyPrefab();
        // Привязка башен к ShopUI теперь внутри GameSceneBuilder.Build()
        Log("✅ Готово! Открываем Game...");
        EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        Repaint();
    }

    private void CreateFolders()
    {
        foreach (var f in new[]
        {
            "Assets/Scripts/Core", "Assets/Scripts/UI",
            "Assets/Scripts/Effects", "Assets/Scripts/Editor",
            "Assets/Scenes", "Assets/Prefabs",
            "Assets/Materials", "Assets/Animations",
            "Assets/Audio", "Assets/Resources"
        })
            System.IO.Directory.CreateDirectory(f);

        AssetDatabase.Refresh();
        Log("Папки созданы.");
    }

    private void AddToBuild()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity",     true),
        };
        Log("Build Settings: MainMenu(0), Game(1).");
    }

    private void LinkEnemyPrefab()
    {
        var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy.prefab");
        if (enemyPrefab == null) { Log("⚠️ Enemy.prefab не найден."); return; }

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        foreach (var root in scene.GetRootGameObjects())
        {
            var wm = root.GetComponent<WaveManager>();
            if (wm == null) wm = root.GetComponentInChildren<WaveManager>(true);
            if (wm != null)
            {
                wm.enemyPrefab = enemyPrefab;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Log("Enemy prefab привязан к WaveManager.");
                return;
            }
        }
        Log("⚠️ WaveManager не найден.");
    }

    private void LinkTowerPrefabs()
    {
        var arrowPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ArrowTower.prefab");
        var cannonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CannonTower.prefab");
        var icePrefab    = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/IceTower.prefab");

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        foreach (var root in scene.GetRootGameObjects())
        {
            var shopUI = root.GetComponentInChildren<ShopUI>(true);
            if (shopUI == null) continue;

            shopUI.shopItems.Clear();
            if (arrowPrefab != null)
            {
                var arrowTower = arrowPrefab.GetComponent<TowerBase>();
                shopUI.shopItems.Add(new TowerShopItem { data = arrowTower?.data, prefab = arrowPrefab });
            }
            if (cannonPrefab != null)
            {
                var cannonTower = cannonPrefab.GetComponent<TowerBase>();
                shopUI.shopItems.Add(new TowerShopItem { data = cannonTower?.data, prefab = cannonPrefab });
            }
            if (icePrefab != null)
            {
                var iceTower = icePrefab.GetComponent<TowerBase>();
                shopUI.shopItems.Add(new TowerShopItem { data = iceTower?.data, prefab = icePrefab });
            }

            // Кнопка магазина
            var btnPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TowerShopButton.prefab");
            if (btnPrefab) shopUI.towerButtonPrefab = btnPrefab;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Log("Башни привязаны к ShopUI.");
            return;
        }
    }

    private void Log(string msg)
    {
        log += msg + "\n";
        Debug.Log("[TD Setup] " + msg);
        Repaint();
    }
}

// ── Quick Build без окна ─────────────────────────────────────────────────────
public static class TDQuickBuild
{
    [MenuItem("Tools/Tower Defense/⚡ Quick Build (без окна)", priority = 2)]
    public static void Build()
    {
        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        System.IO.Directory.CreateDirectory("Assets/Materials");
        System.IO.Directory.CreateDirectory("Assets/Animations");
        System.IO.Directory.CreateDirectory("Assets/Scenes");

        PrefabBuilder.BuildAll();
        MainMenuSceneBuilder.Build();
        GameSceneBuilder.Build();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity",     true),
        };

        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        Debug.Log("[TD] ✅ Проект собран. Сцена Game открыта.");
    }
}
#endif
