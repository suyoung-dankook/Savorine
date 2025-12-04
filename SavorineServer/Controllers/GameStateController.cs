using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SavorineServer.Data;
using SavorineServer.Dtos;
using SavorineServer.Models;

namespace SavorineServer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameStateController : ControllerBase
{
    private readonly AppDbContext _db;

    public GameStateController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");
        return int.Parse(sub!);
    }

    [HttpGet]
    public async Task<ActionResult<GameStateDto>> GetGameState()
    {
        var userId = GetUserId();

        var state = await _db.UserGameStates
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (state == null)
        {
            return NotFound();
        }

        var ingredients = await _db.UserIngredients
            .Where(i => i.UserId == userId)
            .ToListAsync();

        var recipes = await _db.UserRecipes
            .Where(r => r.UserId == userId)
            .Select(r => r.RecipeId)
            .ToListAsync();

        var animals = await _db.UserAnimals
            .Where(a => a.UserId == userId)
            .Select(a => a.AnimalId)
            .ToListAsync();

        var furnitures = await _db.UserFurnitures
            .Where(f => f.UserId == userId)
            .Select(f => f.FurnitureId)
            .ToListAsync();

        var dto = new GameStateDto
        {
            BonusPoint = state.BonusPoint,
            LastCookedRecipeId = state.LastCookedRecipeId,
            LastVisitedAnimalId = state.LastVisitedAnimalId,
            EquippedAnimalId = state.EquippedAnimalId,
            EquippedWallId = state.EquippedWallId,
            EquippedFloorId = state.EquippedFloorId,
            EquippedTableId = state.EquippedTableId,
            EquippedDecorationId = state.EquippedDecorationId,
            Ingredients = ingredients.Select(i => new IngredientEntryDto
            {
                IngredientId = i.IngredientId,
                Count = i.Count
            }).ToList(),
            UnlockedRecipeIds = recipes,
            OwnedAnimalIds = animals,
            OwnedFurnitureIds = furnitures
        };

        return dto;
    }

    [HttpPost]
    public async Task<IActionResult> SaveGameState(GameStateDto dto)
    {
        var userId = GetUserId();

        var state = await _db.UserGameStates
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (state == null)
        {
            state = new UserGameState { UserId = userId };
            _db.UserGameStates.Add(state);
        }

        state.BonusPoint = dto.BonusPoint;
        state.LastCookedRecipeId = dto.LastCookedRecipeId;
        state.LastVisitedAnimalId = dto.LastVisitedAnimalId;
        state.EquippedAnimalId = dto.EquippedAnimalId;
        state.EquippedWallId = dto.EquippedWallId;
        state.EquippedFloorId = dto.EquippedFloorId;
        state.EquippedTableId = dto.EquippedTableId;
        state.EquippedDecorationId = dto.EquippedDecorationId;

        var ingredients = _db.UserIngredients.Where(i => i.UserId == userId);
        _db.UserIngredients.RemoveRange(ingredients);

        var recipes = _db.UserRecipes.Where(r => r.UserId == userId);
        _db.UserRecipes.RemoveRange(recipes);

        var animals = _db.UserAnimals.Where(a => a.UserId == userId);
        _db.UserAnimals.RemoveRange(animals);

        var furnitures = _db.UserFurnitures.Where(f => f.UserId == userId);
        _db.UserFurnitures.RemoveRange(furnitures);

        await _db.SaveChangesAsync();

        var newIngredients = dto.Ingredients.Select(i => new UserIngredient
        {
            UserId = userId,
            IngredientId = i.IngredientId,
            Count = i.Count
        });

        var newRecipes = dto.UnlockedRecipeIds.Select(id => new UserRecipe
        {
            UserId = userId,
            RecipeId = id
        });

        var newAnimals = dto.OwnedAnimalIds.Select(id => new UserAnimal
        {
            UserId = userId,
            AnimalId = id
        });

        var newFurnitures = dto.OwnedFurnitureIds.Select(id => new UserFurniture
        {
            UserId = userId,
            FurnitureId = id
        });

        await _db.UserIngredients.AddRangeAsync(newIngredients);
        await _db.UserRecipes.AddRangeAsync(newRecipes);
        await _db.UserAnimals.AddRangeAsync(newAnimals);
        await _db.UserFurnitures.AddRangeAsync(newFurnitures);

        await _db.SaveChangesAsync();

        return Ok();
    }
}
