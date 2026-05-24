/******************************************************************************
 *
 *  File: HelpSystem.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Locates and opens the compiled user help file.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICGame.src.exceptions;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace BICGame.src.ui;

/// <summary>
/// Opens the compiled CHM help file shipped with the game.
/// </summary>
internal static class HelpSystem
{
    private const string HelpFileName = "BadIceCreamHelp.chm";

    /// <summary>
    /// Tries to open the user help file with the operating system CHM viewer.
    /// </summary>
    /// <returns>True when the launch request was accepted; otherwise, false.</returns>
    public static bool TryOpenUserHelp()
    {
        try
        {
            string helpPath = ResolveHelpFilePath();

            // UseShellExecute lets Windows route the CHM to HTML Help.
            Process.Start(new ProcessStartInfo
            {
                FileName = helpPath,
                UseShellExecute = true
            });

            return true;
        }
        catch (LevelFileException exception)
        {
            Console.WriteLine($"[Help] {exception.Message}");
        }
        catch (Win32Exception exception)
        {
            Console.WriteLine($"[Help] Could not open the help file: {exception.Message}");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"[Help] Could not open the help file: {exception.Message}");
        }

        return false;
    }

    /// <summary>
    /// Resolves the CHM path from either the build output or the project source folder.
    /// </summary>
    /// <returns>Absolute path to the help file.</returns>
    /// <exception cref="LevelFileException">Thrown when the file cannot be found or inspected.</exception>
    private static string ResolveHelpFilePath()
    {
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "src", HelpFileName),
            Path.Combine(AppContext.BaseDirectory, HelpFileName),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "src", HelpFileName)
        ];

        foreach (string candidate in candidates)
        {
            try
            {
                string fullPath = Path.GetFullPath(candidate);

                // File.Exists is kept behind the same guard as the path normalization.
                if (File.Exists(fullPath))
                    return fullPath;
            }
            catch (Exception exception) when (IsFileAccessException(exception))
            {
                throw new LevelFileException($"Could not inspect help file path '{candidate}': {exception.Message}");
            }
        }

        throw new LevelFileException($"Help file '{HelpFileName}' was not found in the build output or project source folder.");
    }

    /// <summary>
    /// Returns true for exceptions commonly raised while resolving disk paths.
    /// </summary>
    /// <param name="exception">Exception raised by path or file APIs.</param>
    /// <returns>True when the exception should be reported as a file access problem.</returns>
    private static bool IsFileAccessException(Exception exception)
    {
        return exception is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or NotSupportedException
            or PathTooLongException;
    }
}
