using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomShopUI : MonoBehaviour
{
    [Header("Shop Config")]
    public FurnitureData[] shopFurnitureItems;

    [Header("List UI")]
    public RectTransform itemListContent;
    public GameObject itemButtonPrefab;

    [Header("Detail UI")]
    public Image itemIconImage;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemTypeText;
    public TextMeshProUGUI itemPriceText;
    public TextMeshProUGUI itemDescriptionText;
    public Button buyButton;

    private FurnitureData selectedItem;

    private void OnEnable()
    {
        PopulateShopList();
        UpdateDetailPanel(null);
    }

    private void PopulateShopList()
    {
        foreach (Transform child in itemListContent)
            Destroy(child.gameObject);

        if (shopFurnitureItems == null) return;

        foreach (var item in shopFurnitureItems)
        {
            if (item == null) continue;

            GameObject obj = Instantiate(itemButtonPrefab, itemListContent, false);

            var iconImage = obj.GetComponentInChildren<Image>();
            if (iconImage != null)
            {
                iconImage.sprite = item.sprite;
            }

            var text = obj.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.gameObject.SetActive(false);
            }

            var button = obj.GetComponent<Button>();
            if (button != null)
            {
                var capturedItem = item;
                button.onClick.AddListener(() =>
                {
                    OnClick_SelectItem(capturedItem);
                });
            }
        }
    }


    private void OnClick_SelectItem(FurnitureData item)
    {
        selectedItem = item;
        UpdateDetailPanel(item);
    }

    private void UpdateDetailPanel(FurnitureData item)
    {
        if (item == null)
        {
            if (itemIconImage != null) itemIconImage.sprite = null;
            if (itemNameText != null) itemNameText.text = "Select Item";
            if (itemTypeText != null) itemTypeText.text = "";
            if (itemPriceText != null) itemPriceText.text = "";
            if (itemDescriptionText != null) itemDescriptionText.text = "";
            if (buyButton != null) buyButton.interactable = false;
            return;
        }

        if (itemIconImage != null) itemIconImage.sprite = item.sprite;
        if (itemNameText != null) itemNameText.text = item.displayName;

        if (itemTypeText != null)
            itemTypeText.text = item.type.ToString();

        if (itemPriceText != null)
            itemPriceText.text = $"{item.price} P";

        if (itemDescriptionText != null)
        {
            itemDescriptionText.text = $"Rarity: {item.rarity}\nRoom {item.type} Slot Furniture";
        }

        if (buyButton != null)
            buyButton.interactable = true;
    }

    public void OnClick_BuySelected()
    {
        var ctx = GameContext.Instance;
        if (ctx == null || selectedItem == null) return;

        if (ctx.bonusPoint < selectedItem.price)
        {
            return;
        }

        ctx.bonusPoint -= selectedItem.price;
        ctx.AddFurniture(selectedItem);


    }
}
