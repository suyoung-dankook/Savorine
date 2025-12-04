using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class RoomCustomizeUI : MonoBehaviour
{
    [Header("Reference")]
    public RoomManager roomManager;

    [Header("Slot Dropdowns")]
    public TMP_Dropdown wallDropdown;
    public TMP_Dropdown floorDropdown;
    public TMP_Dropdown tableDropdown;
    public TMP_Dropdown decorationDropdown;
    public TMP_Dropdown animalDropdown;

    private List<FurnitureData> wallOptions = new List<FurnitureData>();
    private List<FurnitureData> floorOptions = new List<FurnitureData>();
    private List<FurnitureData> tableOptions = new List<FurnitureData>();
    private List<FurnitureData> decoOptions = new List<FurnitureData>();
    private List<AnimalData> animalOptions = new List<AnimalData>();

    private void OnEnable()
    {
        RefreshOptions();
    }

    public void RefreshOptions()
    {
        if (GameContext.Instance == null) return;

        var ctx = GameContext.Instance;
        var allOwned = ctx.ownedFurniture;

        wallOptions = allOwned.Where(f => f != null && f.type == FurnitureType.Wall).ToList();
        floorOptions = allOwned.Where(f => f != null && f.type == FurnitureType.Floor).ToList();
        tableOptions = allOwned.Where(f => f != null && f.type == FurnitureType.Table).ToList();
        decoOptions = allOwned.Where(f => f != null && f.type == FurnitureType.Decoration).ToList();

        SetupDropdown(wallDropdown, wallOptions, ctx.equippedWall);
        SetupDropdown(floorDropdown, floorOptions, ctx.equippedFloor);
        SetupDropdown(tableDropdown, tableOptions, ctx.equippedTable);
        SetupDropdown(decorationDropdown, decoOptions, ctx.equippedDecoration);

        animalOptions = ctx.ownedAnimals.Where(a => a != null).ToList();
        SetupAnimalDropdown(animalDropdown, animalOptions, ctx.equippedAnimal);
    }


    private void SetupDropdown(TMP_Dropdown dropdown, List<FurnitureData> options, FurnitureData equipped)
    {
        if (dropdown == null) return;

        dropdown.ClearOptions();
        var labels = options.Select(o => o.displayName).ToList();

        if (labels.Count == 0)
        {
            labels.Add("Empty");
        }

        dropdown.AddOptions(labels);

        int idx = 0;
        if (equipped != null)
        {
            int found = options.FindIndex(o => o == equipped);
            if (found >= 0) idx = found;
        }

        dropdown.value = idx;
        dropdown.RefreshShownValue();
    }

    private void SetupAnimalDropdown(TMP_Dropdown dropdown, List<AnimalData> options, AnimalData equipped)
    {
        if (dropdown == null) return;

        dropdown.ClearOptions();
        var labels = options.Select(o => o.displayName).ToList();

        if (labels.Count == 0)
        {
            labels.Add("Empty");
        }

        dropdown.AddOptions(labels);

        int idx = 0;
        if (equipped != null)
        {
            int found = options.FindIndex(o => o == equipped);
            if (found >= 0) idx = found;
        }

        dropdown.value = idx;
        dropdown.RefreshShownValue();
    }

    public void OnClick_Apply()
    {
        var ctx = GameContext.Instance;
        if (ctx == null) return;

        if (wallOptions.Count > 0 && wallDropdown != null && wallDropdown.value < wallOptions.Count)
            ctx.equippedWall = wallOptions[wallDropdown.value];

        if (floorOptions.Count > 0 && floorDropdown != null && floorDropdown.value < floorOptions.Count)
            ctx.equippedFloor = floorOptions[floorDropdown.value];

        if (tableOptions.Count > 0 && tableDropdown != null && tableDropdown.value < tableOptions.Count)
            ctx.equippedTable = tableOptions[tableDropdown.value];

        if (decoOptions.Count > 0 && decorationDropdown != null && decorationDropdown.value < decoOptions.Count)
            ctx.equippedDecoration = decoOptions[decorationDropdown.value];

        if (animalOptions.Count > 0 && animalDropdown != null && animalDropdown.value < animalOptions.Count)
            ctx.equippedAnimal = animalOptions[animalDropdown.value];

        if (roomManager != null)
        {
            roomManager.RefreshRoomView();
            roomManager.OnClick_BackToRoom();
        }
    }
}
