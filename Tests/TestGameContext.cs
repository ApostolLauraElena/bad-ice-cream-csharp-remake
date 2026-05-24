/******************************************************************************
 *
 *  File: TestGameContext.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Provides a shared Raylib game instance for unit tests.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using Raylib_cs;

namespace BICGame.Tests
{
    /// <summary>
    /// Empty scene used to initialize Game without adding gameplay objects.
    /// </summary>
    internal sealed class EmptyTestScene : IScene
    {
        /// <summary>
        /// Creates an empty root node for tests.
        /// </summary>
        /// <param name="game">Reference to the shared test game.</param>
        /// <returns>An empty scene node.</returns>
        public Node CreateScene(Game game)
        {
            return new Node(game);
        }
    }

    /// <summary>
    /// Shared test helpers for game objects that require a Game reference.
    /// </summary>
    internal static class TestGameContext
    {
        private static readonly Lazy<Game> LazyGame = new(() => new Game(FindAssetsPath(), new EmptyTestScene()));

        /// <summary>
        /// Shared game instance used by unit tests.
        /// </summary>
        public static Game Game => LazyGame.Value;

        /// <summary>
        /// Asserts that an action throws the expected exception type.
        /// </summary>
        /// <typeparam name="TException">Expected exception type.</typeparam>
        /// <param name="action">Action that should throw.</param>
        /// <returns>The captured exception.</returns>
        public static TException Throws<TException>(Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException exception)
            {
                return exception;
            }
            catch (Exception exception)
            {
                Assert.Fail($"Expected {typeof(TException).Name}, but got {exception.GetType().Name}.");
            }

            Assert.Fail($"Expected {typeof(TException).Name}, but no exception was thrown.");
            return null!;
        }

        /// <summary>
        /// Searches upward from the test output folder until the texture folder is found.
        /// </summary>
        /// <returns>Absolute path to BICGame assets/textures.</returns>
        private static string FindAssetsPath()
        {
            DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);
            Exception? diskError = null;

            while (current != null)
            {
                string candidate = Path.Combine(current.FullName, "BICGame", "assets", "textures");

                try
                {
                    if (Directory.Exists(candidate))
                        return candidate;
                }
                catch (Exception exception) when (IsFileAccessException(exception))
                {
                    // Keep walking upward, but remember the disk error for a useful failure message.
                    diskError = exception;
                }

                current = current.Parent;
            }

            try
            {
                // This fallback keeps the error message readable if the folder layout changes.
                return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "BICGame", "assets", "textures"));
            }
            catch (Exception exception) when (IsFileAccessException(exception))
            {
                diskError = exception;
            }

            throw new InvalidOperationException("Could not resolve the test assets path because the disk path could not be inspected.", diskError);
        }

        /// <summary>
        /// Returns true for exceptions commonly raised while resolving test asset paths.
        /// </summary>
        /// <param name="exception">Exception raised by path or directory APIs.</param>
        /// <returns>True when the exception should be handled as a disk access problem.</returns>
        private static bool IsFileAccessException(Exception exception)
        {
            return exception is IOException
                or UnauthorizedAccessException
                or ArgumentException
                or NotSupportedException
                or PathTooLongException;
        }
    }

    /// <summary>
    /// Handles Raylib cleanup after the MSTest run finishes.
    /// </summary>
    [TestClass]
    public sealed class TestLifecycle
    {
        /// <summary>
        /// Closes the Raylib window created by the shared Game instance.
        /// </summary>
        [AssemblyCleanup]
        public static void Cleanup()
        {
            if (Raylib.IsWindowReady())
                Raylib.CloseWindow();
        }
    }
}
