/******************************************************************************
 *
 *  File: InitRoot4.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Provides a local test scene for enemy and grid integration.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine.core;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICGame.src.characters;
using BICGame.src.exceptions;
using BICGame.src.map;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src
{
    /// <summary>
    /// Older automatic level loading scene kept for debugging the JSON loader.
    /// It is not used by the final startup flow due to time constraints.
    /// </summary>
    public class InitRoot4 : IScene
    {
        /// <summary>
        /// Initializes the older loader test scene.
        /// </summary>
        public InitRoot4() { }

        /// <summary>
        /// Creates a scene that loads the first JSON map immediately.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <returns>The root node of the loader test scene.</returns>
        public Node CreateScene(Game game)
        {
            // Create the root node for this debug scene.
            Node scene = new(game);

            // Initialize the grid with the same shape used by the JSON map.
            Grid grid = new Grid(game, 20, 20);
            grid.InitializeMap();
            scene.AddChild(grid);

            // Position the grid on screen for manual debugging.
            grid.Position = new Vector2(100.0f, 100.0f);

            // Create the navigation map required by path-aware enemies.
            Map navigationMap = new Map(game, grid);
            scene.AddChild(navigationMap);

            ShowMap showMap = new ShowMap(game, navigationMap);
            grid.AddChild(showMap);

            // Create the level manager used by the JSON loading automation.
            LevelManager levelManager = new LevelManager(game, grid);
            scene.AddChild(levelManager);

            try
            {
                // Load the first map from the project folder when this debug scene is selected.
                levelManager.LoadLevel("..\\..\\..\\src\\map\\grid.json");
            }
            catch (BadIceCreamException exception)
            {
                Console.WriteLine($"[InitRoot4] Could not load debug level: {exception.Message}");
            }

            return scene;
        }
    }
}
