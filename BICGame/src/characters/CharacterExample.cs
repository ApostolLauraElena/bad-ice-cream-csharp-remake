/******************************************************************************
 *
 *  File: CharacterExample.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Provides a simple character example for local testing.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.utils;
using System.Numerics;

namespace BICGame.src.characters;

/// <summary>
/// Simple character example used for local testing.
/// It was not fully implemented in the final game due to time constraints, but is kept because prototypes reference it.
/// </summary>
public class CharacterExample : Node2D
{
    /// <summary>
    /// Movement speed used by the prototype character.
    /// </summary>
    protected int speed = 0;

    /// <summary>
    /// Initializes the example character with its initial transform.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="scale">Initial character scale.</param>
    /// <param name="rotation">Initial character rotation.</param>
    public CharacterExample(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
    }

    /// <summary>
    /// Checks whether the movement speed was configured after entering the scene.
    /// </summary>
    protected override void Ready()
    {
        base.Ready();
        Logger.WarnIf(speed == 0, $"Speed is 0 inside {this.GetType().Name}\n");
    }

}
