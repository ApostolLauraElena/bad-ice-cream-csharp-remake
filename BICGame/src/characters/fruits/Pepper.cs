using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Pepper : Fruit
{
    public Pepper(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ardei.png", position)
    {
        ScoreValue = 10;
    }

}
