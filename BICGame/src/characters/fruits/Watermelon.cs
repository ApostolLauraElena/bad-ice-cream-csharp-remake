using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;
internal class Watermelon : Fruit
{
    public Watermelon(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/pepene.png", position) 
    {
        ScoreValue = 10;
    }

}
