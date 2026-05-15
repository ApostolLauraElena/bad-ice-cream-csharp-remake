using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using System;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Base class for all enemies in the game. Handles basic setup, animations, and collision with the player.
/// </summary>
public class Enemy : Character
{
    protected float speed = 100f;
    protected AnimatedSprite2D _animation;
    protected Vector2 _direction = Vector2.Zero;

    protected Node2D? _playerRef;
    protected float _hitboxRadius = 25f;

    // --- Variabile pentru Game Over ---
    protected bool _isGameOver = false;
    protected float _gameOverTimer = 0f;
    protected float _delayBeforeExit = 2.0f; // Dureaza 2s pana se inchide

    /// <summary>
    /// Initializes a new enemy instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy(Game game, Node2D? playerRef = null, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f)
        : base(game, position, scale, rotation)
    {
        _playerRef = playerRef;
        _animation = new AnimatedSprite2D(game);
        AddChild(_animation);

        Texture2D tex = AssetManager.LoadTexture("hop.png");
       
        _animation.AddAnimation(
        animationId: 1,
        texture: tex,
        frameSize: new Vector2(32, 32), 
        animationRow: 0,
        animationCollumn: 0,
        framesNr: 3,
        fps: 6
    );

        _animation.Play(1, 1.0f, true);
        this.Scale = new Vector2(3f, 3f);
    }

    public override void Update(float delta)
    {
        base.Update(delta);

        // Daca jocul s-a terminat, doar crestem cronometrul, nu mai verificam coliziuni
        if (_isGameOver)
        {
            _gameOverTimer += delta; // delta reprezinta timpul scurs de la ultimul frame

            if (_gameOverTimer >= _delayBeforeExit)
            {
                Console.WriteLine("Jocul se închide...");
                Environment.Exit(0);
            }
            return; // Oprim fct aici ca inamicul sa nu se mai miate după ce a prins jucatorul
        }

        CheckCollisionWithPlayer();
    }
    /// <summary>
    /// Checks the distance between the enemy and the player. If the distance is smaller than the hitbox, it kills the player and triggers the Game Over state.
    /// </summary>
    private void CheckCollisionWithPlayer()
    {
        if (Node.IsValid(ref _playerRef)) 
        {
            float distance = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition); 

            if (distance < _hitboxRadius)
            {
                Console.WriteLine($"[Coliziune] Jucătorul a fost ucis de {this.GetType().Name}!");

                _playerRef.QueueFree(); // Eliminam jucatorul de pe ecran

                // Setam starea de Game Over 
                _isGameOver = true;
            }
        }
    }
}