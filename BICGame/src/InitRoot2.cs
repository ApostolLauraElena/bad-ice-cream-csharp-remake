/******************************************************************************
 *
 *  File: InitRoot2.cs
 *  Copyright: 2026, Gheorghiu Adelina-Ioana
 *  Description: Provides a local test scene for player, fruits, menus and grid integration.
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
using BICGame.src.characters.fruits;
using BICGame.src.map;
using BICGame.src.ui;
using System.Numerics;

namespace BICGame.src;

/// <summary>
/// Local integration scene for the first player, fruit, enemies, UI, and grid.
/// It is kept for testing references and is not part of the final startup flow.
/// </summary>
public class InitRoot2 : IScene
{
    /// <summary>
    /// Creates the local integration scene.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <returns>The root node of the integration scene.</returns>
    public Node CreateScene(Game game)
    {
        Node scene = new(game);

        Grid grid = new Grid(game, 20, 15);
        grid.Position = new Vector2(128, 128);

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

        Player1Example player1 = new(game, new Vector2(96, 96), new Vector2(2, 2));
        player1.MapReference = grid;

        grid.AddCharacter(player1);
        grid.AddChild(player1);

        Cam2D cam1 = new(game, new(0, 0), new(1, 1), 0, new(0, 0), player1);
        player1.AddChild(cam1);

        Cherry testCherry = new(game, player1, new Vector2(160, 192));
        testCherry.MapReference = grid;
        grid.AddChild(testCherry);

        Strawberry testStrawberry = new(game, player1, new Vector2(320, 320));
        testStrawberry.MapReference = grid;
        grid.AddChild(testStrawberry);

        Nut testNut = new(game, player1, new Vector2(200, 200));
        testNut.MapReference = grid;
        grid.AddChild(testNut);

        Pineapple testPineapple = new(game, player1, new Vector2(250, 250));
        testPineapple.MapReference = grid;
        grid.AddChild(testPineapple);

        Pear testPear = new(game, player1, new Vector2(150, 250));
        testPear.MapReference = grid;
        grid.AddChild(testPear);

        Pepper testPepper = new(game, player1, new Vector2(150, 250));
        testPepper.MapReference = grid;
        grid.AddChild(testPepper);

        AddEnemy(grid, new Enemy3(game, player1, grid.CellToLocalPosition(16, 2)));
        AddEnemy(grid, new Enemy1(game, player1, grid.CellToLocalPosition(8, 10)));


        GameUi ui = new(game);
        scene.AddChild(ui.Root);

        return scene;
    }

    /// <summary>
    /// Registers an enemy on the grid and adds it to the scene tree.
    /// </summary>
    /// <param name="grid">Grid used for movement and collision checks.</param>
    /// <param name="enemy">Enemy instance to add.</param>
    private static void AddEnemy(Grid grid, Enemy enemy)
    {
        enemy.MapReference = grid;
        grid.AddCharacter(enemy);
        grid.AddChild(enemy);
    }
}
