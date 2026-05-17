/******************************************************************************
 *
 *  File: Enemy6.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Alligator enemy with direct player chasing.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Represents a fast enemy that continuously tracks and chases the player across the map.
/// </summary>
public class Enemy6 : Enemy
{
    /// <summary>
    /// Initializes a new Enemy6 instance with a high movement speed.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node to chase and check collisions against.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy6(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 50f;
        SetEnemySprite("enemies/enemy6_hatchedAlligator.png", 76f);
    }

    /// <summary>
    /// Calculates the direct direction towards the player and moves without pathfinding.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver) return;

        if (Node.IsValid(ref _playerRef))
        {
            Vector2 direction = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
            if (direction.LengthSquared() > 0)
            {
                _direction = Vector2.Normalize(direction);
                TryMove(direction, delta);
            }
        }
    }
}
