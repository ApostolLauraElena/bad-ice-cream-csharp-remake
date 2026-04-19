using System;
using System.Numerics;
using BICEngine.core;

namespace BICGame.src.characters.fruits;

internal class Cherry : Fruit
{
    private float _timer = 0;
    private float _teleportTime = 4;
    private Random _rng = new Random();

    public Cherry(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/cirese.png", position)
    {
        ScoreValue = 40;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isCollected) return;

        _timer += delta;
        if (_timer >= _teleportTime)
        {
            _timer = 0f;
            Teleport();
        }
    }
    private void Teleport()
    {
        float newX = _rng.Next(50, 1150);
        float newY = _rng.Next(50, 530);

        Position = new Vector2(newX, newY);
    }
}
