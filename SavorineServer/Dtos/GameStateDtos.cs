namespace SavorineServer.Dtos;

public class IngredientEntryDto
{
    public string IngredientId { get; set; } = null!;
    public int Count { get; set; }
}

public class GameStateDto
{
    public int BonusPoint { get; set; }

    public string? LastCookedRecipeId { get; set; }
    public string? LastVisitedAnimalId { get; set; }
    public string? EquippedAnimalId { get; set; }

    public string? EquippedWallId { get; set; }
    public string? EquippedFloorId { get; set; }
    public string? EquippedTableId { get; set; }
    public string? EquippedDecorationId { get; set; }

    public List<IngredientEntryDto> Ingredients { get; set; } = new();
    public List<string> UnlockedRecipeIds { get; set; } = new();
    public List<string> OwnedAnimalIds { get; set; } = new();
    public List<string> OwnedFurnitureIds { get; set; } = new();
}
