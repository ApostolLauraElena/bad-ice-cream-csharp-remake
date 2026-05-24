/******************************************************************************
 *
 *  File: PlayerTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests shared player positioning and lifecycle behavior.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.systems;
using BICGame.src.characters;
using BICGame.src.exceptions;
using BICGame.src.map;
using Raylib_cs;
using System.Numerics;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for the base Player class.
    /// </summary>
    [TestClass]
    public class PlayerTests
    {
        /// <summary>
        /// Test double exposing protected input mapping needed for ability tests.
        /// </summary>
        private sealed class IceAbilityTestPlayer : Player
        {
            /// <summary>
            /// Initializes the test player.
            /// </summary>
            /// <param name="game">Reference to the shared test game.</param>
            public IceAbilityTestPlayer(Game game) : base(game)
            {
            }

            /// <summary>
            /// Configures the protected ice action used by UnhandledInput.
            /// </summary>
            /// <param name="actionName">Action name mapped by the test.</param>
            public void ConfigureIceAction(ActionName actionName)
            {
                _useIceAbility = actionName;
            }
        }

        /// <summary>
        /// Verifies that the constructor stores the initial position.
        /// </summary>
        [TestMethod]
        public void Constructor_ShouldStoreInitialPosition()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(50, 50));

            Assert.AreEqual(new Vector2(50, 50), player.Position);
        }

        /// <summary>
        /// Verifies that grid position conversion divides by tile size.
        /// </summary>
        [TestMethod]
        public void GetPositionOnGrid_ShouldDivideGlobalPositionByTileSize()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(64, 96));

            Assert.AreEqual(new Vector2(2, 3), player.GetPositionOnGrid(Grid.TILE_SIZE));
        }

        /// <summary>
        /// Verifies that invalid tile sizes are handled safely.
        /// </summary>
        [TestMethod]
        public void GetPositionOnGrid_ShouldReturnZero_WhenTileSizeIsZero()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(64, 96));

            Assert.AreEqual(Vector2.Zero, player.GetPositionOnGrid(0));
        }

        /// <summary>
        /// Verifies that QueueFree is deferred until the engine free queue is processed.
        /// </summary>
        [TestMethod]
        public void QueueFree_ShouldKeepPlayerValidUntilFreeQueueRuns()
        {
            Player? player = new Player(TestGameContext.Game, new Vector2(50, 50));

            player.QueueFree();

            // QueueFree only schedules deletion; the Game free queue runs at the end of a frame.
            Assert.IsTrue(Node.IsValid(ref player));
        }

        /// <summary>
        /// Verifies that the player's grid reference can be assigned.
        /// </summary>
        [TestMethod]
        public void MapReference_ShouldStoreAssignedGrid()
        {
            Grid grid = new Grid(TestGameContext.Game, 5, 5);
            Player player = new Player(TestGameContext.Game);

            player.MapReference = grid;

            Assert.AreSame(grid, player.MapReference);
        }

        /// <summary>
        /// Verifies that the ice ability reports a missing grid through the custom player exception.
        /// </summary>
        [TestMethod]
        public void UnhandledInput_ShouldThrowIceAbilityException_WhenGridIsMissing()
        {
            IceAbilityTestPlayer player = new IceAbilityTestPlayer(TestGameContext.Game);
            ActionName testIceAction = new ActionName("test_ice_ability_missing_grid");
            player.ConfigureIceAction(testIceAction);
            InputMap.AddAction(testIceAction, new InputEvent(KeyboardKey.Space));

            // Pressing the configured ability action without a grid should be explicit.
            TestGameContext.Throws<IceAbilityException>(() =>
                player.UnhandledInput(new InputEvent(KeyboardKey.Space)));
        }
    }
}
