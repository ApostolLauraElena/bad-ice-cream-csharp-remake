/******************************************************************************
 *
 *  File: Strawberry.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements a strawberry fruit that moves randomly on the grid.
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
/// Fruit that moves randomly on the grid and can be frozen.
/// </summary>
internal class Strawberry : Fruit
{
    private float _speed = 100f;
    private float _timer = 0;
    private float _time = 2f;
    private Vector2 _targetPosition;
    private Vector2 _currentDirection = Vector2.Zero;
    private bool _isMoving = false;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    /// <summary>
    /// Initializes the strawberry fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Strawberry(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/capsuna.png", position)
    {
        ScoreValue = 30;
        PickRandomDirection();
        this.InheritYSortValue = false;
        if(_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// <summary>
    /// Updates random movement and frozen state.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        if (MapReference == null)
            return;

        base.Update(delta);

        if (_isCollected || _isFrozen)
        {
            _isMoving = false;
            return;
        }

        if(!_isMoving)
        {
            _timer += delta;
            if(_timer >= _time)
            {
                _timer = 0;
                PickRandomDirection();
            }

            float nextPosX = Position.X + (_currentDirection.X * Grid.TILE_SIZE);
            float nextPosY = Position.Y + (_currentDirection.Y * Grid.TILE_SIZE);
            Vector2 nextPosition = new Vector2(nextPosX, nextPosY);

            if (CanMoveTo(nextPosition))
            {
                _targetPosition = nextPosition;
                _isMoving = true;
            }
            else
            {
                PickRandomDirection();
            }
        }

        else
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

    /// <summary>
    /// Chooses the next random movement direction.
    /// </summary>
    private void PickRandomDirection()
    {
        _currentDirection = _directions[_rng.Next(_directions.Length)];
    }
}
