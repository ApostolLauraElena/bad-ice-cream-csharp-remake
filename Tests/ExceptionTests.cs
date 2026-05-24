/******************************************************************************
 *
 *  File: ExceptionTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests the Bad Ice Cream exception hierarchy.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICGame.src.exceptions;
using BICGame.src.map;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for custom game exceptions.
    /// </summary>
    [TestClass]
    public class ExceptionTests
    {
        /// <summary>
        /// Verifies that the base exception preserves its message.
        /// </summary>
        [TestMethod]
        public void BadIceCreamException_ShouldPreserveMessage()
        {
            BadIceCreamException exception = new BadIceCreamException("game error");

            Assert.AreEqual("game error", exception.Message);
        }

        /// <summary>
        /// Verifies that enemy navigation exceptions are enemy exceptions.
        /// </summary>
        [TestMethod]
        public void EnemyNavigationException_ShouldDeriveFromEnemyException()
        {
            EnemyNavigationException exception = new EnemyNavigationException("missing map");

            Assert.IsInstanceOfType(exception, typeof(EnemyException));
        }

        /// <summary>
        /// Verifies that enemy configuration exceptions are gameplay exceptions.
        /// </summary>
        [TestMethod]
        public void EnemyConfigurationException_ShouldDeriveFromGameActionException()
        {
            EnemyConfigurationException exception = new EnemyConfigurationException("missing player");

            Assert.IsInstanceOfType(exception, typeof(GameActionException));
        }

        /// <summary>
        /// Verifies that level file exceptions are setup exceptions.
        /// </summary>
        [TestMethod]
        public void LevelFileException_ShouldDeriveFromGameSetupException()
        {
            LevelFileException exception = new LevelFileException("file missing");

            Assert.IsInstanceOfType(exception, typeof(GameSetupException));
        }

        /// <summary>
        /// Verifies that unknown map object exceptions preserve their message.
        /// </summary>
        [TestMethod]
        public void UnknownMapObjectException_ShouldPreserveMessage()
        {
            UnknownMapObjectException exception = new UnknownMapObjectException("bad object");

            Assert.AreEqual("bad object", exception.Message);
        }

        /// <summary>
        /// Verifies that unknown factory names throw the setup exception instead of falling back silently.
        /// </summary>
        [TestMethod]
        public void MapObjectFactory_ShouldThrowUnknownMapObjectException_ForUnknownWall()
        {
            // Unknown JSON object names should be visible during level loading.
            TestGameContext.Throws<UnknownMapObjectException>(() =>
                MapObjectFactory.CreateWall(TestGameContext.Game, "unknown-wall"));
        }

        /// <summary>
        /// Verifies that missing level files are wrapped in the custom setup exception.
        /// </summary>
        [TestMethod]
        public void LevelManager_ShouldThrowLevelFileException_WhenFileIsMissing()
        {
            Grid grid = new Grid(TestGameContext.Game, 5, 5);
            LevelManager levelManager = new LevelManager(TestGameContext.Game, grid);

            // File IO errors from disk reads are converted to LevelFileException.
            TestGameContext.Throws<LevelFileException>(() =>
                levelManager.LoadLevel("missing-level-file-does-not-exist.json"));
        }

        /// <summary>
        /// Verifies that fruit spawning cannot run before a level was loaded.
        /// </summary>
        [TestMethod]
        public void LevelManager_ShouldThrowFruitCollectionException_WhenSpawningWithoutLevelData()
        {
            Grid grid = new Grid(TestGameContext.Game, 5, 5);
            LevelManager levelManager = new LevelManager(TestGameContext.Game, grid);

            TestGameContext.Throws<FruitCollectionException>(() => levelManager.SpawnNextFruitBatch());
        }
    }
}
