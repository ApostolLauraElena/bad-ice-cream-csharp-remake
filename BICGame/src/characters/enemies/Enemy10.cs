/******************************************************************************
 *
 *  File: Enemy10.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Cow enemy that breaks ice walls after repeated hits.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player slowly. It can break an ice wall after hitting it 3 times.
/// </summary>
public class Enemy10 : Enemy
{
    private int _wallHits = 0;
    private int _lastWallX = -1;
    private int _lastWallY = -1;
    private float _hitCooldownTimer = 0f;
    private readonly float _hitCooldown = 0.5f;

    /// <summary>
    /// Initializes a new Enemy10 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy10(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 60f;

        SetEnemySprite("enemies/enemy10_cow.png", 72f);
    }

    /// <summary>
    /// Moves directly toward the player and hits ice walls that block its path.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        if (_hitCooldownTimer > 0)
            _hitCooldownTimer -= delta;

        Vector2 direction = GetDirectionTowardsPlayer();
        if (direction.LengthSquared() == 0)
            return;

        if (MapReference == null)
        {
            Position += Vector2.Normalize(direction) * speed * delta;
            return;
        }

        TryMoveOrHitWall(direction, delta);
    }

    /// <summary>
    /// Moves toward the player, or registers a hit when the next cell is an ice wall.
    /// </summary>
    private void TryMoveOrHitWall(Vector2 direction, float delta)
    {
        Vector2 normalizedDirection = Vector2.Normalize(direction);
        Vector2 nextPosition = Position + normalizedDirection * speed * delta;

        if (CanMoveToPosition(nextPosition))
        {
            Position = nextPosition;
            return;
        }

        Vector2 blockedCell = MapReference!.LocalPositionToCell(nextPosition);
        int blockedX = (int)blockedCell.X;
        int blockedY = (int)blockedCell.Y;

        if (_hitCooldownTimer <= 0 && MapReference.GetLayer2Node(blockedX, blockedY) is IceWall)
        {
            HitIceWall(blockedX, blockedY);
            _hitCooldownTimer = _hitCooldown;
        }
    }

    /// <summary>
    /// Registers a wall hit without a grid coordinate. Kept for external tests that call the placeholder directly.
    /// </summary>
    public void HitIceWall()
    {
        _wallHits++;
        System.Console.WriteLine($"Enemy 10 hit a wall. (Hit {_wallHits}/3)");

        if (_wallHits >= 3)
            _wallHits = 0;
    }

    /// <summary>
    /// Registers a hit against an ice wall and destroys it after three hits.
    /// </summary>
    /// <param name="gridX">The grid X coordinate of the wall.</param>
    /// <param name="gridY">The grid Y coordinate of the wall.</param>
    public void HitIceWall(int gridX, int gridY)
    {
        if (gridX != _lastWallX || gridY != _lastWallY)
        {
            _lastWallX = gridX;
            _lastWallY = gridY;
            _wallHits = 0;
        }

        _wallHits++;
        System.Console.WriteLine($"Enemy 10 hit an ice wall. (Hit {_wallHits}/3)");

        if (_wallHits >= 3)
        {
            Grid grid = RequireMapReference("break an ice wall");

            if (grid.TryDestroyIceWall(gridX, gridY))
                System.Console.WriteLine("Enemy 10 broke the ice wall.");

            _wallHits = 0;
        }
    }
}
