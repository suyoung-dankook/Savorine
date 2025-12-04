using Microsoft.EntityFrameworkCore;
using SavorineServer.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SavorineServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserGameState> UserGameStates => Set<UserGameState>();
    public DbSet<UserIngredient> UserIngredients => Set<UserIngredient>();
    public DbSet<UserRecipe> UserRecipes => Set<UserRecipe>();
    public DbSet<UserAnimal> UserAnimals => Set<UserAnimal>();
    public DbSet<UserFurniture> UserFurnitures => Set<UserFurniture>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<UserGameState>()
            .HasKey(g => g.UserId);

        modelBuilder.Entity<UserGameState>()
            .HasOne(g => g.User)
            .WithOne(u => u.GameState)
            .HasForeignKey<UserGameState>(g => g.UserId);
    }
}
