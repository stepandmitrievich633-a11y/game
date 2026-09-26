#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public static class PrefabBuilder
{
    public static void BuildAll()
    {
        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        System.IO.Directory.CreateDirectory("Assets/Materials");

        BuildEnemy();
        BuildArrowTower();
        BuildCannonTower();
        BuildIceTower();
        BuildProjectile("ArrowProjectile", 0.08f, 0.4f, new Color(0.6f, 0.4f, 0.1f));
        BuildProjectile("CannonBall",      0.18f, 0.18f, Color.black);
        BuildProjectile("IceShard",        0.08f, 0.35f, new Color(0.5f, 0.9f, 1f));
        BuildHitEffect("HitEffect",   new Color(1f, 0.6f, 0f));
        BuildHitEffect("IceEffect",   new Color(0.5f, 0.9f, 1f));
        BuildHitEffect("DeathEffect", new Color(0.8f, 0.2f, 0f));
        BuildHealthBar();
        BuildTowerShopButton();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PrefabBuilder TD] Все префабы созданы.");
    }

    // ── Enemy ────────────────────────────────────────────────────────────────
    static void BuildEnemy()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Enemy";
        go.layer = LayerMask.NameToLayer("Default");

        // Материал — красный
        var mat = GetOrCreateMat("EnemyMat", new Color(0.8f, 0.1f, 0.1f));
        go.GetComponent<Renderer>().material = mat;

        go.AddComponent<EnemyBase>();

        // Health bar (World Space Canvas)
        var hbCanvas  = new GameObject("HealthBarCanvas");
        hbCanvas.transform.SetParent(go.transform);
        hbCanvas.transform.localPosition = new Vector3(0, 1.4f, 0);
        hbCanvas.transform.localScale    = Vector3.one * 0.01f;
        var canvas = hbCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(hbCanvas.transform, false);
        var bgImg = bgGO.AddComponent<Image>();
        bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        var bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(100, 14);

        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(bgGO.transform, false);
        var fillImg = fillGO.AddComponent<Image>();
        fillImg.color = Color.green;
        fillImg.type  = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        var fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;

        var hb = hbCanvas.AddComponent<HealthBar>();
        hb.fillImage = fillImg;

        var enemy = go.GetComponent<EnemyBase>();
        enemy.healthBar = hb;

        SavePrefab(go, "Assets/Prefabs/Enemy.prefab");
    }

    // ── Towers ───────────────────────────────────────────────────────────────
    static void BuildArrowTower()
    {
        var go = BuildTowerBase("ArrowTower", new Color(0.3f, 0.55f, 0.2f), 1.4f);
        var tower = go.GetComponent<TowerBase>();
        tower.data = new TowerData
        {
            type = TowerType.Arrow, displayName = "Лучник",
            cost = 60, upgradeCost = 80, range = 9f,
            fireRate = 1.2f, damage = 12,
            towerColor = new Color(0.3f, 0.55f, 0.2f),
            description = "Быстрая стрельба, средний урон"
        };
        SavePrefab(go, "Assets/Prefabs/ArrowTower.prefab");
    }

    static void BuildCannonTower()
    {
        var go = BuildTowerBase("CannonTower", new Color(0.3f, 0.3f, 0.3f), 1.8f);
        var tower = go.GetComponent<TowerBase>();
        tower.data = new TowerData
        {
            type = TowerType.Cannon, displayName = "Пушка",
            cost = 120, upgradeCost = 150, range = 7f,
            fireRate = 0.5f, damage = 40,
            towerColor = new Color(0.3f, 0.3f, 0.3f),
            description = "Медленно, но очень больно"
        };
        SavePrefab(go, "Assets/Prefabs/CannonTower.prefab");
    }

    static void BuildIceTower()
    {
        var go = BuildTowerBase("IceTower", new Color(0.5f, 0.85f, 1f), 1.6f);
        var tower = go.GetComponent<TowerBase>();
        tower.data = new TowerData
        {
            type = TowerType.Ice, displayName = "Ледяная башня",
            cost = 90, upgradeCost = 110, range = 8f,
            fireRate = 0.8f, damage = 8,
            towerColor = new Color(0.5f, 0.85f, 1f),
            description = "Замедляет врагов"
        };
        SavePrefab(go, "Assets/Prefabs/IceTower.prefab");
    }

    static GameObject BuildTowerBase(string name, Color color, float height)
    {
        // База башни
        var baseGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseGO.name = name;
        baseGO.transform.localScale = new Vector3(1f, 0.4f, 1f);
        var baseMat = GetOrCreateMat(name + "BaseMat", color * 0.7f);
        baseGO.GetComponent<Renderer>().material = baseMat;

        // Ствол (турельная голова)
        var headGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        headGO.name = "TurretHead";
        headGO.transform.SetParent(baseGO.transform);
        headGO.transform.localPosition = new Vector3(0, height, 0);
        headGO.transform.localScale    = new Vector3(0.5f, 0.5f, 0.5f);
        var headMat = GetOrCreateMat(name + "HeadMat", color);
        headGO.GetComponent<Renderer>().material = headMat;

        // Дуло
        var barrelGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrelGO.name = "Barrel";
        barrelGO.transform.SetParent(headGO.transform);
        barrelGO.transform.localPosition = new Vector3(0, 0, 1.2f);
        barrelGO.transform.localScale    = new Vector3(0.25f, 0.6f, 0.25f);
        barrelGO.transform.localRotation = Quaternion.Euler(90, 0, 0);
        barrelGO.GetComponent<Renderer>().material = baseMat;

        // Точка выстрела
        var fpGO = new GameObject("FirePoint");
        fpGO.transform.SetParent(headGO.transform);
        fpGO.transform.localPosition = new Vector3(0, 0, 2.2f);

        // Индикатор дальности
        var indicatorGO = new GameObject("RangeIndicator");
        indicatorGO.transform.SetParent(baseGO.transform);
        indicatorGO.transform.localPosition = Vector3.zero;
        var indicator = indicatorGO.AddComponent<TowerRangeIndicator>();

        // Скрипт башни
        var tower     = baseGO.AddComponent<TowerBase>();
        tower.turretHead      = headGO.transform;
        tower.firePoint       = fpGO.transform;
        tower.rangeIndicator  = indicator;

        // Layer для TowerPlacer overlap check
        baseGO.layer = LayerMask.NameToLayer("Default");

        return baseGO;
    }

    // ── Projectile ───────────────────────────────────────────────────────────
    static void BuildProjectile(string name, float radius, float length, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = name;
        go.transform.localScale = new Vector3(radius, length, radius);
        go.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var mat = GetOrCreateMat(name + "Mat", color);
        go.GetComponent<Renderer>().material = mat;
        go.AddComponent<ProjectileBase>();
        // Убираем коллайдер снаряда чтобы не мешал
        Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
        SavePrefab(go, $"Assets/Prefabs/{name}.prefab");
    }

    // ── Hit / Death Effect ───────────────────────────────────────────────────
    static void BuildHitEffect(string name, Color color)
    {
        var go = new GameObject(name);
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration      = 0.3f;
        main.loop          = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
        main.startSpeed    = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.startSize     = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        main.startColor    = new ParticleSystem.MinMaxGradient(color, Color.white);
        main.maxParticles  = 20;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius    = 0.1f;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = GetOrCreateMat(name + "Mat", color);

        SavePrefab(go, $"Assets/Prefabs/{name}.prefab");
    }

    // ── HealthBar ────────────────────────────────────────────────────────────
    static void BuildHealthBar()
    {
        // Уже встроен в Enemy. Отдельный префаб не нужен.
        Debug.Log("[PrefabBuilder] HealthBar встроен в Enemy prefab.");
    }

    // ── Tower Shop Button ────────────────────────────────────────────────────
    static void BuildTowerShopButton()
    {
        var go   = new GameObject("TowerShopButton");
        go.AddComponent<Image>().color = new Color(0.15f, 0.1f, 0.05f);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(500, 110);

        var layout = go.AddComponent<HorizontalLayoutGroup>();
        layout.padding  = new RectOffset(12, 12, 12, 12);
        layout.spacing  = 12;
        layout.childControlHeight  = true;
        layout.childControlWidth   = false;
        layout.childForceExpandHeight = true;

        // Иконка
        var iconGO = new GameObject("Icon");
        iconGO.transform.SetParent(go.transform, false);
        var iconImg = iconGO.AddComponent<Image>();
        iconImg.color = new Color(0.4f, 0.3f, 0.1f);
        iconGO.GetComponent<RectTransform>().sizeDelta = new Vector2(80, 80);

        // Текстовый блок
        var textBlock = new GameObject("Texts");
        textBlock.transform.SetParent(go.transform, false);
        textBlock.AddComponent<VerticalLayoutGroup>().childForceExpandHeight = false;
        textBlock.GetComponent<RectTransform>().sizeDelta = new Vector2(260, 0);

        var nameTMP = CreateTMP(textBlock.transform, "NameText", "Башня", 30, FontStyles.Bold);
        var descTMP = CreateTMP(textBlock.transform, "DescText", "Описание", 22, FontStyles.Normal);
        descTMP.color = new Color(0.8f, 0.75f, 0.7f);
        var costTMP = CreateTMP(textBlock.transform, "CostText", "💰 60", 26, FontStyles.Bold);
        costTMP.color = new Color(1f, 0.85f, 0.1f);

        // Кнопка
        var btnGO = new GameObject("BuyButton");
        btnGO.transform.SetParent(go.transform, false);
        btnGO.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.2f);
        var btn = btnGO.AddComponent<Button>();
        btnGO.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 80);
        var btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(btnGO.transform, false);
        var btnTMP = btnTextGO.AddComponent<TextMeshProUGUI>();
        btnTMP.text = "🏗";
        btnTMP.fontSize = 36;
        btnTMP.alignment = TextAlignmentOptions.Center;
        StretchFull(btnTextGO.GetComponent<RectTransform>());

        // Скрипт
        var shopBtn = go.AddComponent<TowerShopButton>();
        shopBtn.iconImage = iconImg;
        shopBtn.nameText  = nameTMP;
        shopBtn.descText  = descTMP;
        shopBtn.costText  = costTMP;
        shopBtn.buyButton = btn;

        SavePrefab(go, "Assets/Prefabs/TowerShopButton.prefab");
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    static TextMeshProUGUI CreateTMP(Transform parent, string name, string text,
        float size, FontStyles style)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.fontStyle = style;
        tmp.color     = Color.white;
        return tmp;
    }

    static Material GetOrCreateMat(string name, Color color)
    {
        string path = $"Assets/Materials/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            AssetDatabase.CreateAsset(mat, path);
        }
        return mat;
    }

    static void SavePrefab(GameObject go, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log($"[PrefabBuilder] {path}");
    }

    static void StretchFull(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }
}
#endif
