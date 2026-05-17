/******************************************************************************
 *
 *  File: Enemy9.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the recolored flying Mosquito enemy.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Flying enemy that continuously tracks the player and ignores grid obstacles.
/// </summary>
public class Enemy9 : Enemy
{
    /// <summary>
    /// Initializes a new Enemy9 instance with medium movement speed.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node to chase and check collisions against.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy9(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 100f;
        SetEnemySprite("enemies/enemy4_mosquitoes.png", 64f);
        _animation.Tint = new Color(0.45f, 0.85f, 1.0f, 1.0f);
    }

    /// <summary>
    /// Calculates the direct direction towards the player and flies over obstacles without pathfinding.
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
                TryMove(direction, delta, ignoreObstacles: true);
            }
        }
    }
}
