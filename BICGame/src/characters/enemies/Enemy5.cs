/******************************************************************************
 *
 *  File: Enemy5.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Ice Eater enemy and its ice projectile.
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
using System;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Projectile thrown by Enemy 5. Breaks ice walls and kills the player on touch.
/// </summary>
public class IceProjectile : Node2D
{
    private readonly Vector2 _direction;
    private readonly float _speed = 300f;
    private readonly float _hitboxRadius = 15f;
    private Node2D? _playerRef;
    private readonly Grid? _mapReference;

    /// <summary>
    /// Initializes a projectile fired by Enemy5.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="direction">Projectile travel direction.</param>
    /// <param name="position">Initial world position.</param>
    /// <param name="mapReference">Grid used for wall collision checks.</param>
    public IceProjectile(Game game, Node2D player, Vector2 direction, Vector2 position = default, Grid? mapReference = null)
        : base(game, position)
    {
        _playerRef = player;
        _mapReference = mapReference;
        _direction = direction.LengthSquared() > 0 ? Vector2.Normalize(direction) : Vector2.Zero;

        Sprite2D sprite = new Sprite2D(game);
        sprite.Texture = AssetManager.LoadTexture("tiles/wall_ice.png");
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
    /// Destroys ice walls hit by the projectile and removes the projectile when any blocking wall is hit.
    /// </summary>
    private void CheckGridCollision()
    {
        if (_mapReference == null || IsFreed)
            return;

        Vector2 cell = _mapReference.WorldPositionToCell(Position);
        int gridX = (int)cell.X;
        int gridY = (int)cell.Y;

        if (!_mapReference.IsInsidePlayableArea(gridX, gridY))
        {
            QueueFree();
            return;
        }

        if (_mapReference.GetLayer2Node(gridX, gridY) is IceWall)
        {
            _mapReference.TryDestroyIceWall(gridX, gridY);
            QueueFree();
        }
        else if (_mapReference.IsBlockingObstacle(gridX, gridY))
        {
            QueueFree();
        }
    }

    /// <summary>
    /// Kills the player when the projectile touches them.
    /// </summary>
    private void CheckPlayerCollision()
    {
        if (IsFreed || !Node.IsValid(ref _playerRef))
            return;

        float distance = Vector2.Distance(Position, _playerRef!.GlobalPosition);
        if (distance < _hitboxRadius)
        {
            Console.WriteLine("The player was killed by Enemy 5's ice projectile.");
            _playerRef.QueueFree();
            QueueFree();
        }
    }
}

/// <summary>
/// Enemy with 2 forms. Form 1 is small and moves randomly.
/// Form 2 activates when swallowing ice, chases the player, and spits ice projectiles.
/// </summary>
public class Enemy5 : Enemy
{
    private enum Form
    {
        Form1,
        Form2
    }

    private Form _currentForm = Form.Form1;
    private readonly float _speedForm1 = 50f;
    private readonly float _speedForm2 = 90f;

    private bool _isMoving = false;
    private Vector2 _targetPosition = Vector2.Zero;
    private readonly Random _rng = new Random();

    private float _spitCooldownTimer = 0f;
    private readonly float _spitCooldown = 3.0f;

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1),
        new Vector2(0, 1),
        new Vector2(-1, 0),
        new Vector2(1, 0)
    };

    /// <summary>
    /// Initializes a new Enemy5 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy5(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = _speedForm1;
        PickRandomDirection();

        SetEnemySprite("enemies/ememy5_small_Ice_Eater.png", 56f);
    }

    /// <summary>
    /// Updates the current form.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        if (_currentForm == Form.Form1)
            UpdateForm1(delta);
        else
            UpdateForm2(delta);
    }

    /// <summary>
    /// Moves randomly from cell to cell and swallows ice walls encountered in the next cell.
    /// </summary>
    private void UpdateForm1(float delta)
    {
        if (MapReference == null)
        {
            TryMove(_direction, delta, ignoreObstacles: true);
            return;
        }

        if (!_isMoving)
            TryStartRandomStep();
        else
            MoveToTarget(delta);
    }

    /// <summary>
    /// Chases the player directly and spits ice projectiles on cooldown.
    /// </summary>
    private void UpdateForm2(float delta)
    {
        _spitCooldownTimer += delta;

        Vector2 dirToPlayer = _playerRef!.GlobalPosition - GetCurrentWorldPosition();
        if (dirToPlayer.LengthSquared() > 0)
        {
            _direction = Vector2.Normalize(dirToPlayer);
            TryMove(dirToPlayer, delta);
        }

        if (_spitCooldownTimer >= _spitCooldown && dirToPlayer.Length() < 200f)
        {
            ShootIce(dirToPlayer);
            _spitCooldownTimer = 0f;
        }
    }

    /// <summary>
    /// Activates Form 2 after this enemy consumes an ice wall.
    /// </summary>
    public void SwallowIce()
    {
        if (_currentForm != Form.Form1)
            return;

        _currentForm = Form.Form2;
        speed = _speedForm2;
        _isMoving = false;
        Console.WriteLine("Enemy 5 swallowed ice and evolved to Form 2.");
    }

    /// <summary>
    /// Picks and starts a random valid neighboring cell.
    /// </summary>
    private void TryStartRandomStep()
    {
        if (MapReference == null)
            return;

        Vector2 currentCell = GetCurrentCell();
        List<Vector2> validDirections = new List<Vector2>();

        foreach (Vector2 direction in _directions)
        {
            int targetX = (int)currentCell.X + (int)direction.X;
            int targetY = (int)currentCell.Y + (int)direction.Y;
            Node2D? targetNode = MapReference.GetLayer2Node(targetX, targetY);

            if (targetNode is IceWall || MapReference.CanMoveToCell(targetX, targetY, ignoreCharacters: true))
                validDirections.Add(direction);
        }

        if (validDirections.Count == 0)
            return;

        _direction = validDirections[_rng.Next(validDirections.Count)];

        int nextX = (int)currentCell.X + (int)_direction.X;
        int nextY = (int)currentCell.Y + (int)_direction.Y;

        if (MapReference.GetLayer2Node(nextX, nextY) is IceWall)
        {
            MapReference.TryDestroyIceWall(nextX, nextY);
            SwallowIce();
        }

        _targetPosition = MapReference.CellToLocalPosition(nextX, nextY);
        _isMoving = true;
    }

    /// <summary>
    /// Interpolates the enemy toward the selected grid cell.
    /// </summary>
    private void MoveToTarget(float delta)
    {
        float step = speed * delta;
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

    /// <summary>
    /// Chooses a random cardinal direction.
    /// </summary>
    private void PickRandomDirection()
    {
        _direction = _directions[_rng.Next(_directions.Length)];
    }

    /// <summary>
    /// Spawns an ice projectile toward the player.
    /// </summary>
    private void ShootIce(Vector2 dir)
    {
        if (!Node.IsValid(ref _playerRef))
            return;

        Console.WriteLine("Enemy 5 spits ice.");
        IceProjectile projectile = new IceProjectile(Game, _playerRef!, dir, GetCurrentWorldPosition(), MapReference);
        AddIndependentSceneNode(projectile);
    }
}
