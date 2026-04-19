using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Nut : Fruit
{
    public Nut(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/nuca.png", position)
    {
        ScoreValue = 10;
    }

}
