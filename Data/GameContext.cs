using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using sk_final_assignment.Models;

namespace sk_final_assignment.Data;

public class GameContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles {get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Character> Characters { get; set; }
    public DbSet<Ability> Abilities { get; set; }*/
    public GameContext(DbContextOptions<GameContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}