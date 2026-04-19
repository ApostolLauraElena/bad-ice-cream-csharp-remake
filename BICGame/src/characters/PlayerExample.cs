using BICEngine.core;
using BICEngine.core.interfaces;
using BICEngine.core.systems;
using BICTypes.src;
using System.Numerics;
using System;
namespace BICGame.src.characters;


public class PlayerExample : CharacterExample, IUnhandledInput
{
    protected enum KeyValues
    {
        Up,
        Down,
        Left,
        Right,
    }

    protected enum AnimationNames
    {
        MoveLeft,
        MoveRight,
        MoveUp,
        MoveDown,
        Idle
    }

    protected enum State
    {
        Move,
        Idle,
        Attack,
        Died
    }

    protected AnimatedSprite2D _animation;
    protected State _state = State.Idle;
    protected ActionName _moveLeft, _moveRight, _moveUp, _moveDown, _useIceAbility;
    private Vector2 _direction = new(0);
    private readonly UnorderedList<KeyValues> _keysActive = new();


    public PlayerExample(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        speed = 150;
        _animation = new(game);
        AddChild(_animation);
    }


    public override void Update(float delta)
    {
        base.Update(delta);
        CalculateDirection();
            

        if (_state == State.Idle || _state == State.Move)
        {
            SetMovingAnimation();
            Position += delta * speed * _direction;
        }
    }

    public bool UnhandledInput(InputEvent iEvent)
    {

        if (iEvent.IsActionPressed(_useIceAbility))
        {
            TryUseIceAbility();
            return true;
        }
        if (iEvent.IsActionPressed(_moveLeft))
        {
            _keysActive.Add(KeyValues.Left);
            return true;
        }
        if (iEvent.IsActionPressed(_moveDown))
        {
            _keysActive.Add(KeyValues.Down);
            return true;
        }
        if (iEvent.IsActionPressed(_moveRight))
        {
            _keysActive.Add(KeyValues.Right);
            return true;
        }
        if (iEvent.IsActionPressed(_moveUp))
        {
            _keysActive.Add(KeyValues.Up);
            return true;
        }

        if (iEvent.IsActionReleased(_moveLeft))
        {
            KeyReleased(KeyValues.Left);
            return true;
        }

        if (iEvent.IsActionReleased(_moveDown))
        {
            KeyReleased(KeyValues.Down);
            return true;
        }

        if (iEvent.IsActionReleased(_moveRight))
        {
            KeyReleased(KeyValues.Right);
            return true;
        }

        if (iEvent.IsActionReleased(_moveUp))
        {
            KeyReleased(KeyValues.Up);
            return true;
        }

        return false;
    }

    private void TryUseIceAbility()
    {
        if (_direction == Vector2.Zero)
            return;
        float tileSize = 64f;
        Vector2 startIcePosition = this.GlobalPosition + (_direction * tileSize);

        Console.WriteLine($"[Ice Ability] Folosita spre directia: {_direction}");

        //if (Map.IsIce(startIcePosition)
        //    Map.DestroyIceRow(startIcePosition, _direction);
        //else
        //    Map.CreateIceRow(startIcePosition, _direction);
    }

    private void KeyReleased(KeyValues keyVal)
    {
        for(int i = _keysActive.Count - 1; i >= 0; --i)
            if (_keysActive[i] == keyVal)
                _keysActive.RemoveAt(i);
    }

    private void CalculateDirection()
    {
        _direction = _keysActive.Count == 0 ? Vector2.Zero : _keysActive.Last() switch
        {
            KeyValues.Up => new(0, -1),
            KeyValues.Down => new(0, 1),
            KeyValues.Left => new(-1, 0),
            KeyValues.Right => new(1, 0),
            _ => Vector2.Zero
        };
    }

    private void SetMovingAnimation()
    {
        float playingSpeed = speed / 300.0f;
        if (_direction.Y == 1)
        {
            _animation.Play((int)AnimationNames.MoveDown, playingSpeed, true);
            return;
        }
        if (_direction.Y == -1)
        {
            _animation.Play((int)AnimationNames.MoveUp, playingSpeed, true);
            return;
        }
        if (_direction.X == 1)
        {
            _animation.Play((int)AnimationNames.MoveRight, playingSpeed, true);
            return;
        }
        if (_direction.X == -1)
        {
            _animation.Play((int)AnimationNames.MoveLeft, playingSpeed, true);
            return;
        }
        _animation.Play((int)AnimationNames.Idle, 0, true);
    }
}
