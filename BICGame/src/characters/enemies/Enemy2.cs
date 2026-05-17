/******************************************************************************
 *
 *  File: Enemy2.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Eggs enemy with two movement forms.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using Raylib_cs;
using System;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy with 2 forms. Form 1 bounces vertically on grid obstacles. Form 2 is fast and chooses random free grid cells.
/// Transforms into Form 2 when touching another Enemy2.
/// </summary>
public class Enemy2 : Enemy
{
    private enum Form
    {
        Form1,
        Form2
    }

    private Form _currentForm = Form.Form1;
    private readonly float _speedForm1 = 70f;
    private readonly float _speedForm2 = 180f;

    private bool _isMoving = false;
    private Vector2 _targetPosition = Vector2.Zero;
    private readonly Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1),
        new Vector2(0, 1),
        new Vector2(-1, 0),
        new Vector2(1, 0)
    };

    /// <summary>
    /// Initializes a new Enemy2 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy2(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = _speedForm1;
        _direction = new Vector2(0, -1);

        SetEnemySprite("enemies/enemy2_eggs.png", 70f);
    }

    /// <summary>
    /// Updates the current form and moves one grid cell at a time when a Grid reference is available.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver) return;

        if (_currentForm == Form.Form1)
            CheckCollisionWithOtherEnemy2();

        if (MapReference == null)
        {
            Position += _direction * speed * delta;
            return;
        }

        if (!_isMoving)
        {
            if (_currentForm == Form.Form1)
                TryStartForm1Step();
            else
                TryStartRandomStep();
        }
        else
        {
            MoveToTarget(delta);
        }
    }

    /// <summary>
    /// Moves Form 1 vertically and reverses direction when a real grid obstacle blocks the next cell.
    /// </summary>
    private void TryStartForm1Step()
    {
        if (!TrySetTargetInDirection(_direction))
        {
            _direction = -_direction;
            TrySetTargetInDirection(_direction);
        }
    }

    /// <summary>
    /// Picks a random free neighboring cell for Form 2.
    /// </summary>
    private void TryStartRandomStep()
    {
        if (MapReference == null)
            return;

        Vector2 currentCell = GetCurrentCell();
        List<Vector2> validDirections = new List<Vector2>();

        foreach (Vector2 direction in _directions)
        {
            int targetX = (int)currentCell.X + (int)direction.X;
            int targetY = (int)currentCell.Y + (int)direction.Y;

            if (MapReference.CanMoveToCell(targetX, targetY, ignoreCharacters: true))
                validDirections.Add(direction);
        }

        if (validDirections.Count == 0)
            return;

        _direction = validDirections[_rng.Next(validDirections.Count)];
        TrySetTargetInDirection(_direction);
    }

    /// <summary>
    /// Sets the target cell in the requested direction if it is free.
    /// </summary>
    private bool TrySetTargetInDirection(Vector2 direction)
    {
        if (MapReference == null)
            return false;

        Vector2 currentCell = GetCurrentCell();
        int targetX = (int)currentCell.X + (int)direction.X;
        int targetY = (int)currentCell.Y + (int)direction.Y;

        if (!MapReference.CanMoveToCell(targetX, targetY, ignoreCharacters: true))
            return false;

        _targetPosition = MapReference.CellToLocalPosition(targetX, targetY);
        _isMoving = true;
        return true;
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

    /// <summary>
    /// Checks if this enemy touched another Form 1 Enemy2 and transforms both of them.
    /// </summary>
    private void CheckCollisionWithOtherEnemy2()
    {
        if (Parent == null) return;

        for (int i = 0; i < Parent.GetChildCount(); i++)
        {
            Node child = Parent.GetChild(i);
            if (child is Enemy2 otherEnemy && otherEnemy != this && otherEnemy._currentForm == Form.Form1)
            {
                float distance = Vector2.Distance(GlobalPosition, otherEnemy.GlobalPosition);
                if (distance < 20f)
                {
                    TransformToForm2();
                    otherEnemy.TransformToForm2();
                }
            }
        }
    }

    /// <summary>
    /// Transforms the enemy into its fast random movement form.
    /// </summary>
    private void TransformToForm2()
    {
        _currentForm = Form.Form2;
        speed = _speedForm2;
        _isMoving = false;
        _animation.Play(1);
    }
}
