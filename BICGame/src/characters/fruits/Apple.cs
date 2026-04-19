using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Apple : Fruit
{
    public Apple(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/mar.png", position)
    {
        ScoreValue = 10;
    }

}
