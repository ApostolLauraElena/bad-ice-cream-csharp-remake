using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class PineApple : Fruit
{
    public PineApple(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ananas.png", position)
    {
        ScoreValue = 10;
    }

}
