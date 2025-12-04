namespace SavorineServer.Models;

public class UserAnimal
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public string AnimalId { get; set; } = null!;
}
