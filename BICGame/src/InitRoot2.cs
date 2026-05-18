using BICEngine.core;
using BICEngine.core.render;
using BICGame.src.characters;
using BICGame.src.characters.fruits;
using BICGame.src.map;
using BICGame.src.ui;
using System.Numerics;

namespace BICGame.src;

public class InitRoot2 : IScene
{
    public Node CreateScene(Game game)
    {
        Node scene = new(game);

        Grid grid = new Grid(game, 20, 15);
        grid.InitializeMap();
        scene.AddChild(grid);

        Player1Example player1 = new(game, new Vector2(96, 96), new Vector2(2, 2));
        player1.MapReference = grid;

        grid.AddCharacter(player1);
        scene.AddChild(player1);

        Cam2D cam1 = new(game, new(0, 0), new(1, 1), 0, new(0, 0), player1);
        player1.AddChild(cam1);

        Cherry testCherry = new(game, player1, new Vector2(160, 192));
        testCherry.MapReference = grid;
        scene.AddChild(testCherry);

        Strawberry testStrawberry = new(game, player1, new Vector2(320, 320));
        testStrawberry.MapReference = grid;
        scene.AddChild(testStrawberry);

        Nut testNut = new(game, player1, new Vector2(200, 200));
        testNut.MapReference = grid;
        scene.AddChild(testNut);

        Pineapple testPineapple= new(game, player1, new Vector2(250, 250));
        testPineapple.MapReference = grid;
        scene.AddChild(testPineapple);

        Pear testPear = new(game, player1, new Vector2(150, 250));
        testPear.MapReference = grid;
        scene.AddChild(testPear);

        Pepper testPepper = new(game, player1, new Vector2(150, 250));
        testPepper.MapReference = grid;
        scene.AddChild(testPepper);

        GameUi ui = new(game);
        scene.AddChild(ui.Root);

        return scene;
    }
}
