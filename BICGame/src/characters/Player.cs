/******************************************************************************
 *
 *  File: Player.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Defines shared player movement, input handling, and ice ability behavior.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.interfaces;
using BICEngine.core.systems;
using BICGame.src.exceptions;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using BICTypes.src;
using System;
using System.Numerics;
namespace BICGame.src.characters;

/// <summary>
/// Controllable character that moves on the grid and uses the ice ability.
/// </summary>
public class Player : Character, IUnhandledInput
{
    /// <summary>
    /// Directional and ability keys tracked for player movement.
    /// </summary>
    protected enum KeyValues
    {
        Up,
        Down,
        Left,
        Right,
    }

    /// <summary>
    /// Animation identifiers used by the player.
    /// </summary>
    protected enum AnimationNames
    {
        MoveLeft,
        MoveRight,
        MoveUp,
        MoveDown,
        Idle
    }

    /// <summary>
    /// Main movement states used by the player.
    /// </summary>
    protected enum State
    {
        Move,
        Idle,
        Attack,
        Died
    }

    protected AnimatedSprite2D _animation;

    /// <summary>
    /// Current movement state of the player.
    /// </summary>
    protected State _state = State.Idle;

    /// <summary>
    /// Action names used to map movement and ice ability input.
    /// </summary>
    protected ActionName _moveLeft, _moveRight, _moveUp, _moveDown, _useIceAbility;

    private Vector2 _direction = new(0);
    private Vector2 _lastDirection = new(0, 1);
    private Vector2 _targetPosition;
    private readonly UnorderedList<KeyValues> _keysActive = new();

    /// <summary>
    /// Grid used by the player for movement collision and ice ability interactions.
    /// </summary>
    public Grid? MapReference { get; set; }

    /// <summary>
    /// Initializes the player, animation node, and default movement values.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="scale">Initial player scale.</param>
    /// <param name="rotation">Initial player rotation.</param>
    public Player(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        speed = 150;
        _animation = new(game);
        AddChild(_animation);

    }


    /// <summary>
    /// Snaps the player to the grid after entering the scene.
    /// </summary>
    protected override void Ready()
    {
        base.Ready();
        SnapToGrid();
    }

    /// <summary>
    /// Aligns the player position to the closest grid cell.
    /// </summary>
    private void SnapToGrid()
    {
        float snappedX = (float)Math.Round(Position.X / Grid.TILE_SIZE) * Grid.TILE_SIZE;
        float snappedY = (float)Math.Round(Position.Y / Grid.TILE_SIZE) * Grid.TILE_SIZE;
        Position = new Vector2(snappedX, snappedY);
        _targetPosition = Position;
    }

    /// <summary>
    /// Updates player movement, state, and animation.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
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
                    int currentPosGridX = (int)(Position.X / Grid.TILE_SIZE);
                    int currentPosGridY = (int)(Position.Y / Grid.TILE_SIZE);
                    MapReference.MoveNodeOnLayer(2, currentPosGridX, currentPosGridY, gridX, gridY);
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

    /// <summary>
    /// Processes unhandled input for movement and the ice ability.
    /// </summary>
    /// <param name="iEvent">Input event received by the game.</param>
    /// <returns>True when the event was consumed; otherwise, false.</returns>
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

    /// <summary>
    /// Tries to use the ice ability in the current facing direction.
    /// </summary>
    private void TryUseIceAbility()
    {
        if (_state == State.Died)
            throw new PlayerException("A defeated player cannot use the ice ability.");

        if (MapReference == null)
            throw new IceAbilityException("The player cannot use the ice ability without a Grid MapReference.");

        if (_state == State.Move)
        {
            // Finish the current tile movement before changing the ice line.
            Position = _targetPosition;
            _state = State.Idle;

            _keysActive.Clear();
        }

        Console.WriteLine($"[Ice Ability] Used toward direction: {_lastDirection}");

        ExecuteIceAbility();
    }

    /// <summary>
    /// Creates or destroys ice walls in a line in front of the player.
    /// </summary>
    private void ExecuteIceAbility()
    {
        Grid grid = MapReference ?? throw new IceAbilityException("The player cannot use the ice ability without a Grid MapReference.");

        int startX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int startY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        int currentX = startX + (int)_lastDirection.X;
        int currentY = startY + (int)_lastDirection.Y;

        Node2D? firstNode = grid.GetLayer2Node(currentX, currentY);
        bool isDestroying = firstNode is IceWall;

        while (currentX > 0 && currentX < grid.Width - 1 && currentY > 0 && currentY < grid.Height - 1)
        {
            if (grid.IsCharacterAt(currentX, currentY))
            {
                break;
            }

            Node2D? currentNode = grid.GetLayer2Node(currentX, currentY);

            if (isDestroying)
            {
                if (currentNode is IceWall iceWall)
                {
                    iceWall.DestroyWall();
                    grid.ClearNodeFromLayer(2, currentX, currentY);
                }
                else
                {
                    break;
                }
            }
            else
            {
                if (!grid.IsSpaceOccupied(currentX, currentY))
                {
                    IceWall newIce = new IceWall(this.Game);
                    grid.AddObstacle(currentX, currentY, newIce);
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

    /// <summary>
    /// Selects the animation that matches the latest movement direction.
    /// </summary>
    private void UpdateAnimation()
    {
        float animSpeed = (_state == State.Move) ? (speed / 150.0f) : 0f;

        if (_lastDirection.Y == 1) _animation.Play((int)AnimationNames.MoveDown, animSpeed, true);
        else if (_lastDirection.Y == -1) _animation.Play((int)AnimationNames.MoveUp, animSpeed, true);
        else if (_lastDirection.X == 1) _animation.Play((int)AnimationNames.MoveRight, animSpeed, true);
        else if (_lastDirection.X == -1) _animation.Play((int)AnimationNames.MoveLeft, animSpeed, true);
    }

    /// <summary>
    /// Removes a released key from the active key list.
    /// </summary>
    /// <param name="keyVal">The key that was released.</param>
    private void KeyReleased(KeyValues keyVal)
    {
        for (int i = _keysActive.Count - 1; i >= 0; --i)
            if (_keysActive[i] == keyVal)
                _keysActive.RemoveAt(i);
    }

    /// <summary>
    /// Calculates the current direction from the latest active key.
    /// </summary>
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
