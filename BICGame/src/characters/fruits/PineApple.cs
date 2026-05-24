/******************************************************************************
 *
 *  File: PineApple.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements the flying pineapple collectible fruit.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// <summary>
/// Flying fruit that can pass over obstacles and change scale over ice.
/// </summary>
internal class Pineapple : Fruit
{
    private float _speed = 120f;
    private float _timer = 0;
    private float _time = 1.5f;
    private Vector2 _targetPosition;
    private Vector2 _currentDirection = Vector2.Zero;
    private bool _isMoving = false;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    /// <summary>
    /// Initializes the pineapple fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Pineapple(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ananas.png", position)
    {
        ScoreValue = 70;
        PickRandomDirection();

        this.Scale = new Vector2(2.2f, 2.2f);
        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
            _sprite.Offset = new(-3.0f, 0.0f);
        }
    }

    /// <summary>
    /// Updates pineapple movement and scaling while flying over ice.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);

        if (_isCollected || MapReference == null || _isFrozen)
        {
            _isMoving = false;
            return;
        }

        if (!_isMoving)
        {
            _timer += delta;
            if (_timer >= _time)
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

    /// <summary>
    /// Checks whether the pineapple can fly into a cell while avoiding map edges and players.
    /// </summary>
    /// <param name="position">World position that should be checked.</param>
    /// <returns>True when the pineapple can fly into the cell; otherwise, false.</returns>
    protected override bool CanMoveTo(Vector2 position)
    {
        if (MapReference == null)
        {
            return false;
        }

        int gridX = (int)Math.Round(position.X / Grid.TILE_SIZE);
        int gridY = (int)Math.Round(position.Y / Grid.TILE_SIZE);

        if (gridX <= 0 || gridY <= 0 || gridX >= MapReference.Width - 1 || gridY >= MapReference.Height - 1)
        {
            return false;
        }

        if (MapReference.IsCharacterAt(gridX, gridY))
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Updates pineapple scale while it flies over an ice wall.
    /// </summary>
    protected override void CheckIceStatus()
    {
        if (MapReference == null) return;

        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        Node2D? currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

        if (currentNode is IceWall)
        {
            this.Scale = new Vector2(3f, 3f);
            _sprite.ZIndex = 100;
        }
        else
        {
            this.Scale = new Vector2(2.2f, 2.2f);
            _sprite.ZIndex = 0;
        }
    }
}
