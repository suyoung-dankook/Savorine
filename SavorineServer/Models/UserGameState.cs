namespace SavorineServer.Models;

public class UserGameState
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BonusPoint { get; set; }

    public string? LastCookedRecipeId { get; set; }
    public string? LastVisitedAnimalId { get; set; }
    public string? EquippedAnimalId { get; set; }

    public string? EquippedWallId { get; set; }
    public string? EquippedFloorId { get; set; }
    public string? EquippedTableId { get; set; }
    public string? EquippedDecorationId { get; set; }

    public ICollection<UserIngredient> Ingredients { get; set; } = new List<UserIngredient>();
    public ICollection<UserRecipe> Recipes { get; set; } = new List<UserRecipe>();
    public ICollection<UserAnimal> Animals { get; set; } = new List<UserAnimal>();
    public ICollection<UserFurniture> Furnitures { get; set; } = new List<UserFurniture>();
}
