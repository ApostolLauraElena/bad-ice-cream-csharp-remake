/******************************************************************************
 *
 *  File: Enemy3.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Bucket enemy and its snowball projectile.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Projectile thrown by Enemy 3. Kills the player on impact and disappears when it hits a blocking wall.
/// </summary>
public class Snowball : Node2D
{
    private readonly Vector2 _direction;
    private readonly float _speed = 250f;
    private readonly float _hitboxRadius = 15f;
    private Node2D? _playerRef;
    private readonly Grid? _mapReference;

    /// <summary>
    /// Initializes a snowball projectile.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="direction">Projectile travel direction.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="mapReference">Grid used for wall collision checks.</param>
    public Snowball(Game game, Node2D player, Vector2 direction, Vector2 position = default, Grid? mapReference = null)
        : base(game, position)
    {
        _playerRef = player;
        _mapReference = mapReference;
        _direction = direction.LengthSquared() > 0 ? Vector2.Normalize(direction) : Vector2.Zero;

        Sprite2D sprite = new Sprite2D(game);
        sprite.Texture = AssetManager.LoadTexture("enemies/Bucket_Ball.png");
        AddChild(sprite);
    }

    /// <inheritdoc/>
    public override void Update(float delta)
    {
        base.Update(delta);
        Position += _direction * _speed * delta;

        CheckGridCollision();
        CheckPlayerCollision();
    }

    /// <summary>
    /// Removes the snowball when it hits any blocking grid obstacle.
    /// </summary>
    private void CheckGridCollision()
    {
        if (_mapReference == null || IsFreed)
            return;

        Vector2 cell = _mapReference.WorldPositionToCell(Position);
        int gridX = (int)cell.X;
        int gridY = (int)cell.Y;

        if (!_mapReference.IsInsidePlayableArea(gridX, gridY) || _mapReference.IsBlockingObstacle(gridX, gridY))
            QueueFree();
    }

    /// <summary>
    /// Kills the player when the snowball touches them.
    /// </summary>
    private void CheckPlayerCollision()
    {
        if (IsFreed || !Node.IsValid(ref _playerRef))
            return;

        float distance = Vector2.Distance(Position, _playerRef!.GlobalPosition);
        if (distance < _hitboxRadius)
        {
            System.Console.WriteLine("The player was killed by a snowball.");
            _playerRef.QueueFree();
            QueueFree();
        }
    }
}

/// <summary>
/// Enemy that chases the player slowly, stops, and shoots a snowball.
/// </summary>
public class Enemy3 : Enemy
{
    private enum State
    {
        Chasing,
        Preparing
    }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;
    private readonly float _chaseDuration = 2.5f;
    private readonly float _prepareDuration = 1.5f;

    /// <summary>
    /// Initializes a new Enemy3 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy3(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 50f;
        SetEnemySprite("enemies/enemy3_buckets.png", 64f);
    }

    /// <summary>
    /// Updates the chase and shoot cycle.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        _stateTimer += delta;

        if (_currentState == State.Chasing)
        {
            Vector2 direction = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
            if (direction.LengthSquared() > 0)
                TryMove(direction, delta);

            if (_stateTimer >= _chaseDuration)
            {
                _currentState = State.Preparing;
                _stateTimer = 0f;
            }
        }
        else if (_currentState == State.Preparing)
        {
            if (_stateTimer >= _prepareDuration)
            {
                ShootSnowball();
                _currentState = State.Chasing;
                _stateTimer = 0f;
            }
        }
    }

    /// <summary>
    /// Spawns a snowball toward the player.
    /// </summary>
    private void ShootSnowball()
    {
        if (!Node.IsValid(ref _playerRef)) return;

        Vector2 enemyWorldPosition = GetCurrentWorldPosition();
        Vector2 shootDir = _playerRef!.GlobalPosition - enemyWorldPosition;
        if (shootDir.LengthSquared() > 0)
        {
            Snowball snowball = new Snowball(Game, _playerRef, shootDir, enemyWorldPosition, MapReference);
            AddIndependentSceneNode(snowball);
        }
    }
}
