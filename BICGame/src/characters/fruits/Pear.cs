using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

public class Pear : Fruit
{
    private float _speed = 180;
    private float _fleeRadius = 200;

    public Pear(Game game, Node2D playerRef, Vector2 position = default) : base (game, playerRef, "fruits/para.png", position)
    {
        ScoreValue = 50;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isCollected || !Node.IsValid(ref _playerRef))
            return;

        Vector2 directionToPlayer = _playerRef!.GlobalScale - this.GlobalPosition;
        float distance = directionToPlayer.Length();

        if (distance > 0 && distance < _fleeRadius)
        {
            Vector2 fleeDirection = Vector2.Normalize(directionToPlayer) * -1;
            Vector2 nextPos = Position + (fleeDirection * _speed * delta);

            if (CanMoveTo(nextPos))
            {
                Position = nextPos;
            }
        }
    }
}
