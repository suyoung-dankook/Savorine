namespace SavorineServer.Models;

public class UserRecipe
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public string RecipeId { get; set; } = null!;
}
