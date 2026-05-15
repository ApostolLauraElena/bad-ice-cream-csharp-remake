using BICEngine.core;
using BICGame.src.map;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct care se mișcă aleatoriu pe grid și poate fi înghețat.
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

    /// @brief Inițializează căpșuna la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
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

    /// @brief Actualizează deplasarea aleatorie și starea de îngheț a căpșunii.
    /// @param delta Timpul scurs de la ultimul frame.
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

    /// @brief Alege aleatoriu următoarea direcție de deplasare.
    private void PickRandomDirection()
    {
        _currentDirection = _directions[_rng.Next(_directions.Length)];
    }
}
