using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.characters;
using Raylib_cs;
using System.Numerics;

namespace BICEngine.engine;
public class InitRoot : IInitRoot
{
    public InitRoot() { }


    // This is where u should test your own code, but don't push the changes of this class to Github
    public Node CreateScene(Game game)
    {
        Texture2D myTexture = AssetManager.LoadTexture("Barrel5.png");
        Texture2D spriteSheet = AssetManager.LoadTexture("RIEP5A.png");
        Sprite2D sprite = new(game, new Vector2(150, 150));
        Sprite2D sprite2 = new(game, new Vector2(60, 60));
        sprite2.InheritYSortValue = true;
        Node node = new(game);

        Sprite2D sprite3 = new(game, new Vector2(750, 200));
        AnimatedSprite2D anSprite = new(game, new Vector2(450, 300));

        Player1Example player1 = new(game, new Vector2(450, 300), new(4, 4));
        sprite.AddChild(player1);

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
        return sprite;
    }
}
