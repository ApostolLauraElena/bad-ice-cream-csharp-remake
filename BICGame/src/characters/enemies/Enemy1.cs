/******************************************************************************
 *
 *  File: Enemy1.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Log Man enemy with fixed pattern movement.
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
/// Enemy that follows the Up -> Right -> Down -> Left pattern and changes direction when the grid blocks the next cell.
/// </summary>
public class Enemy1 : Enemy
{
    private int _directionIndex = 0;
    private bool _isMoving = false;
    private Vector2 _targetPosition = Vector2.Zero;

    private readonly Vector2[] _pattern =
    {
        new Vector2(0, -1),
        new Vector2(1, 0),
        new Vector2(0, 1),
        new Vector2(-1, 0)
    };

    /// <summary>
    /// Initializes a new Enemy1 instance with a slow movement speed.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy1(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 80f;
        _direction = _pattern[_directionIndex];
        SetEnemySprite("enemies/enemy1_log_Man.png", 72f);
    }

    /// <summary>
    /// Moves one grid cell at a time and turns only when the real grid blocks the current direction.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver) return;

        if (MapReference == null)
        {
            Position += _direction * speed * delta;
            return;
        }

        if (!_isMoving)
        {
            TryStartNextStep();
        }
        else
        {
            MoveToTarget(delta);
        }
    }

    /// <summary>
    /// Starts moving toward the next free grid cell, rotating through the pattern when blocked.
    /// </summary>
    private void TryStartNextStep()
    {
        if (MapReference == null)
            return;

        Vector2 currentCell = GetCurrentCell();

        for (int attempt = 0; attempt < _pattern.Length; attempt++)
        {
            int targetX = (int)currentCell.X + (int)_direction.X;
            int targetY = (int)currentCell.Y + (int)_direction.Y;

            if (MapReference.CanMoveToCell(targetX, targetY, ignoreCharacters: true))
            {
                _targetPosition = MapReference.CellToLocalPosition(targetX, targetY);
                _isMoving = true;
                return;
            }

            _directionIndex = (_directionIndex + 1) % _pattern.Length;
            _direction = _pattern[_directionIndex];
        }
    }

    /// <summary>
    /// Interpolates the enemy toward the selected grid cell.
    /// </summary>
    private void MoveToTarget(float delta)
    {
        float step = speed * delta;
        Vector2 vectorToTarget = _targetPosition - Position;

        if (vectorToTarget.Length() <= step)
        {
            Position = _targetPosition;
            _isMoving = false;
        }
        else
        {
            Position += Vector2.Normalize(vectorToTarget) * step;
        }
    }
}
