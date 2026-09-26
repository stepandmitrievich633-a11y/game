using UnityEngine;

/// <summary>
/// Система расстановки башен:
///   1. Игрок выбирает башню в Shop
///   2. TowerPlacer показывает призрак-превью
///   3. Клик по разрешённой клетке — ставим башню, списываем золото
/// </summary>
public class TowerPlacer : MonoBehaviour
{
    public static TowerPlacer Instance { get; private set; }

    [Header("Preview")]
    public Material validMaterial;     // зелёный — можно поставить
    public Material invalidMaterial;   // красный — нельзя

    private TowerData   pendingTower;
    private GameObject  previewGO;
    private bool        isPlacing = false;
    private Camera      cam;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start() => cam = Camera.main;

    private void Update()
    {
        if (!isPlacing) return;
        MovePreview();
        if (Input.GetMouseButtonDown(0)) TryPlace();
        if (Input.GetMouseButtonDown(1)) CancelPlacement();
    }

    /// <summary>Вызывается из ShopUI при выборе башни.</summary>
    public void BeginPlacement(TowerData data, GameObject prefab)
    {
        if (!GoldManager.Instance.CanAfford(data.cost))
        {
            GameUI.Instance?.ShowMessage("Недостаточно золота!");
            return;
        }

        CancelPlacement();
        pendingTower = data;

        // Создаём призрак
        previewGO = Instantiate(prefab);
        foreach (var col in previewGO.GetComponentsInChildren<Collider>())
            col.enabled = false;
        isPlacing = true;
    }

    private void MovePreview()
    {
        if (previewGO == null) return;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("Ground")))
        {
            previewGO.transform.position = hit.point;
            bool valid = IsValidPosition(hit.point);
            SetPreviewMaterial(valid ? validMaterial : invalidMaterial);
        }
    }

    private void TryPlace()
    {
        if (previewGO == null) return;
        Vector3 pos = previewGO.transform.position;
        if (!IsValidPosition(pos)) return;
        if (!GoldManager.Instance.SpendGold(pendingTower.cost)) return;

        // Реальная башня
        var tower = previewGO.GetComponent<TowerBase>();
        if (tower != null)
        {
            tower.data = pendingTower;
            tower.Place();
            foreach (var col in previewGO.GetComponentsInChildren<Collider>())
                col.enabled = true;
            // Восстанавливаем нормальные материалы
            SetPreviewMaterial(null);
        }

        previewGO = null;
        isPlacing = false;
        pendingTower = null;
    }

    private void CancelPlacement()
    {
        if (previewGO != null) Destroy(previewGO);
        previewGO = null;
        isPlacing = false;
        pendingTower = null;
    }

    private bool IsValidPosition(Vector3 pos)
    {
        // Нельзя ставить на путь врагов
        var cols = Physics.OverlapSphere(pos, 0.4f, LayerMask.GetMask("Path", "Tower"));
        return cols.Length == 0;
    }

    private void SetPreviewMaterial(Material mat)
    {
        if (previewGO == null || mat == null) return;
        foreach (var r in previewGO.GetComponentsInChildren<Renderer>())
            r.material = mat;
    }
}
