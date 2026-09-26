using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Одна кнопка башни в магазине.</summary>
public class TowerShopButton : MonoBehaviour
{
    public Image             iconImage;
    public TextMeshProUGUI   nameText;
    public TextMeshProUGUI   costText;
    public TextMeshProUGUI   descText;
    public Button            buyButton;

    private TowerShopItem item;

    public void Setup(TowerShopItem shopItem)
    {
        item = shopItem;
        if (iconImage && item.icon) iconImage.sprite = item.icon;
        if (nameText)  nameText.text = item.data.displayName;
        if (costText)  costText.text = $"💰 {item.data.cost}";
        if (descText)  descText.text = item.data.description;
        buyButton?.onClick.AddListener(OnBuy);
        UpdateAffordability();
    }

    private void OnBuy()
    {
        TowerPlacer.Instance?.BeginPlacement(item.data, item.prefab);
    }

    public void UpdateAffordability()
    {
        if (buyButton == null || item == null) return;
        buyButton.interactable = GoldManager.Instance.CanAfford(item.data.cost);
    }
}