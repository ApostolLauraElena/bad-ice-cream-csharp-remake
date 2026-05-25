/******************************************************************************
 *
 *  File: InitRoot5.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Builds the current game scene with grid, navigation, level manager, and UI.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.map;
using BICGame.src.ui;
using System.Numerics;

namespace BICGame.src
{
    /// <summary>
    /// Current startup scene used by the final game flow.
    /// </summary>
    public class InitRoot5 : IScene
    {
        /// <summary>
        /// Initializes the current game scene root.
        /// </summary>
        public InitRoot5() { }

        /// <summary>
        /// Creates the playable scene and connects gameplay systems to the UI.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <returns>The root node of the game scene.</returns>
        public Node CreateScene(Game game)
        {
            // Structural base parent node container.
            Node scene = new(game);

            // Initialize the grid positioning space explicitly.
            Grid grid = new Grid(game, 20, 15);
            grid.InitializeMap();
            grid.Position = new Vector2(100.0f, 100.0f);
            scene.AddChild(grid);

            // Initialize navigation routing details with the grid object.
            Map navigationMap = new Map(game, grid);
            scene.AddChild(navigationMap);

            // Attach the optional debugging arrows layer to the grid.
            ShowMap showMap = new ShowMap(game, navigationMap);
            grid.AddChild(showMap);

            // Initialize the level manager.
            LevelManager levelManager = new LevelManager(game, grid, navigationMap);
            scene.AddChild(levelManager);

            // Create the game UI tree and attach it to the scene root.
            GameUi gameUi = new GameUi(game);
            scene.AddChild(gameUi.Root);

            // Hand control over to UI button callbacks.
            gameUi.LinkGameplaySystems(levelManager);

            return scene;
        }
    }
}
