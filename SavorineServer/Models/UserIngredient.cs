namespace SavorineServer.Models;

public class UserIngredient
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public string IngredientId { get; set; } = null!;
    public int Count { get; set; }
}
