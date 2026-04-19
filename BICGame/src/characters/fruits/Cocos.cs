using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Cocos : Fruit
{
    public Cocos(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/cocos.png", position)
    {
        ScoreValue = 10;
    }

}
