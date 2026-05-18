/******************************************************************************
 *
 *  File: Pear.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements a pear fruit that flees from the player.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.map;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// <summary>
/// Fast fruit that tries to move away from the player.
/// </summary>
internal class Pear : Fruit
{
    private float _speed = 250f;
    private float _runDistance = 300f;

    private bool _isMoving = false;
    private Vector2 _targetPosition;

    /// <summary>
    /// Initializes the pear fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Pear(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/para.png", position)
    {
        ScoreValue = 60;

        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// <summary>
    /// Updates pear flee behavior and frozen state.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);

        if (_isCollected)
            return;

        if (_isFrozen)
        {
            _isMoving = false;
            return;
        }

        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        if (!_isMoving)
        {
            if (Node.IsValid(ref _playerRef))
            {
                float distToPlayer = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition);

                if (distToPlayer < _runDistance)
                {
                    Vector2[] escapeDirs = { new(0, -1), new(0, 1), new(-1, 0), new(1, 0) };
                    Vector2 bestPos = Position;
                    float maxDist = -1f;
                    bool foundEscape = false;

                    foreach (var dir in escapeDirs)
                    {
                        int checkX = currentGridX + (int)dir.X;
                        int checkY = currentGridY + (int)dir.Y;
                        Vector2 checkPos = new Vector2(checkX * Grid.TILE_SIZE, checkY * Grid.TILE_SIZE);

                        if (CanMoveTo(checkPos))
                        {
                            float distFromNextToPlayer = Vector2.Distance(checkPos, _playerRef!.GlobalPosition);

                            if (distFromNextToPlayer > maxDist)
                            {
                                maxDist = distFromNextToPlayer;
                                bestPos = checkPos;
                                foundEscape = true;
                            }
                        }
                    }

                    if (foundEscape)
                    {
                        _targetPosition = bestPos;
                        _isMoving = true;
                    }
                }
            }
        }

        if (_isMoving)
        {
            float step = _speed * delta;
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
}
