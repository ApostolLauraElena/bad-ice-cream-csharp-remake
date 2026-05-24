/******************************************************************************
 *
 *  File: GridTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests grid coordinates, layers, obstacles, and character tracking.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.exceptions;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for the Grid class and its layer helpers.
    /// </summary>
    [TestClass]
    public class GridTests
    {
        /// <summary>
        /// Creates a grid for tests using the shared game instance.
        /// </summary>
        /// <param name="width">Grid width in cells.</param>
        /// <param name="height">Grid height in cells.</param>
        /// <returns>A new grid instance.</returns>
        private static Grid CreateGrid(int width = 6, int height = 6)
        {
            return new Grid(TestGameContext.Game, width, height);
        }

        /// <summary>
        /// Verifies that constructor dimensions are stored correctly.
        /// </summary>
        [TestMethod]
        public void Constructor_ShouldStoreWidthAndHeight()
        {
            Grid grid = CreateGrid(8, 5);

            Assert.AreEqual(8, grid.Width);
            Assert.AreEqual(5, grid.Height);
        }

        /// <summary>
        /// Verifies that 2D coordinates map to the expected dictionary key.
        /// </summary>
        [TestMethod]
        public void GetKey_ShouldConvertCoordinatesToLinearKey()
        {
            Grid grid = CreateGrid(10, 10);

            Assert.AreEqual(23, grid.GetKey(3, 2));
        }

        /// <summary>
        /// Verifies coordinate checks for cells inside the grid.
        /// </summary>
        [TestMethod]
        public void IsInsideGrid_ShouldReturnTrue_ForInsideCell()
        {
            Grid grid = CreateGrid();

            Assert.IsTrue(grid.IsInsideGrid(3, 4));
        }

        /// <summary>
        /// Verifies coordinate checks for cells outside the grid.
        /// </summary>
        [TestMethod]
        public void IsInsideGrid_ShouldReturnFalse_ForOutsideCell()
        {
            Grid grid = CreateGrid();

            Assert.IsFalse(grid.IsInsideGrid(6, 2));
        }

        /// <summary>
        /// Verifies that playable cells exclude border walls.
        /// </summary>
        [TestMethod]
        public void IsInsidePlayableArea_ShouldExcludeBorder()
        {
            Grid grid = CreateGrid();

            Assert.IsFalse(grid.IsInsidePlayableArea(0, 3));
            Assert.IsTrue(grid.IsInsidePlayableArea(1, 3));
        }

        /// <summary>
        /// Verifies conversion from cell coordinates to local pixel position.
        /// </summary>
        [TestMethod]
        public void CellToLocalPosition_ShouldUseTileSize()
        {
            Grid grid = CreateGrid();

            Assert.AreEqual(new Vector2(96, 64), grid.CellToLocalPosition(3, 2));
        }

        /// <summary>
        /// Verifies conversion from local pixel position to the nearest cell.
        /// </summary>
        [TestMethod]
        public void LocalPositionToCell_ShouldRoundToNearestCell()
        {
            Grid grid = CreateGrid();

            Assert.AreEqual(new Vector2(2, 3), grid.LocalPositionToCell(new Vector2(65, 95)));
        }

        /// <summary>
        /// Verifies conversion from world position to cell when the grid has an offset.
        /// </summary>
        [TestMethod]
        public void WorldPositionToCell_ShouldSubtractGridGlobalPosition()
        {
            Grid grid = CreateGrid();
            grid.Position = new Vector2(64, 64);
            grid.UpdateTree(0f);

            Assert.AreEqual(new Vector2(1, 2), grid.WorldPositionToCell(new Vector2(96, 128)));
        }

        /// <summary>
        /// Verifies that map initialization places indestructible border walls.
        /// </summary>
        [TestMethod]
        public void InitializeMap_ShouldPlaceIndestructibleBorderWalls()
        {
            Grid grid = CreateGrid(5, 5);
            grid.InitializeMap();

            Assert.IsInstanceOfType(grid.GetLayer2Node(0, 0), typeof(IndestructibleWall));
            Assert.IsInstanceOfType(grid.GetLayer2Node(4, 4), typeof(IndestructibleWall));
        }

        /// <summary>
        /// Verifies that outside cells are treated as blocking obstacles.
        /// </summary>
        [TestMethod]
        public void IsBlockingObstacle_ShouldReturnTrue_ForOutsideCell()
        {
            Grid grid = CreateGrid();

            Assert.IsTrue(grid.IsBlockingObstacle(-1, 2));
        }

        /// <summary>
        /// Verifies that a free playable cell accepts an ice wall.
        /// </summary>
        [TestMethod]
        public void TryAddIceWall_ShouldPlaceIceWall_OnFreePlayableCell()
        {
            Grid grid = CreateGrid();

            bool added = grid.TryAddIceWall(2, 2);

            Assert.IsTrue(added);
            Assert.IsInstanceOfType(grid.GetLayer2Node(2, 2), typeof(IceWall));
        }

        /// <summary>
        /// Verifies that occupied cells reject a second ice wall.
        /// </summary>
        [TestMethod]
        public void TryAddIceWall_ShouldReturnFalse_WhenCellIsOccupied()
        {
            Grid grid = CreateGrid();
            grid.TryAddIceWall(2, 2);

            Assert.IsFalse(grid.TryAddIceWall(2, 2));
        }

        /// <summary>
        /// Verifies that an ice wall can be destroyed and removed from layer 2.
        /// </summary>
        [TestMethod]
        public void TryDestroyIceWall_ShouldRemoveExistingIceWall()
        {
            Grid grid = CreateGrid();
            grid.TryAddIceWall(2, 2);

            bool destroyed = grid.TryDestroyIceWall(2, 2);

            Assert.IsTrue(destroyed);
            Assert.IsNull(grid.GetLayer2Node(2, 2));
        }

        /// <summary>
        /// Verifies that destroying ice fails cleanly when no ice wall exists.
        /// </summary>
        [TestMethod]
        public void TryDestroyIceWall_ShouldReturnFalse_WhenNoIceWallExists()
        {
            Grid grid = CreateGrid();

            Assert.IsFalse(grid.TryDestroyIceWall(2, 2));
        }

        /// <summary>
        /// Verifies that toggling an empty line creates ice until the playable border.
        /// </summary>
        [TestMethod]
        public void ToggleIceLineFromCell_ShouldCreateIceLine()
        {
            Grid grid = CreateGrid(6, 5);

            int changedTiles = grid.ToggleIceLineFromCell(2, 2, Vector2.UnitX);

            Assert.AreEqual(2, changedTiles);
            Assert.IsInstanceOfType(grid.GetLayer2Node(3, 2), typeof(IceWall));
            Assert.IsInstanceOfType(grid.GetLayer2Node(4, 2), typeof(IceWall));
        }

        /// <summary>
        /// Verifies that toggling a line that starts with ice destroys contiguous ice.
        /// </summary>
        [TestMethod]
        public void ToggleIceLineFromCell_ShouldDestroyExistingIceLine()
        {
            Grid grid = CreateGrid(6, 5);
            grid.ToggleIceLineFromCell(2, 2, Vector2.UnitX);

            int changedTiles = grid.ToggleIceLineFromCell(2, 2, Vector2.UnitX);

            Assert.AreEqual(2, changedTiles);
            Assert.IsNull(grid.GetLayer2Node(3, 2));
            Assert.IsNull(grid.GetLayer2Node(4, 2));
        }

        /// <summary>
        /// Verifies that surrounding ice walls are counted and destroyed.
        /// </summary>
        [TestMethod]
        public void DestroyIceWallsAround_ShouldDestroyAdjacentIceWalls()
        {
            Grid grid = CreateGrid();
            grid.TryAddIceWall(1, 1);
            grid.TryAddIceWall(2, 1);
            grid.TryAddIceWall(3, 3);

            int destroyed = grid.DestroyIceWallsAround(2, 2);

            Assert.AreEqual(3, destroyed);
        }

        /// <summary>
        /// Verifies active character registration without duplicate entries.
        /// </summary>
        [TestMethod]
        public void AddCharacter_ShouldRegisterCharacterOnlyOnce()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 2));

            grid.AddCharacter(player);
            grid.AddCharacter(player);

            Assert.HasCount(1, grid.ActiveCharacters);
        }

        /// <summary>
        /// Verifies that a grid-parented character is found by cell collision checks.
        /// </summary>
        [TestMethod]
        public void IsCharacterAt_ShouldFindGridChildCharacter()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 2));
            grid.AddChild(player);
            grid.AddCharacter(player, 2, 2);

            Assert.IsTrue(grid.IsCharacterAt(2, 2));
        }

        /// <summary>
        /// Verifies that a world-space character is found using the grid offset.
        /// </summary>
        [TestMethod]
        public void IsCharacterAt_ShouldFindWorldSpaceCharacter()
        {
            Grid grid = CreateGrid();
            grid.Position = new Vector2(64, 64);
            grid.UpdateTree(0f);
            Player player = new Player(TestGameContext.Game, new Vector2(96, 96));
            grid.AddCharacter(player);

            Assert.IsTrue(grid.IsCharacterAt(1, 1));
        }

        /// <summary>
        /// Verifies that layer movement updates dictionary positions.
        /// </summary>
        [TestMethod]
        public void MoveNodeOnLayer_ShouldMoveLayer2Node()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(1, 1));
            grid.AddCharacter(player, 1, 1);

            grid.MoveNodeOnLayer(2, 1, 1, 2, 1);

            Assert.IsNull(grid.GetLayer2Node(1, 1));
            Assert.AreSame(player, grid.GetLayer2Node(2, 1));
        }

        /// <summary>
        /// Verifies that invalid layer numbers are reported with a grid exception.
        /// </summary>
        [TestMethod]
        public void SetNodeOnLayer_ShouldThrowGridInteractionException_ForUnknownLayer()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(1, 1));

            // Unsupported layers should never be silently ignored.
            TestGameContext.Throws<GridInteractionException>(() => grid.SetNodeOnLayer(9, 1, 1, player));
        }

        /// <summary>
        /// Verifies that layer movement validates destination bounds.
        /// </summary>
        [TestMethod]
        public void MoveNodeOnLayer_ShouldThrowOutOfBoundsMovementException_ForOutsideDestination()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(1, 1));
            grid.AddCharacter(player, 1, 1);

            TestGameContext.Throws<OutOfBoundsMovementException>(() => grid.MoveNodeOnLayer(2, 1, 1, 99, 1));
        }

        /// <summary>
        /// Verifies that layer movement refuses to overwrite occupied cells.
        /// </summary>
        [TestMethod]
        public void MoveNodeOnLayer_ShouldThrowCellOccupiedException_ForOccupiedDestination()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(1, 1));
            Player blocker = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 1));
            grid.AddCharacter(player, 1, 1);
            grid.AddCharacter(blocker, 2, 1);

            TestGameContext.Throws<CellOccupiedException>(() => grid.MoveNodeOnLayer(2, 1, 1, 2, 1));
        }

        /// <summary>
        /// Verifies that character occupancy can block movement checks.
        /// </summary>
        [TestMethod]
        public void CanMoveToCell_ShouldReturnFalse_WhenCharacterIsPresent()
        {
            Grid grid = CreateGrid();
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition(2, 2));
            grid.AddChild(player);
            grid.AddCharacter(player, 2, 2);

            Assert.IsFalse(grid.CanMoveToCell(2, 2));
            Assert.IsTrue(grid.CanMoveToCell(2, 2, ignoreCharacters: true));
        }
    }
}
