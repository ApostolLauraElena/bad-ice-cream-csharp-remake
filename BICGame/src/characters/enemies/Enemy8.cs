/******************************************************************************
 *
 *  File: Enemy8.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Narwhal enemy with chase, aim, dash, and rest states.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player, stops to prepare, and dashes rapidly towards them.
/// </summary>
public class Enemy8 : Enemy
{
    private enum State
    {
        Chasing,
        Preparing,
        Dashing,
        Resting
    }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;
    private Vector2 _dashDirection = Vector2.Zero;

    private readonly float _dashSpeed = 350f;
    private readonly float _normalSpeed = 100f;

    private readonly float _chaseDuration = 3.0f;
    private readonly float _prepareDuration = 1.0f;
    private readonly float _dashDuration = 0.5f;
    private readonly float _restDuration = 1.5f;

    /// <summary>
    /// Initializes a new Enemy8 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy8(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = _normalSpeed;
        SetEnemySprite("enemies/enemy8_narwhal.png", 72f);
    }

    /// <summary>
    /// Updates the chase, prepare, dash, and rest cycle.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        _stateTimer += delta;

        switch (_currentState)
        {
            case State.Chasing:
                MoveTowardsPlayer(delta);
                if (_stateTimer >= _chaseDuration)
                {
                    _currentState = State.Preparing;
                    _stateTimer = 0f;
                }
                break;

            case State.Preparing:
                Vector2 directionToPlayer = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
                if (directionToPlayer.LengthSquared() > 0)
                    _dashDirection = Vector2.Normalize(directionToPlayer);

                if (_stateTimer >= _prepareDuration)
                {
                    _currentState = State.Dashing;
                    _stateTimer = 0f;
                }
                break;

            case State.Dashing:
                DashForward(delta);
                if (_stateTimer >= _dashDuration)
                    StartResting();
                break;

            case State.Resting:
                if (_stateTimer >= _restDuration)
                {
                    _currentState = State.Chasing;
                    _stateTimer = 0f;
                }
                break;
        }
    }

    /// <summary>
    /// Moves directly toward the player while respecting blocking grid obstacles.
    /// </summary>
    private void MoveTowardsPlayer(float delta)
    {
        Vector2 direction = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
        if (direction.LengthSquared() > 0)
            TryMove(direction, delta);
    }

    /// <summary>
    /// Moves the enemy during dash and stops immediately when the next grid cell contains a blocking wall.
    /// </summary>
    private void DashForward(float delta)
    {
        if (_dashDirection.LengthSquared() == 0)
            return;

        Vector2 nextPosition = Position + _dashDirection * _dashSpeed * delta;

        if (MapReference == null || CanMoveToPosition(nextPosition))
        {
            Position = nextPosition;
            return;
        }

        Vector2 blockedCell = MapReference.LocalPositionToCell(nextPosition);
        int blockedX = (int)blockedCell.X;
        int blockedY = (int)blockedCell.Y;

        if (MapReference.GetLayer2Node(blockedX, blockedY) is IceWall)
            MapReference.TryDestroyIceWall(blockedX, blockedY);

        StartResting();
    }

    /// <summary>
    /// Switches the enemy to the post-dash resting state.
    /// </summary>
    private void StartResting()
    {
        _currentState = State.Resting;
        _stateTimer = 0f;
    }
}
