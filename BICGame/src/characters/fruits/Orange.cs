using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

internal class Orange : Fruit
{
    public Orange(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/portocala.png", position)
    {
        ScoreValue = 10;
    }

}
