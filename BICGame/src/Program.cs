using BICEngine.core;
using BICEngine.engine;

namespace BICGame.src;

/// <summary>
/// Program is the entry point to the game
/// </summary>
internal static class Program
{
    /// <summary>
    /// Main, STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    /// </summary>
    [System.STAThread]
    public static void Main()
    {
        Game game = new("..\\..\\..\\assets\\textures", new InitRoot());
        game.Run();
    }
}