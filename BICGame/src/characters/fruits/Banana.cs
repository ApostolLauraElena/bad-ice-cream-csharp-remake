using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Banana : Fruit
{
    public Banana(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/banana.png", position)
    {
        ScoreValue = 10;
    }

}
