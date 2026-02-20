using Raylib_cs;

namespace Engine;

class Program
{
    static void Main()
    {
        Game.Init();

        while (!Raylib.WindowShouldClose())
        {
            Game.Update();
            Game.Draw();
        }

        Game.Shutdown();
    }
}
