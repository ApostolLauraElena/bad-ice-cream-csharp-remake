/******************************************************************************
 *
 *  File: Player1Example.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Configures the first player controls, sprites, and animations.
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
/// Concrete setup for the first player using WASD and Tab.
/// </summary>
public class Player1Example : Player
{
    /// <summary>
    /// Initializes the first player animations and input mapping.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="scale">Initial player scale.</param>
    /// <param name="rotation">Initial player rotation.</param>
    public Player1Example(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        Texture2D moveTexture = AssetManager.LoadTexture("character_1-8.png");

        _animation.AddAnimation((int)AnimationNames.MoveLeft, moveTexture, new(16, 20), 1, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveUp, moveTexture, new(16, 20), 3, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveRight, moveTexture, new(16, 20), 2, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveDown, moveTexture, new(16, 20), 0, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.Idle, moveTexture, new(16, 20), 0, 1, 1, 6);

        _moveLeft = ActionNames.MoveLeft1;
        _moveRight = ActionNames.MoveRight1;
        _moveUp = ActionNames.MoveUp1;
        _moveDown = ActionNames.MoveDown1;
        _useIceAbility = ActionNames.UseIceAbility1;

        InputMap.AddAction(_moveLeft, new(KeyboardKey.A));
        InputMap.AddAction(_moveRight, new(KeyboardKey.D));
        InputMap.AddAction(_moveUp, new(KeyboardKey.W));
        InputMap.AddAction(_moveDown, new(KeyboardKey.S));
        InputMap.AddAction(_useIceAbility, new(KeyboardKey.Tab));
    }
}
