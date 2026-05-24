/******************************************************************************
 *
 *  File: PlayerExample.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Keeps an older free-movement player prototype for reference.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.interfaces;
using BICEngine.core.systems;
using BICTypes.src;
using System;
using System.Numerics;

namespace BICGame.src.characters;

/// <summary>
/// Older prototype player kept because some experimental scenes still reference it.
/// It was not fully implemented in the final game due to time constraints.
/// </summary>
public class PlayerExample : CharacterExample, IUnhandledInput
{
    /// <summary>
    /// Directional keys tracked by the prototype player.
    /// </summary>
    protected enum KeyValues
    {
        Up,
        Down,
        Left,
        Right,
    }

    /// <summary>
    /// Animation identifiers used by the prototype player.
    /// </summary>
    protected enum AnimationNames
    {
        MoveLeft,
        MoveRight,
        MoveUp,
        MoveDown,
        Idle
    }

    /// <summary>
    /// Movement states used by the prototype player.
    /// </summary>
    protected enum State
    {
        Move,
        Idle,
        Attack,
        Died
    }

    protected AnimatedSprite2D _animation;

    /// <summary>
    /// Current movement state of the prototype player.
    /// </summary>
    protected State _state = State.Idle;

    /// <summary>
    /// Action names used by the prototype input handler.
    /// </summary>
    protected ActionName _moveLeft, _moveRight, _moveUp, _moveDown, _useIceAbility;
    private Vector2 _direction = new(0);
    private readonly UnorderedList<KeyValues> _keysActive = new();

    /// <summary>
    /// Initializes the prototype player movement and animation container.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="scale">Initial scale.</param>
    /// <param name="rotation">Initial rotation.</param>
    public PlayerExample(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        speed = 150;
        _animation = new(game);
        AddChild(_animation);
    }

    /// <summary>
    /// Updates the prototype player's free movement.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        CalculateDirection();

        if (_state == State.Idle || _state == State.Move)
        {
            SetMovingAnimation();
            Position += delta * speed * _direction;
        }
    }

    /// <summary>
    /// Handles movement and ability input for the prototype player.
    /// </summary>
    /// <param name="iEvent">Input event received by the game.</param>
    /// <returns>True when the input was consumed.</returns>
    public bool UnhandledInput(InputEvent iEvent)
    {
        if (iEvent.IsActionPressed(_useIceAbility))
        {
            TryUseIceAbility();
            return true;
        }
        if (iEvent.IsActionPressed(_moveLeft))
        {
            _keysActive.Add(KeyValues.Left);
            return true;
        }
        if (iEvent.IsActionPressed(_moveDown))
        {
            _keysActive.Add(KeyValues.Down);
            return true;
        }
        if (iEvent.IsActionPressed(_moveRight))
        {
            _keysActive.Add(KeyValues.Right);
            return true;
        }
        if (iEvent.IsActionPressed(_moveUp))
        {
            _keysActive.Add(KeyValues.Up);
            return true;
        }

        if (iEvent.IsActionReleased(_moveLeft))
        {
            KeyReleased(KeyValues.Left);
            return true;
        }

        if (iEvent.IsActionReleased(_moveDown))
        {
            KeyReleased(KeyValues.Down);
            return true;
        }

        if (iEvent.IsActionReleased(_moveRight))
        {
            KeyReleased(KeyValues.Right);
            return true;
        }

        if (iEvent.IsActionReleased(_moveUp))
        {
            KeyReleased(KeyValues.Up);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Placeholder for the old ice ability prototype.
    /// </summary>
    private void TryUseIceAbility()
    {
        if (_direction == Vector2.Zero)
            return;

        float tileSize = 64f;
        Vector2 startIcePosition = GlobalPosition + (_direction * tileSize);

        Console.WriteLine($"[Ice Ability] Used toward direction: {_direction}");

        // Prototype hook kept for the old map API that was not completed in time.
        //if (Map.IsIce(startIcePosition)
        //    Map.DestroyIceRow(startIcePosition, _direction);
        //else
        //    Map.CreateIceRow(startIcePosition, _direction);
    }

    /// <summary>
    /// Removes a released key from the active key list.
    /// </summary>
    /// <param name="keyVal">Released key.</param>
    private void KeyReleased(KeyValues keyVal)
    {
        for (int i = _keysActive.Count - 1; i >= 0; --i)
            if (_keysActive[i] == keyVal)
                _keysActive.RemoveAt(i);
    }

    /// <summary>
    /// Calculates the movement direction from the latest active key.
    /// </summary>
    private void CalculateDirection()
    {
        _direction = _keysActive.Count == 0 ? Vector2.Zero : _keysActive.Last() switch
        {
            KeyValues.Up => new(0, -1),
            KeyValues.Down => new(0, 1),
            KeyValues.Left => new(-1, 0),
            KeyValues.Right => new(1, 0),
            _ => Vector2.Zero
        };
    }

    /// <summary>
    /// Plays the animation that matches the current movement direction.
    /// </summary>
    private void SetMovingAnimation()
    {
        float playingSpeed = speed / 300.0f;
        if (_direction.Y == 1)
        {
            _animation.Play((int)AnimationNames.MoveDown, playingSpeed, true);
            return;
        }
        if (_direction.Y == -1)
        {
            _animation.Play((int)AnimationNames.MoveUp, playingSpeed, true);
            return;
        }
        if (_direction.X == 1)
        {
            _animation.Play((int)AnimationNames.MoveRight, playingSpeed, true);
            return;
        }
        if (_direction.X == -1)
        {
            _animation.Play((int)AnimationNames.MoveLeft, playingSpeed, true);
            return;
        }
        _animation.Play((int)AnimationNames.Idle, 0, true);
    }
}
