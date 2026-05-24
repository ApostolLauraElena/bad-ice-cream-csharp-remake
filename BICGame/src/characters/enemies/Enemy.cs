/******************************************************************************
 *
 *  File: Enemy.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Defines the common base behavior used by all enemy characters.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.exceptions;
using BICGame.src.map;
using Raylib_cs;
using System;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Base class for all enemies in the game. Handles basic setup, animations, grid helpers, and collision with the player.
/// </summary>
public class Enemy : Character
{
    protected AnimatedSprite2D _animation;

    /// <summary>
    /// Current movement direction chosen by the enemy.
    /// </summary>
    protected Vector2 _direction = Vector2.Zero;

    /// <summary>
    /// Player node tracked for movement and collision checks.
    /// </summary>
    protected Node2D? _playerRef;

    /// <summary>
    /// Radius used to detect collision with the player.
    /// </summary>
    protected float _hitboxRadius = 25f;

    public readonly Signal PlayerHit;

    /// <summary>
    /// Reference to the game grid used for obstacle checks and ice interactions.
    /// </summary>
    public Grid? MapReference { get; set; }

    /// <summary>
    /// Reference to the navigation map used for path directions toward the closest player.
    /// </summary>
    public Map? NavigationMap { get; set; }

    /// <summary>
    /// True after this enemy has killed the player and the game-over delay has started.
    /// </summary>
    protected bool _isGameOver = false;

    /// <summary>
    /// Time elapsed since the game-over state was triggered.
    /// </summary>
    protected float _gameOverTimer = 0f;

    /// <summary>
    /// Delay, in seconds, before the game closes after a player collision.
    /// </summary>
    protected float _delayBeforeExit = 2.0f;

    /// <summary>
    /// Initializes a new enemy instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    /// <param name="scale">The initial scale of the enemy.</param>
    /// <param name="rotation">The initial rotation of the enemy.</param>
    public Enemy(Game game, Node2D? playerRef = null, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f)
        : base(game, position, scale, rotation)
    {
        speed = 100f;
        _playerRef = playerRef ?? throw new EnemyConfigurationException("An enemy must be created with a valid player reference.");
        _animation = new AnimatedSprite2D(game);
        AddChild(_animation);

        PlayerHit = new Signal(this);
    }

    /// <inheritdoc/>
    public override void Update(float delta)
    {
        base.Update(delta);

        if (_isGameOver)
        {
            _gameOverTimer += delta;

            if (_gameOverTimer >= _delayBeforeExit)
            {
                Console.WriteLine("The game is closing...");
                Environment.Exit(0);
            }
            return;
        }

        CheckCollisionWithPlayer();
    }

    /// <summary>
    /// Returns the enemy's current grid cell.
    /// </summary>
    protected Vector2 GetCurrentCell()
    {
        if (MapReference == null)
            return Vector2.Zero;

        return MapReference.LocalPositionToCell(Position);
    }

    /// <summary>
    /// Returns the grid reference or throws a game-specific exception when it is missing.
    /// </summary>
    /// <param name="actionName">Enemy action that requires the grid.</param>
    /// <returns>The configured grid reference.</returns>
    protected Grid RequireMapReference(string actionName)
    {
        if (MapReference == null)
            throw new EnemyNavigationException($"{GetType().Name} cannot {actionName} without a Grid MapReference.");

        return MapReference;
    }

    /// <summary>
    /// Returns the current world position, including the Grid offset when the enemy is parented to the Grid.
    /// </summary>
    protected Vector2 GetCurrentWorldPosition()
    {
        if (MapReference != null && Parent == MapReference)
            return MapReference.GlobalPosition + Position;

        return GlobalPosition;
    }

    /// <summary>
    /// Gets the preferred direction toward the closest player.
    /// </summary>
    /// <returns>A map-generated direction when available; otherwise the direct vector to the player.</returns>
    protected Vector2 GetDirectionTowardsPlayer()
    {
        if (NavigationMap != null && MapReference != null)
        {
            Vector2 currentCell = GetCurrentCell();

            // Enemies update inside the Grid tree, so refresh here before reading a route.
            NavigationMap.GenerateMap();

            // NavigationMap stores cardinal one-cell directions generated from player positions.
            if (NavigationMap.TryGetDirectionTowardsClosestPlayer(currentCell, out Vector2 mapDirection)
                && mapDirection.LengthSquared() > 0)
            {
                return mapDirection;
            }
        }

        if (!Node.IsValid(ref _playerRef))
            return Vector2.Zero;

        return _playerRef!.GlobalPosition - GetCurrentWorldPosition();
    }

    /// <summary>
    /// Converts any non-zero direction to the dominant cardinal grid direction.
    /// </summary>
    protected static Vector2 ToCardinalDirection(Vector2 direction)
    {
        if (direction.LengthSquared() == 0)
            return Vector2.Zero;

        return Math.Abs(direction.X) > Math.Abs(direction.Y)
            ? new Vector2(Math.Sign(direction.X), 0)
            : new Vector2(0, Math.Sign(direction.Y));
    }

    /// <summary>
    /// Checks the cell directly in front of the enemy.
    /// </summary>
    protected bool TryGetCellInFront(Vector2 direction, out int gridX, out int gridY, out Node2D? node)
    {
        gridX = 0;
        gridY = 0;
        node = null;

        if (MapReference == null)
            return false;

        Vector2 cardinalDirection = ToCardinalDirection(direction);
        if (cardinalDirection == Vector2.Zero)
            return false;

        Vector2 currentCell = GetCurrentCell();
        gridX = (int)currentCell.X + (int)cardinalDirection.X;
        gridY = (int)currentCell.Y + (int)cardinalDirection.Y;
        node = MapReference.GetLayer2Node(gridX, gridY);
        return true;
    }

    /// <summary>
    /// Checks if the enemy can occupy a local position on the grid.
    /// </summary>
    protected bool CanMoveToPosition(Vector2 localPosition, bool ignoreObstacles = false)
    {
        if (MapReference == null)
            return true;

        Vector2 targetCell = MapReference.LocalPositionToCell(localPosition);
        return MapReference.CanMoveToCell(
            (int)targetCell.X,
            (int)targetCell.Y,
            ignoreObstacles,
            ignoreCharacters: true
        );
    }

    /// <summary>
    /// Moves the enemy in a direction while respecting blocking grid obstacles.
    /// </summary>
    protected bool TryMove(Vector2 direction, float delta, bool ignoreObstacles = false)
    {
        if (direction.LengthSquared() == 0)
            return false;

        Vector2 normalizedDirection = Vector2.Normalize(direction);
        Vector2 nextPosition = Position + normalizedDirection * speed * delta;

        if (!CanMoveToPosition(nextPosition, ignoreObstacles))
            return false;

        Position = nextPosition;
        return true;
    }

    /// <summary>
    /// Loads a single-frame enemy sprite and scales it to a readable in-game height.
    /// </summary>
    /// <param name="textureRelativePath">Texture path relative to assets/textures.</param>
    /// <param name="targetHeight">Approximate rendered height in pixels.</param>
    protected void SetEnemySprite(string textureRelativePath, float targetHeight = 64f)
    {
        if (string.IsNullOrWhiteSpace(textureRelativePath))
            throw new EnemyActionException($"{GetType().Name} cannot load an enemy sprite without a texture path.");

        // AssetManager handles the actual texture loading and caching.
        Texture2D texture = AssetManager.LoadTexture(textureRelativePath);
        _animation.AddAnimation(
            animationId: 1,
            texture: texture,
            frameSize: new Vector2(texture.Width, texture.Height),
            animationRow: 0,
            animationCollumn: 0,
            framesNr: 1,
            fps: 1
        );

        _animation.Play(1, 1.0f, true);

        if (targetHeight > 0 && texture.Height > 0)
        {
            float spriteScale = targetHeight / texture.Height;
            Scale = new Vector2(spriteScale, spriteScale);
        }
    }

    /// <summary>
    /// Adds an independent node to the current scene instead of parenting it to this enemy.
    /// </summary>
    protected void AddIndependentSceneNode(Node node)
    {
        if (MapReference != null && Parent == MapReference && MapReference.Parent != null)
        {
            MapReference.Parent.AddChild(node);
        }
        else if (Parent != null)
        {
            Parent.AddChild(node);
        }
        else
        {
            Game.Root.AddChild(node);
        }
    }

    /// <summary>
    /// Checks the distance between the enemy and the player. If the distance is smaller than the hitbox, it kills the player and triggers the Game Over state.
    /// </summary>
    private void CheckCollisionWithPlayer()
    {
        if (Node.IsValid(ref _playerRef))
        {
            float distance = Vector2.Distance(GlobalPosition, _playerRef!.GlobalPosition);

            if (distance < _hitboxRadius)
            {
                Console.WriteLine($"[Collision] The player was killed by {GetType().Name}!");

                //_playerRef.QueueFree();

                 PlayerHit.EmitSignal();

                //_playerRef = null;
            }
        }
    }
}
