using BICEngine.core;
using BICEngine.core.interfaces;
using BICEngine.core.systems;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using BICTypes.src;
using System;
using System.Numerics;
namespace BICGame.src.characters;


public class Player : Character, IUnhandledInput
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
    private Vector2 _lastDirection = new(0, 1);
    private Vector2 _targetPosition;
    private readonly UnorderedList<KeyValues> _keysActive = new();

    public Grid MapReference { get; set; }

    public Player(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        speed = 150;
        _animation = new(game);
        AddChild(_animation);

        this.ZIndex = 100;
        _animation.ZIndex = 100;

    }

    protected override void Ready()
    {
        base.Ready();
        SnapToGrid();
    }

    private void SnapToGrid()
    {
        float snappedX = (float)Math.Round(Position.X / Grid.TILE_SIZE) * Grid.TILE_SIZE;
        float snappedY = (float)Math.Round(Position.Y / Grid.TILE_SIZE) * Grid.TILE_SIZE;
        Position = new Vector2(snappedX, snappedY);
        _targetPosition = Position;
    }


    public override void Update(float delta)
    {
        base.Update(delta);

        if (_state == State.Idle)
        {
            SnapToGrid();
            CalculateDirection();
            if (_direction != Vector2.Zero)
            {
                _lastDirection = _direction;

                float nextPosX = Position.X + (_direction.X * Grid.TILE_SIZE);
                float nextPosY = Position.Y + (_direction.Y * Grid.TILE_SIZE);

                int gridX = (int)(nextPosX / Grid.TILE_SIZE);
                int gridY = (int)(nextPosY / Grid.TILE_SIZE);
                if (MapReference != null && !MapReference.IsSpaceOccupied(gridX, gridY) && !MapReference.IsCharacterAt(gridX, gridY))
                {
                    _targetPosition = new Vector2(nextPosX, nextPosY);
                    _state = State.Move;
                }
            }

        }

        if (_state == State.Move)
        {
            float step = speed * delta;
            Vector2 vectorToTarget = _targetPosition - Position;
            float distanceToTarget = vectorToTarget.Length();

            if (distanceToTarget <= step)
            {
                Position = _targetPosition;
                _state = State.Idle; 
            }
            else
            {
                Position += Vector2.Normalize(vectorToTarget) * step;
            }
        }

        UpdateAnimation();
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
        if (_state == State.Died || MapReference == null)
            return;

        if (_state == State.Move)
        {
            Position = _targetPosition; 
            _state = State.Idle;        

            _keysActive.Clear();
        }

        Console.WriteLine($"[Ice Ability] Folosita spre directia: {_lastDirection}");

        ExecuteIceAbility();
    }

    private void ExecuteIceAbility()
    {
        int startX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int startY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        int currentX = startX + (int)_lastDirection.X;
        int currentY = startY + (int)_lastDirection.Y;

        Node2D firstNode = MapReference.GetLayer2Node(currentX, currentY);
        bool isDestroying = firstNode is IceWall;

        while (currentX > 0 && currentX < MapReference.Width - 1 && currentY > 0 && currentY < MapReference.Height - 1)
        {
            if (MapReference.IsCharacterAt(currentX, currentY))
            {
                break;
            }

            Node2D currentNode = MapReference.GetLayer2Node(currentX, currentY);

            if (isDestroying)
            {
                if (currentNode is IceWall iceWall)
                {
                    iceWall.DestroyWall();
                    MapReference.ClearNodeFromLayer(2, currentX, currentY);
                }
                else
                {
                    break;
                }
            }
            else
            {
                if (!MapReference.IsSpaceOccupied(currentX, currentY))
                {
                    IceWall newIce = new IceWall(this.Game);
                    MapReference.AddObstacle(currentX, currentY, newIce);
                }
                else
                {
                    break;
                }
            }

            currentX += (int)_lastDirection.X;
            currentY += (int)_lastDirection.Y;
        }
    }

    private void UpdateAnimation()
    {
        float animSpeed = (_state == State.Move) ? (speed / 150.0f) : 0f;

        if (_lastDirection.Y == 1) _animation.Play((int)AnimationNames.MoveDown, animSpeed, true);
        else if (_lastDirection.Y == -1) _animation.Play((int)AnimationNames.MoveUp, animSpeed, true);
        else if (_lastDirection.X == 1) _animation.Play((int)AnimationNames.MoveRight, animSpeed, true);
        else if (_lastDirection.X == -1) _animation.Play((int)AnimationNames.MoveLeft, animSpeed, true);
    }

    private void KeyReleased(KeyValues keyVal)
    {
        for (int i = _keysActive.Count - 1; i >= 0; --i)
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
}