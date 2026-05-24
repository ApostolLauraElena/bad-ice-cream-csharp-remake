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
using BICGame.src.characters;
using BICGame.src.map;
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
        /// Verifies that QueueFree marks the player as invalid.
        /// </summary>
        [TestMethod]
        public void QueueFree_ShouldInvalidatePlayer()
        {
            Player? player = new Player(TestGameContext.Game, new Vector2(50, 50));

            player.QueueFree();

            Assert.IsFalse(Node.IsValid(ref player));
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
    }
}
