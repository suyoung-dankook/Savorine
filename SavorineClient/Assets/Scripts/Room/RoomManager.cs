using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    [Header("Room View Images")]
    public Image wallImage;
    public Image floorImage;
    public Image tableImage;
    public Image decorationImage;
    public Image animalImage;

    [Header("Panels")]
    public GameObject roomPanel;
    public GameObject customizePanel;
    public GameObject shopPanel;

    private void Start()
    {
        if (roomPanel != null) roomPanel.SetActive(true);
        if (customizePanel != null) customizePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);

        RefreshRoomView();
    }

    public void RefreshRoomView()
    {
        var ctx = GameContext.Instance;
        if (ctx == null) return;

        if (wallImage != null)
            wallImage.sprite = ctx.equippedWall != null ? ctx.equippedWall.sprite : null;

        if (floorImage != null)
            floorImage.sprite = ctx.equippedFloor != null ? ctx.equippedFloor.sprite : null;

        if (tableImage != null)
            tableImage.sprite = ctx.equippedTable != null ? ctx.equippedTable.sprite : null;

        if (decorationImage != null)
            decorationImage.sprite = ctx.equippedDecoration != null ? ctx.equippedDecoration.sprite : null;

        AnimalData animalToShow = ctx.equippedAnimal;
        if (animalToShow == null)
            animalToShow = ctx.lastVisitedAnimal;
        if (animalToShow == null && ctx.ownedAnimals.Count > 0)
            animalToShow = ctx.ownedAnimals.FirstOrDefault(a => a != null);

        if (animalImage != null)
        {
            if (animalToShow != null)
            {
                animalImage.sprite = animalToShow.sprite;
                animalImage.gameObject.SetActive(true);
            }
            else
            {
                animalImage.gameObject.SetActive(false);
            }
        }
    }

    public void OnClick_OpenCustomize()
    {
        if (roomPanel != null) roomPanel.SetActive(false);
        if (customizePanel != null) customizePanel.SetActive(true);
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    public void OnClick_OpenShop()
    {
        if (roomPanel != null) roomPanel.SetActive(false);
        if (customizePanel != null) customizePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(true);
    }

    public void OnClick_BackToRoom()
    {
        if (roomPanel != null) roomPanel.SetActive(true);
        if (customizePanel != null) customizePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);

        RefreshRoomView();
    }
}
