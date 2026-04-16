using System.Diagnostics;

namespace BICEngine.core.utils;



public static class Logger
{

    [Conditional("DEBUG")]
    public static void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARNING] {message}");
        Console.ResetColor();
    }


    [Conditional("DEBUG")]
    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ResetColor();
    }


    [Conditional("DEBUG")]
    public static void WarnIf(bool condition, string message)
    {
        if (condition)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] {message}");
            Console.ResetColor();
        }
    }


    [Conditional("DEBUG")]
    public static void ErrorIf(bool condition, string message)
    {
        if (condition)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }
    }
}
