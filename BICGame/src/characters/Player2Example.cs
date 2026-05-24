/******************************************************************************
 *
 *  File: Player2Example.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Configures the second player controls, sprites, and animations.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICEngine.core.systems;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters;

/// <summary>
/// Concrete setup for the second player using the arrow keys.
/// </summary>
public class Player2Example : Player
{
    /// <summary>
    /// Initializes the second player animations and input mapping.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="scale">Initial player scale.</param>
    /// <param name="rotation">Initial player rotation.</param>
    public Player2Example(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        Texture2D moveTexture = AssetManager.LoadTexture("character_1-8.png");

        _animation.AddAnimation((int)AnimationNames.MoveLeft,  moveTexture, new(16, 20), 1, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveUp,    moveTexture, new(16, 20), 3, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveRight, moveTexture, new(16, 20), 2, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveDown,  moveTexture, new(16, 20), 0, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.Idle,      moveTexture, new(16, 20), 0, 1 + 3, 1, 6);

        _moveLeft = ActionNames.MoveLeft2;
        _moveRight = ActionNames.MoveRight2;
        _moveUp = ActionNames.MoveUp2;
        _moveDown = ActionNames.MoveDown2;
        _useIceAbility = ActionNames.UseIceAbility2;

        InputMap.AddAction(_moveLeft, new(KeyboardKey.Left));
        InputMap.AddAction(_moveRight, new(KeyboardKey.Right));
        InputMap.AddAction(_moveUp, new(KeyboardKey.Up));
        InputMap.AddAction(_moveDown, new(KeyboardKey.Down));
        InputMap.AddAction(_useIceAbility, new(KeyboardKey.Space));
    }
}
