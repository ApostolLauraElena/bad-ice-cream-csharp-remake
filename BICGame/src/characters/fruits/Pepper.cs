/******************************************************************************
 *
 *  File: Pepper.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements a pepper fruit that melts ice walls.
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
/// Slow fruit that moves on the grid and can melt ice walls.
/// </summary>
internal class Pepper : Fruit
{
    private float _speed = 60f;
    private float _timer = 0;
    private float _time = 2.5f;
    private Vector2 _targetPosition;
    private Vector2 _currentDirection = Vector2.Zero;
    private bool _isMoving = false;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    /// <summary>
    /// Initializes the pepper fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Pepper(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ardei.png", position)
    {
        ScoreValue = 80;
        PickRandomDirection();

        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// <summary>
    /// Updates pepper movement and ice interaction.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);

        if (_isCollected || MapReference == null)
            return;

        if (!_isMoving)
        {
            _timer += delta;
            if (_timer >= _time)
            {
                _timer = 0;
                PickRandomDirection();
            }

            int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
            int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

            Vector2 nextPosition = new Vector2(
                (currentGridX + _currentDirection.X) * Grid.TILE_SIZE,
                (currentGridY + _currentDirection.Y) * Grid.TILE_SIZE
            );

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
    /// Checks whether the pepper can enter a cell, including ice cells it can melt.
    /// </summary>
    /// <param name="position">World position that should be checked.</param>
    /// <returns>True when the pepper can enter the cell; otherwise, false.</returns>
    protected override bool CanMoveTo(Vector2 position)
    {
        if (MapReference == null) return false;

        int gridX = (int)Math.Round(position.X / Grid.TILE_SIZE);
        int gridY = (int)Math.Round(position.Y / Grid.TILE_SIZE);

        if (gridX <= 0 || gridY <= 0 || gridX >= MapReference.Width - 1 || gridY >= MapReference.Height - 1)
            return false;

        if (MapReference.IsCharacterAt(gridX, gridY))
            return false;

        if (MapReference.IsSpaceOccupied(gridX, gridY))
        {
            Node2D node = MapReference.GetLayer2Node(gridX, gridY);

            if (node is IceWall)
            {
                return true;
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// Melts an ice wall instead of freezing the pepper.
    /// </summary>
    protected override void CheckIceStatus()
    {
        if (MapReference == null) return;

        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        Node2D currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

        if (currentNode is IceWall iceWall)
        {
            iceWall.QueueFree();

            MapReference.ClearNodeFromLayer(2, currentGridX, currentGridY);

            Console.WriteLine("[ChiliPepper] Un perete de gheata s-a topit!");
        }
    }
}
