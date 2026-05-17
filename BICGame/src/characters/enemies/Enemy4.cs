/******************************************************************************
 *
 *  File: Enemy4.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Mosquito enemy with flying and resting states.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that flies after the player, then gets tired and rests for a few seconds.
/// </summary>
public class Enemy4 : Enemy
{
    private enum State
    {
        Flying,
        Resting
    }

    private State _currentState = State.Flying;
    private float _stateTimer = 0f;

    private readonly float _flyDuration = 4.0f;
    private readonly float _restDuration = 2.0f;

    /// <summary>
    /// Initializes a new Enemy4 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy4(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 60f;

        SetEnemySprite("enemies/enemy4_mosquitoes.png", 64f);
    }

    /// <summary>
    /// Updates the flying and resting cycle.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver) return;

        _stateTimer += delta;

        if (_currentState == State.Flying)
        {
            if (Node.IsValid(ref _playerRef))
            {
                Vector2 direction = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
                if (direction.LengthSquared() > 0)
                {
                    _direction = Vector2.Normalize(direction);
                    TryMove(direction, delta, ignoreObstacles: true);
                }
            }

            if (_stateTimer >= _flyDuration)
            {
                _currentState = State.Resting;
                _stateTimer = 0f;
                _animation.Play(1);
            }
        }
        else if (_currentState == State.Resting)
        {
            if (_stateTimer >= _restDuration)
            {
                _currentState = State.Flying;
                _stateTimer = 0f;
                _animation.Play(1, 1.0f, true);
            }
        }
    }
}
