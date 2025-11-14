using Microsoft.Extensions.DependencyInjection;
﻿using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Security;
using sk_final_assignment.Data;
using sk_final_assignment.Models;
using sk_final_assignment.Helpers;
using sk_final_assignment.Services;

namespace sk_final_assignment;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        var serviceCollection = new ServiceCollection();
        Startup.ConfigureServices(serviceCollection);

        var serviceProvider = serviceCollection.BuildServiceProvider();
        
        var gameEngine = serviceProvider.GetService<GameEngine>();
        gameEngine?.Run();

    }
}
