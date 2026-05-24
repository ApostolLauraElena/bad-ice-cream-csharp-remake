/******************************************************************************
 *
 *  File: InitRoot.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Inits a scene for testing.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICGame.src.characters;
using BICGame.src.characters.fruits;
using BICGame.src.map;
using System.Numerics;

namespace BICGame.src;

public class InitRoot : IScene
{
    public InitRoot() { }


    // This is where u should test your own code, but don't push the changes of this class to Github
    public Node CreateScene(Game game)
    {
        Node scene = new(game);

        Grid grid = new Grid(game, 20, 15);
        grid.InitializeMap();
        scene.AddChild(grid);
        grid.Position += new Vector2(400.0f, 200.0f);

        Map map = new Map(game, grid);
        scene.AddChild(map);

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

        Button button = new(game);
        button.Position = new(200, 200);
        button.Icon.Texture = AssetManager.LoadTexture("ui/20240707dragonHeaderB.png");
        button.Label.Text = "Levels";


        Button button2 = new(game);
        button2.Position = new(200, 300);
        button2.Icon.Texture = AssetManager.LoadTexture("ui/20240707dragonHeaderB.png");
        button2.Label.Text = "Help";

        Button button3 = new(game);
        button3.Position = new(200, 400);
        button3.Icon.Texture = AssetManager.LoadTexture("ui/20240707dragonHeaderB.png");
        button3.Label.Text = "Exit";

        Label label = new(game)
        {
            Position = new(500, 200),
            Size = new(200, 100),
            Text = "Levels",
            ZIndex = 100
        };

        scene.AddChild(button);
        scene.AddChild(button2);
        scene.AddChild(button3);
        scene.AddChild(label);


        return scene;
    }
}
