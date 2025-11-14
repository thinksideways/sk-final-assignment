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
    public DbSet<Ability> Abilities { get; set; }
    public GameContext(DbContextOptions<GameContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        // Configure TPH for Character hierarchy
        modelBuilder.Entity<Character>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Player>("Player")
            .HasValue<Goblin>("Goblin");

        // Configure TPH for Abilities (and these ridiculous GoblinAbility and PlayerAbility classes)
        modelBuilder.Entity<Ability>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<PlayerAbility>("PlayerAbility")
            .HasValue<GoblinAbility>("GoblinAbility");

        // Configure many-to-many relationship between Character and Ability
        modelBuilder.Entity<Character>()
            .HasMany(c => c.Abilities)
            .WithMany(a => a.Characters)
            .UsingEntity(j => j.ToTable("CharacterAbilities"));
        
        modelBuilder.Entity<UserRole>().HasNoKey();
        modelBuilder.Entity<UserRole>()
            .HasKey(userRole => new { userRole.UserId, userRole.RoleId });
        
        modelBuilder.Entity<RolePermission>().HasNoKey();
        modelBuilder.Entity<RolePermission>()
            .HasKey(rolePermission => new { rolePermission.RoleId, rolePermission.PermissionId });

        modelBuilder.Entity<UserRole>()
            .HasOne(userRole => userRole.User)
            .WithMany(user => user.UserRoles);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rolePermission => rolePermission.Role)
            .WithMany(role => role.RolePermissions);

        base.OnModelCreating(modelBuilder);
    }
}