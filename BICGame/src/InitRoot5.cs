using BICEngine.core;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICGame.src.characters;
using BICGame.src.map;
using BICGame.src.ui;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src
{
    public class InitRoot5 : IScene
    {
        public InitRoot5() { }

        public Node CreateScene(Game game)
        {
            // 1. Structural base parent node container
            Node scene = new(game);

            // 2. Initialize Grid positioning space explicitly (20 width, 15 height)
            Grid grid = new Grid(game, 20, 15);
            grid.InitializeMap();
            grid.Position = new Vector2(100.0f, 100.0f);
            scene.AddChild(grid);

            // 3. Initialize Navigation Map routing details passing the grid object
            Map navigationMap = new Map(game, grid);
            scene.AddChild(navigationMap);

            // 4. Attach debugging arrows layer to the grid
            ShowMap showMap = new ShowMap(game, navigationMap);
            grid.AddChild(showMap);

            // 5. Initialize LevelManager
            LevelManager levelManager = new LevelManager(game, grid, navigationMap);
            scene.AddChild(levelManager);

            // 6. Create Game UI Tree and attach it to the scene roots
            GameUi gameUi = new GameUi(game);
            scene.AddChild(gameUi.Root);

            // 7. Hand control over to UI button binds
            gameUi.LinkGameplaySystems(levelManager);

            return scene;
        }
    }
}