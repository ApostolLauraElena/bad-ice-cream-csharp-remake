/******************************************************************************
 *
 *  File: MapTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests navigation-map generation and player direction lookup.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICGame.src.characters;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for the BFS navigation map.
    /// </summary>
    [TestClass]
    public class MapTests
    {
        /// <summary>
        /// Creates a navigation map with one player registered on layer 2.
        /// </summary>
        /// <returns>The grid, map, and player used by the test.</returns>
        private static (Grid Grid, Map Map, Player Player) CreateMapWithPlayer()
        {
            Grid grid = new Grid(TestGameContext.Game, 6, 6);
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 2));
            grid.AddChild(player);
            grid.AddCharacter(player, 2, 2);

            Map map = new Map(TestGameContext.Game, grid);
            map.GenerateMap();

            return (grid, map, player);
        }

        /// <summary>
        /// Verifies that the raw matrix dimensions match the grid.
        /// </summary>
        [TestMethod]
        public void Constructor_ShouldCreateMatrixWithGridDimensions()
        {
            Grid grid = new Grid(TestGameContext.Game, 7, 4);
            Map map = new Map(TestGameContext.Game, grid);

            Assert.AreEqual(7, map.GetMap().GetLength(0));
            Assert.AreEqual(4, map.GetMap().GetLength(1));
        }

        /// <summary>
        /// Verifies that player positions are discovered from Grid layer 2.
        /// </summary>
        [TestMethod]
        public void FindPlayersPositions_ShouldReturnRegisteredPlayer()
        {
            (_, Map map, _) = CreateMapWithPlayer();

            Assert.HasCount(1, map.FindPlayersPositions());
        }

        /// <summary>
        /// Verifies the direction from a cell to the right of the player.
        /// </summary>
        [TestMethod]
        public void TryGetDirectionTowardsClosestPlayer_ShouldPointLeft_FromRightCell()
        {
            (_, Map map, _) = CreateMapWithPlayer();

            bool found = map.TryGetDirectionTowardsClosestPlayer(new Vector2(3, 2), out Vector2 direction);

            Assert.IsTrue(found);
            Assert.AreEqual(new Vector2(-1, 0), direction);
        }

        /// <summary>
        /// Verifies the direction from a cell above the player.
        /// </summary>
        [TestMethod]
        public void TryGetDirectionTowardsClosestPlayer_ShouldPointDown_FromUpperCell()
        {
            (_, Map map, _) = CreateMapWithPlayer();

            bool found = map.TryGetDirectionTowardsClosestPlayer(new Vector2(2, 1), out Vector2 direction);

            Assert.IsTrue(found);
            Assert.AreEqual(new Vector2(0, 1), direction);
        }

        /// <summary>
        /// Verifies that blocking walls do not become valid navigation cells.
        /// </summary>
        [TestMethod]
        public void TryGetDirectionTowardsClosestPlayer_ShouldReturnFalse_ForWallCell()
        {
            Grid grid = new Grid(TestGameContext.Game, 5, 5);
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(1, 1));
            grid.AddCharacter(player, 1, 1);
            grid.AddObstacle(2, 1, new IndestructibleWall(TestGameContext.Game));
            Map map = new Map(TestGameContext.Game, grid);

            map.GenerateMap();

            Assert.IsFalse(map.TryGetDirectionTowardsClosestPlayer(new Vector2(2, 1), out _));
        }

        /// <summary>
        /// Verifies that reset clears previously generated directions.
        /// </summary>
        [TestMethod]
        public void ResetMap_ShouldClearGeneratedDirections()
        {
            (_, Map map, _) = CreateMapWithPlayer();

            map.ResetMap();

            Assert.IsFalse(map.TryGetDirectionTowardsClosestPlayer(new Vector2(3, 2), out _));
        }

        /// <summary>
        /// Verifies outside-grid detection, including the height boundary.
        /// </summary>
        [TestMethod]
        public void IsPosOutsideGrid_ShouldReturnTrue_ForHeightBoundary()
        {
            Grid grid = new Grid(TestGameContext.Game, 5, 5);
            Map map = new Map(TestGameContext.Game, grid);

            Assert.IsTrue(map.IsPosOutsideGrid(new Vector2(2, 5)));
        }

        /// <summary>
        /// Verifies that a zero update rate is clamped and still generates directions.
        /// </summary>
        [TestMethod]
        public void Update_ShouldGenerateMap_WhenUpdateRateIsZero()
        {
            Grid grid = new Grid(TestGameContext.Game, 6, 6);
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 2));
            grid.AddCharacter(player, 2, 2);
            Map map = new Map(TestGameContext.Game, grid, updatesPerSecond: 0);

            map.Update(1.1f);

            Assert.IsTrue(map.TryGetDirectionTowardsClosestPlayer(new Vector2(3, 2), out _));
        }

        /// <summary>
        /// Verifies that grid-parented character positions use local coordinates.
        /// </summary>
        [TestMethod]
        public void GetDirectionTowardsClosestPlayer_ShouldUseLocalPosition_ForGridChildCharacter()
        {
            (Grid grid, Map map, _) = CreateMapWithPlayer();
            Character character = new Character(TestGameContext.Game, grid.CellToLocalPosition(3, 2));
            grid.AddChild(character);

            Vector2 direction = map.GetDirectionTowardsClosestPlayer(character);

            Assert.AreEqual(new Vector2(-1, 0), direction);
        }

        /// <summary>
        /// Verifies that away-from-player direction is the inverse of the chase direction.
        /// </summary>
        [TestMethod]
        public void GetDirectionAwayFromPlayers_ShouldInvertDirection()
        {
            (Grid grid, Map map, _) = CreateMapWithPlayer();
            Character character = new Character(TestGameContext.Game, grid.CellToLocalPosition(3, 2));
            grid.AddChild(character);

            Vector2 direction = map.GetDirectionAwayFromPlayers(character);

            Assert.AreEqual(new Vector2(1, 0), direction);
        }
    }
}
