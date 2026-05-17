/******************************************************************************
 *
 *  File: Enemy7.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Warthog enemy with periodic ice line casting.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player and periodically stops to create or break a line of ice.
/// </summary>
public class Enemy7 : Enemy
{
    private enum State
    {
        Chasing,
        Preparing
    }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;
    private Vector2 _castDirection = new Vector2(0, 1);

    private readonly float _chaseDuration = 4.0f;
    private readonly float _prepareDuration = 1.5f;

    /// <summary>
    /// Initializes a new Enemy7 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy7(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 120f;

        SetEnemySprite("enemies/enemy7_warthog.png", 64f);
    }

    /// <summary>
    /// Updates the chase and ice-casting cycle.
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
                    CaptureCastDirection();
                    _currentState = State.Preparing;
                    _stateTimer = 0f;
                    System.Console.WriteLine("Enemy 7 stops to control the ice.");
                }
                break;

            case State.Preparing:
                if (_stateTimer >= _prepareDuration)
                {
                    CastIceLine();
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
    /// Stores the cardinal direction used when the cast finishes.
    /// </summary>
    private void CaptureCastDirection()
    {
        Vector2 direction = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
        Vector2 cardinalDirection = ToCardinalDirection(direction);

        if (cardinalDirection != Vector2.Zero)
            _castDirection = cardinalDirection;
    }

    /// <summary>
    /// Creates or breaks a line of ice in front of the enemy using the Grid API.
    /// </summary>
    private void CastIceLine()
    {
        if (MapReference == null)
        {
            System.Console.WriteLine("Enemy 7 has no MapReference set.");
            return;
        }

        Vector2 currentCell = GetCurrentCell();
        int changedTiles = MapReference.ToggleIceLineFromCell(
            (int)currentCell.X,
            (int)currentCell.Y,
            _castDirection
        );

        System.Console.WriteLine($"Enemy 7 changed {changedTiles} ice tiles.");
    }
}
