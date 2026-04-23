using BICEngine.core;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICGame.src.characters;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src;

public class InitRoot : IScene
{
    public InitRoot() { }
    

    // This is where u should test your own code, but don't push the changes of this class to Github
    public Node CreateScene(Game game)
    {
        Texture2D myTexture = AssetManager.LoadTexture("Barrel5.png");
        Texture2D spriteSheet = AssetManager.LoadTexture("RIEP5A.png");

        Node scene = new(game);
        Sprite2D sprite = new(game, new Vector2(350, 350));
        Sprite2D sprite2 = new(game, new Vector2(-60, -60));
        sprite2.InheritYSortValue = true;
        Node2D node = new(game);

        Sprite2D sprite3 = new(game, new Vector2(750, 400));
        AnimatedSprite2D anSprite = new(game, new Vector2(450, 300));

        Player1Example player1 = new(game, new Vector2(450, 200), new(4, 4));
        Cam2D cam1 = new(game, new(0, 0), new(1, 1), 0, new(0, 0), player1);
        Player2Example player2 = new(game, new Vector2(150, 200), new(4, 4));
        Cam2D cam2 = new(game, new(0, 0), new(1, 1), 0, new(0, 0), player2);
        Viewport2D viewport1 = new Viewport2D(game, (ushort)(game.Height + 200), 0, game.Width / 2, game.Height / 2);
        Viewport2D viewport2 = new Viewport2D(game, (ushort)(game.Height + 200), 0, game.Width / 2, game.Height / 2);
        viewport1.BackgroundColor = Color.Gray;
        viewport2.BackgroundColor = Color.Gray;
        viewport1.Position = new(-1, 0);
        viewport2.Position = new(game.Width / 2 + 1, 0);
        viewport2.ViewportTarget = viewport1;
        viewport1.CamTarget = cam1;
        viewport2.CamTarget = cam2;
        cam2.Viewport = viewport2;
        cam1.Viewport = viewport1;
        player1.AddChild(cam1);
        player2.AddChild(cam2);
        sprite.AddChild(player1);
        sprite.AddChild(player2);

        anSprite.AddAnimation(1, spriteSheet, new Vector2(64, 64), 3, 0, 6, 15);
        anSprite.Play(1, 1.0f, true);
        sprite3.FrameSize = new Vector2(64, 64);
        sprite.AddChild(sprite2);
        sprite3.Scale = new(6, 6);
        sprite.AddChild(node);
        node.AddChild(sprite3);
        node.AddChild(anSprite);
        sprite3.Texture = spriteSheet;
        sprite2.Texture = myTexture;
        sprite.Texture = myTexture;
        scene.AddChild(viewport1);
        scene.AddChild(viewport2);
        viewport1.AddChild(sprite);
        return scene;
    }
}
