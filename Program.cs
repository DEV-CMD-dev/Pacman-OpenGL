using Pacman;

internal class Program
{
    private static void Main(string[] args)
    {
        using(var game = new Game(800, 800, "Pacman"))
        {
            game.Run();
        }
    }
}