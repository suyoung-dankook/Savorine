namespace SavorineServer.Models;

public class UserFurniture
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public string FurnitureId { get; set; } = null!;
}
