using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Панель магазина башен. Показывает кнопки для каждого типа башни.
/// </summary>
public class ShopUI : MonoBehaviour
{
    [Header("Tower Configs")]
    public List<TowerShopItem> shopItems = new List<TowerShopItem>();

    [Header("References")]
    public Transform  buttonContainer;
    public GameObject towerButtonPrefab;

    private void Start()
    {
        Debug.Log($"[ShopUI] Start вызван. items={shopItems.Count}, container={buttonContainer}, prefab={towerButtonPrefab}");
        BuildShop();
        Debug.Log($"[ShopUI] BuildShop завершён. Детей в контейнере: {(buttonContainer != null ? buttonContainer.childCount : -1)}");
        if (GoldManager.Instance)
            GoldManager.Instance.OnGoldChanged += _ => RefreshAffordability();
    }

    private void BuildShop()
    {
        Debug.Log($"[ShopUI] BuildShop: удаляю детей, потом создаю {shopItems.Count}");

        foreach (Transform child in buttonContainer) Destroy(child.gameObject);

        foreach (var item in shopItems)
        {
            if (item == null || item.prefab == null)
            {
                Debug.LogWarning($"[ShopUI] Пропускаю item — null");
                continue;
            }
            var go  = Instantiate(towerButtonPrefab, buttonContainer);
            go.name = "TowerShopButton_" + (item.data != null ? item.data.displayName : "NULL");
            var btn = go.GetComponent<TowerShopButton>();
            Debug.Log($"[ShopUI] Создан {go.name}, btn={(btn != null ? "OK" : "NULL")}");
            btn?.Setup(item);
        }
    }

    private void RefreshAffordability()
    {
        foreach (var btn in buttonContainer.GetComponentsInChildren<TowerShopButton>())
            btn.UpdateAffordability();
    }
}

[System.Serializable]
public class TowerShopItem
{
    public TowerData   data;
    public GameObject  prefab;
    public Sprite      icon;
}


