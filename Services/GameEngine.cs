using System.ComponentModel.Design;

namespace sk_final_assignment.Services;
public class GameEngine
{
    private readonly Menu _menu;

    public GameEngine(Menu menu)
    {
        _menu = menu;
    }

    public void Run()
    {
        Console.WriteLine("yolo");
        _menu.Show();
    }
}