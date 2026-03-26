using BadIceCream.src.core;

namespace BadIceCream.src;

/// <summary>
/// Programul creaaza jocul si-l ruleaza
/// </summary>
internal static class Program
{
    /// <summary>
    /// Main, STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    /// </summary>
    [System.STAThread]
    public static void Main()
    {
        Game game = new();
        game.Run();
    }
}