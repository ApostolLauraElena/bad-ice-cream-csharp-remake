/******************************************************************************
 *
 *  File: Program.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Entry point of the application.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;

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
        Game game = new("..\\..\\..\\assets\\textures", new InitRoot4());
        game.Run();
    }
}