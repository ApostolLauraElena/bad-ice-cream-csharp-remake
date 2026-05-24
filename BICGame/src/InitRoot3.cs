/******************************************************************************
 *
 *  File: InitRoot3.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Provides a local test scene for enemy and grid integration.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.render;
using BICGame.src.characters;
using BICGame.src.characters.enemies;
using BICGame.src.map;
using System.Numerics;

namespace BICGame.src;

/// <summary>
/// Test scene for enemy integration with the official Grid implementation.
/// It is kept for manual enemy debugging and is not part of the final startup flow.
/// </summary>
internal class InitRoot3 : IScene
{
    /// <summary>
    /// Creates a scene with one player, the real grid, ice walls, and all enemy variants.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <returns>The root node of the test scene.</returns>
    public Node CreateScene(Game game)
    {
        Node scene = new Node(game);

        Grid grid = new Grid(game, 20, 15);
        grid.Position = new Vector2(64, 64);
        grid.LoadMapFromStrings(new[]
        {
            "WWWWWWWWWWWWWWWWWWWW",
            "W..................W",
            "W..I....W....I.....W",
            "W..I....W..........W",
            "W.......W....III...W",
            "W..................W",
            "W....III.....W.....W",
            "W.............W....W",
            "W..W..........W....W",
            "W..W...............W",
            "W..W....I.....I....W",
            "W..................W",
            "W.....IIII.........W",
            "W..................W",
            "WWWWWWWWWWWWWWWWWWWW"
        });
        scene.AddChild(grid);

        Map map = new Map(game, grid);
        scene.AddChild(map);

        Player1Example player1 = new Player1Example(game, grid.CellToLocalPosition(2, 2), new Vector2(2, 2));
        player1.MapReference = grid;
        grid.AddChild(player1);
        grid.AddCharacter(player1, 2, 2);

        Cam2D cam1 = new Cam2D(game, new(0, 0), new(1, 1), 0, new(0, 0), player1);
        player1.AddChild(cam1);

        AddEnemy(grid, map, new Enemy1(game, player1, grid.CellToLocalPosition(5, 2)));
        AddEnemy(grid, map, new Enemy2(game, player1, grid.CellToLocalPosition(10, 6)));
        AddEnemy(grid, map, new Enemy2(game, player1, grid.CellToLocalPosition(10, 8)));
        AddEnemy(grid, map, new Enemy3(game, player1, grid.CellToLocalPosition(16, 2)));
        AddEnemy(grid, map, new Enemy4(game, player1, grid.CellToLocalPosition(17, 5)));
        AddEnemy(grid, map, new Enemy5(game, player1, grid.CellToLocalPosition(5, 12)));
        AddEnemy(grid, map, new Enemy6(game, player1, grid.CellToLocalPosition(14, 12)));
        AddEnemy(grid, map, new Enemy7(game, player1, grid.CellToLocalPosition(8, 10)));
        AddEnemy(grid, map, new Enemy8(game, player1, grid.CellToLocalPosition(17, 12)));
        AddEnemy(grid, map, new Enemy9(game, player1, grid.CellToLocalPosition(13, 3)));
        AddEnemy(grid, map, new Enemy10(game, player1, grid.CellToLocalPosition(5, 8)));
        AddEnemy(grid, map, new Enemy11(game, player1, grid.CellToLocalPosition(14, 8)));

        // Generate once before the first frame so path-aware enemies start with a valid direction map.
        map.GenerateMap();

        return scene;
    }

    /// <summary>
    /// Adds an enemy to the grid and wires its references for obstacle and navigation checks.
    /// </summary>
    /// <param name="grid">Grid used for collision and ice-wall interactions.</param>
    /// <param name="navigationMap">Navigation map used to read directions toward the player.</param>
    /// <param name="enemy">Enemy instance to add to the scene.</param>
    private static void AddEnemy(Grid grid, Map navigationMap, Enemy enemy)
    {
        enemy.MapReference = grid;
        enemy.NavigationMap = navigationMap;
        grid.AddCharacter(enemy);
        grid.AddChild(enemy);
    }
}
