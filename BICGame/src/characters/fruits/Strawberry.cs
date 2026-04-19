using BICEngine.core;
using System;
using System.Numerics;
namespace BICGame.src.characters.fruits;

internal class Strawberry : Fruit 
{
    private float _speed = 50;
    private float _timer = 0;
    private float _time = 2;
    private Vector2 _currentDirection = Vector2.Zero;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    public Strawberry(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/capsuna.png", position)
    {
        ScoreValue = 30;
        PickRandomDirection();
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isCollected)
            return;
        _timer += delta;
        if(_timer >= _time)
        {
            _timer = 0;
            PickRandomDirection();
        }

        Vector2 nextPos = Position + (_currentDirection * _speed * delta);

        if (CanMoveTo(nextPos))
        {
            Position = nextPos;
        }
        else
            PickRandomDirection();
    }

    private void PickRandomDirection()
    {
        _currentDirection = _directions[_rng.Next(_directions.Length)];
    }
}
