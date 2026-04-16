using BICEngine.core;
using BICEngine.core.utils;
using System.Numerics;

namespace BICGame.src.characters;


/// <summary>
/// Example of how to make a character class, only for testing
/// Shouldn't be inherited from, create a new Character class
/// </summary>
public class CharacterExample : Node2D
{
    protected int speed = 0;

    public CharacterExample(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
    }


    protected override void Ready()
    {
        base.Ready();
        Logger.WarnIf(speed == 0, $"Speed is 0 inside {this.GetType().Name}\n");
    }

}
