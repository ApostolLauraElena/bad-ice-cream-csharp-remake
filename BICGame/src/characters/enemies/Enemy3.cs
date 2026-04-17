using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Projectile thrown by Enemy 3. Kills the player on impact.
/// </summary>
public class Snowball : Node2D
{
    private Vector2 _direction;
    private float _speed = 250f;
    private Node2D? _playerRef;
    private float _hitboxRadius = 15f;

    public Snowball(Game game, Node2D player, Vector2 direction, Vector2 position = default)
        : base(game, position)
    {
        _playerRef = player;
        _direction = Vector2.Normalize(direction);

        Sprite2D sprite = new Sprite2D(game);
        sprite.Texture = AssetManager.LoadTexture(""); //to do: de pus imaginea cu bulgare
        AddChild(sprite);
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        Position += _direction * _speed * delta;

        if (Node.IsValid(ref _playerRef))
        {
            float distance = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition);
            if (distance < _hitboxRadius)
            {
                System.Console.WriteLine("Jucătorul a fost ucis de un bulgăre!");
                _playerRef.QueueFree();
                this.QueueFree(); 
            }
        }

        // TODO: Când ai Grid, aici trebuie să verifici dacă bulgărele lovește un obstacol și să-i dai QueueFree().
    }
}

/// <summary>
/// Enemy that chases the player slowly, stops, and shoots a snowball.
/// </summary>
public class Enemy3 : Enemy
{
    private enum State { Chasing, Preparing, Cooldown }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;
    private float _chaseDuration = 2.5f;
    private float _prepareDuration = 1.5f; // Dureaza 1-2 secunde pana trage

    public Enemy3(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 50f; 
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        _stateTimer += delta;

        if (_currentState == State.Chasing)
        {
            Vector2 direction = _playerRef!.GlobalPosition - this.GlobalPosition;
            if (direction.LengthSquared() > 0)
            {
                Position += Vector2.Normalize(direction) * speed * delta;
            }

            if (_stateTimer >= _chaseDuration)
            {
                _currentState = State.Preparing;
                _stateTimer = 0f;
            }
        }
        else if (_currentState == State.Preparing)
        {
            // Stă pe loc și se pregătește să tragă
            if (_stateTimer >= _prepareDuration)
            {
                ShootSnowball();
                _currentState = State.Chasing;
                _stateTimer = 0f;
            }
        }
    }

    private void ShootSnowball()
    {
        if (!Node.IsValid(ref _playerRef)) return;

        Vector2 shootDir = _playerRef!.GlobalPosition - this.GlobalPosition;
        if (shootDir.LengthSquared() > 0)
        {
            // Creăm bulgărele la poziția curentă (GlobalPosition) a inamicului
            Snowball snowball = new Snowball(Game, _playerRef, shootDir, this.GlobalPosition);

            // Foarte important: adăugăm bulgărele la Root, nu la inamic!
            Game.Root.AddChild(snowball);
        }
    }
}