/******************************************************************************
 *
 *  File: EnemyTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests enemy setup, navigation, collision, and ice interactions.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.enemies;
using BICGame.src.exceptions;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for the enemy hierarchy.
    /// </summary>
    [TestClass]
    public class EnemyTests
    {
        /// <summary>
        /// Test enemy that exposes protected sprite loading for exception validation.
        /// </summary>
        private sealed class SpritePathEnemy : Enemy
        {
            /// <summary>
            /// Initializes the test enemy.
            /// </summary>
            /// <param name="game">Reference to the shared test game.</param>
            /// <param name="player">Player reference required by the base enemy.</param>
            public SpritePathEnemy(Game game, Node2D player) : base(game, player)
            {
            }

            /// <summary>
            /// Calls the protected sprite loader with a custom path.
            /// </summary>
            /// <param name="texturePath">Texture path to validate.</param>
            public void LoadSprite(string texturePath)
            {
                SetEnemySprite(texturePath);
            }
        }

        /// <summary>
        /// Creates a grid, player, and generated navigation map.
        /// </summary>
        /// <param name="playerCell">Cell where the player is registered.</param>
        /// <returns>The grid, map, and player objects.</returns>
        private static (Grid Grid, Map Map, Player Player) CreateNavigationSetup(Vector2 playerCell)
        {
            Grid grid = new Grid(TestGameContext.Game, 8, 8);
            Player player = new Player(TestGameContext.Game, grid.CellToLocalPosition((int)playerCell.X, (int)playerCell.Y));
            grid.AddChild(player);
            grid.AddCharacter(player, (int)playerCell.X, (int)playerCell.Y);

            Map map = new Map(TestGameContext.Game, grid);
            map.GenerateMap();

            return (grid, map, player);
        }

        /// <summary>
        /// Verifies that enemies require a player reference.
        /// </summary>
        [TestMethod]
        public void Constructor_ShouldThrowEnemyConfigurationException_WhenPlayerIsMissing()
        {
            TestGameContext.Throws<EnemyConfigurationException>(() =>
                new Enemy1(TestGameContext.Game, null!, Vector2.Zero));
        }

        /// <summary>
        /// Verifies that enemy-player collision emits the PlayerHit signal.
        /// </summary>
        [TestMethod]
        public void Update_ShouldEmitPlayerHit_WhenEnemyCollidesWithPlayer()
        {
            Player player = new Player(TestGameContext.Game, Vector2.Zero);
            Enemy enemy = new Enemy1(TestGameContext.Game, player, Vector2.Zero);
            bool wasHit = false;

            // Runtime level logic decides what to do with a player hit.
            enemy.PlayerHit.ConnectSignal(player, () => wasHit = true);

            enemy.Update(0.1f);

            Assert.IsTrue(wasHit);
        }

        /// <summary>
        /// Verifies Enemy1 fallback movement when no grid reference is assigned.
        /// </summary>
        [TestMethod]
        public void Enemy1_ShouldMoveInPattern_WhenGridIsMissing()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy1 enemy = new Enemy1(TestGameContext.Game, player, new Vector2(64, 64));
            float initialY = enemy.Position.Y;

            enemy.Update(0.1f);

            Assert.IsLessThan(initialY, enemy.Position.Y);
        }

        /// <summary>
        /// Verifies that a navigation map can steer Enemy6 toward the player.
        /// </summary>
        [TestMethod]
        public void Enemy6_ShouldUseNavigationMapDirection_WhenAvailable()
        {
            (Grid grid, Map map, Player player) = CreateNavigationSetup(new Vector2(2, 2));
            Enemy6 enemy = new Enemy6(TestGameContext.Game, player, grid.CellToLocalPosition(4, 2))
            {
                MapReference = grid,
                NavigationMap = map
            };
            float initialX = enemy.Position.X;

            enemy.Update(1.0f);

            Assert.IsLessThan(initialX, enemy.Position.X);
        }

        /// <summary>
        /// Verifies that Enemy3 also uses the generated navigation direction while chasing.
        /// </summary>
        [TestMethod]
        public void Enemy3_ShouldMoveTowardPlayerUsingNavigationMap()
        {
            (Grid grid, Map map, Player player) = CreateNavigationSetup(new Vector2(2, 2));
            Enemy3 enemy = new Enemy3(TestGameContext.Game, player, grid.CellToLocalPosition(4, 2))
            {
                MapReference = grid,
                NavigationMap = map
            };
            float initialX = enemy.Position.X;

            enemy.Update(1.0f);

            Assert.IsLessThan(initialX, enemy.Position.X);
        }

        /// <summary>
        /// Verifies that Enemy7 reports a missing grid when it tries to cast ice.
        /// </summary>
        [TestMethod]
        public void Enemy7_ShouldThrowEnemyNavigationException_WhenCastingWithoutGrid()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy7 enemy = new Enemy7(TestGameContext.Game, player, Vector2.Zero);

            enemy.Update(4.1f);

            TestGameContext.Throws<EnemyNavigationException>(() => enemy.Update(1.6f));
        }

        /// <summary>
        /// Verifies that Enemy10 reports a missing grid when it must break a wall.
        /// </summary>
        [TestMethod]
        public void Enemy10_ShouldThrowEnemyNavigationException_WhenBreakingWallWithoutGrid()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy10 enemy = new Enemy10(TestGameContext.Game, player, Vector2.Zero);

            enemy.HitIceWall(1, 1);
            enemy.HitIceWall(1, 1);

            TestGameContext.Throws<EnemyNavigationException>(() => enemy.HitIceWall(1, 1));
        }

        /// <summary>
        /// Verifies that Enemy10 destroys an ice wall after three hits.
        /// </summary>
        [TestMethod]
        public void Enemy10_ShouldDestroyIceWall_AfterThreeHits()
        {
            Grid grid = new Grid(TestGameContext.Game, 6, 6);
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy10 enemy = new Enemy10(TestGameContext.Game, player, grid.CellToLocalPosition(2, 2))
            {
                MapReference = grid
            };
            grid.TryAddIceWall(2, 2);

            enemy.HitIceWall(2, 2);
            enemy.HitIceWall(2, 2);
            enemy.HitIceWall(2, 2);

            Assert.IsNull(grid.GetLayer2Node(2, 2));
        }

        /// <summary>
        /// Verifies that Enemy11 reports a missing grid for surrounding wall breaks.
        /// </summary>
        [TestMethod]
        public void Enemy11_ShouldThrowEnemyNavigationException_WhenGridIsMissing()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy11 enemy = new Enemy11(TestGameContext.Game, player, Vector2.Zero);

            TestGameContext.Throws<EnemyNavigationException>(() => enemy.Update(0.1f));
        }

        /// <summary>
        /// Verifies that Enemy11 destroys nearby ice walls.
        /// </summary>
        [TestMethod]
        public void Enemy11_ShouldDestroySurroundingIceWalls()
        {
            Grid grid = new Grid(TestGameContext.Game, 6, 6);
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy11 enemy = new Enemy11(TestGameContext.Game, player, grid.CellToLocalPosition(2, 2))
            {
                MapReference = grid
            };
            grid.TryAddIceWall(1, 1);
            grid.TryAddIceWall(2, 1);

            enemy.Update(0.01f);

            Assert.IsNull(grid.GetLayer2Node(1, 1));
            Assert.IsNull(grid.GetLayer2Node(2, 1));
        }

        /// <summary>
        /// Verifies that Enemy5 can switch forms after swallowing ice.
        /// </summary>
        [TestMethod]
        public void Enemy5_SwallowIce_ShouldNotThrow()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            Enemy5 enemy = new Enemy5(TestGameContext.Game, player, Vector2.Zero);

            enemy.SwallowIce();

            Assert.IsTrue(enemy.Position == Vector2.Zero);
        }

        /// <summary>
        /// Verifies that enemy sprite setup uses a custom action exception for invalid paths.
        /// </summary>
        [TestMethod]
        public void SetEnemySprite_ShouldThrowEnemyActionException_WhenPathIsMissing()
        {
            Player player = new Player(TestGameContext.Game, new Vector2(500, 500));
            SpritePathEnemy enemy = new SpritePathEnemy(TestGameContext.Game, player);

            // Empty sprite paths are configuration errors, not AssetManager lookups.
            TestGameContext.Throws<EnemyActionException>(() => enemy.LoadSprite(""));
        }
    }
}
