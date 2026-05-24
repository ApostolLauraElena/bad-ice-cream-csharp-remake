/******************************************************************************
 *
 *  File: Logger.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Writes warnings (yellow) and non fatal errors (red) to terminal.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System.Diagnostics;

namespace BICEngine.core.utils;



/// <summary>
/// General class for Showing warnings and non fatal errors to command line
/// </summary>
public static class Logger
{

    /// <summary>
    /// Prints on console a warning with yellow color.
    /// </summary>
    /// <param name="message">Message to be printed</param>
    [Conditional("DEBUG")]
    public static void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARNING] {message}");
        Console.ResetColor();
    }


    /// <summary>
    /// Prints on console a non fatal error with red color.
    /// </summary>
    /// <param name="message">Message to be printed</param>
    [Conditional("DEBUG")]
    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ResetColor();
    }


    /// <summary>
    /// Prints on console a warning with yellow color if the condition is true.
    /// </summary>
    /// <param name="message">Message to be printed</param>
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


    /// <summary>
    /// Prints on console a non fatal error with red color if the condition is true.
    /// </summary>
    /// <param name="message">Message to be printed</param>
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
