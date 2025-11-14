using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using sk_final_assignment.Data;
using sk_final_assignment.Models;

namespace sk_final_assignment.Services;

public class Menu
{
    private readonly GameContext _gameContext;

    public Menu(GameContext gameContext)
    {
        _gameContext = gameContext;
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine("1. Display Rooms");
            Console.WriteLine("2. Display Characters");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayRooms();
                    break;
                case "2":
                    DisplayCharacters();
                    break;
                case "3":
                    return;
                case "99":
                    TestRelationships();
                    break;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }

     public void DisplayRooms()
    {
        var rooms = _gameContext.Rooms.Include(r => r.Characters).ToList();

        foreach (var room in rooms)
        {
            Console.WriteLine($"Room: {room.Name} - {room.Description}");
            foreach (var character in room.Characters)
            {
                Console.WriteLine($"    Character: {character.Name}, Level: {character.Level}");
            }
        }
    }

    public void DisplayCharacters()
    {
        var characters = _gameContext.Characters.ToList();
        if (characters.Any())
        {
            Console.WriteLine("\nCharacters:");
            foreach (var character in characters)
            {
                Console.WriteLine($"Character ID: {character.Id}, Name: {character.Name}, Level: {character.Level}, Room ID: {character.RoomId}");
            }
        }
        else
        {
            Console.WriteLine("No characters available.");
        }
    }

    public void TestRelationships()
    {
        
        var newUser = new User { Username = "plebjimbo999" };
        var newAdminRole = new Role { Name = "Admin" };
        var newPlayerRole = new Role { Name = "Player" };
        
        var adminRoles = _gameContext.Roles.Where(role => role.Id.Equals(1)).ToList();
        var allUsers = _gameContext.Users.ToList();
        newUser.UserRoles = new Collection<UserRole>();

        // serializing data for JSON based seeding
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        var usersJson = JsonSerializer.Serialize(allUsers, jsonOptions);
        var rolesJson = JsonSerializer.Serialize(_gameContext.Roles.ToList(), jsonOptions);
        newUser.UserRoles.Add(new UserRole {UserId = 2, RoleId = 2});

        // _gameContext.Users.Add(newUser);

        // _gameContext.SaveChanges();
        Console.WriteLine("check DB for changes as needed");
    }
}