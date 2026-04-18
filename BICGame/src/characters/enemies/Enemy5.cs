using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using System;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Projectile thrown by Enemy 5. Breaks ice tiles (when Grid is added) and kills the player on touch.
/// </summary>
public class IceProjectile : Node2D
{
    private Vector2 _direction;
    private float _speed = 300f;
    private Node2D? _playerRef;
    private float _hitboxRadius = 15f;

    public IceProjectile(Game game, Node2D player, Vector2 direction, Vector2 position = default)
        : base(game, position)
    {
        _playerRef = player;
        _direction = Vector2.Normalize(direction);

        Sprite2D sprite = new Sprite2D(game);
        sprite.Texture = AssetManager.LoadTexture("ice_projectile.png");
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
                Console.WriteLine("Jucătorul a fost ucis de gheața scuipată de Enemy 5!");
                _playerRef.QueueFree();
                this.QueueFree();
            }
        }
        // TODO: Când ai Grid, verifică aici coliziunea cu ziduri de gheață.
    }
}

/// <summary>
/// Enemy with 2 forms. Form 1 is small and moves randomly. 
/// Form 2 activates when swallowing ice, chases the player, and spits ice projectiles.
/// </summary>
public class Enemy5 : Enemy
{
    private enum Form { Form1, Form2 }

    private Form _currentForm = Form.Form1;

    // Variabile Forma 1
    private float _randomTimer = 0f;
    private float _timeToChangeRandom = 1.0f;
    private Random _rng = new Random();

    // Variabile Forma 2
    private float _spitCooldownTimer = 0f;
    private float _spitCooldown = 3.0f; 

    public Enemy5(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 50f; 

        Texture2D tex = AssetManager.LoadTexture("hop.png");
        _animation.AddAnimation(0, tex, new(2, 2), 0, 0, 1, 6);
        _animation.Play(0);
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        if (_currentForm == Form.Form1)
            UpdateForm1(delta);
        else
            UpdateForm2(delta);

        Position += _direction * speed * delta;
    }

    private void UpdateForm1(float delta)
    {
        _randomTimer += delta;
        if (_randomTimer >= _timeToChangeRandom)
        {
            _randomTimer = 0f;
            int dir = _rng.Next(0, 4);
            _direction = dir switch
            {
                0 => new Vector2(0, -1),
                1 => new Vector2(0, 1),
                2 => new Vector2(-1, 0),
                _ => new Vector2(1, 0)
            };
        }
    }

    private void UpdateForm2(float delta)
    {
        _spitCooldownTimer += delta;

        Vector2 dirToPlayer = _playerRef!.GlobalPosition - this.GlobalPosition;
        if (dirToPlayer.LengthSquared() > 0)
        {
            _direction = Vector2.Normalize(dirToPlayer);
        }

        // Dacă timer-ul a trecut și jucătorul este în apropiere (ex: distanță mai mică de 200)
        if (_spitCooldownTimer >= _spitCooldown && dirToPlayer.Length() < 200f)
        {
            ShootIce(dirToPlayer);
            _spitCooldownTimer = 0f;
        }
    }

    /// <summary>
    /// Call this method from the Grid class when the enemy steps on a frozen tile.
    /// </summary>
    public void SwallowIce()
    {
        if (_currentForm == Form.Form1)
        {
            _currentForm = Form.Form2;
            Console.WriteLine("Enemy 5 a înghițit gheață și a evoluat la Forma 2!");
            // Aici vei putea apela un _animation.Play(1) pentru a schimba sprite-ul
        }
    }

    private void ShootIce(Vector2 dir)
    {
        Console.WriteLine("Enemy 5 scuipă gheață!");
        IceProjectile projectile = new IceProjectile(Game, _playerRef, dir, this.GlobalPosition);
        Game.Root.AddChild(projectile);
    }
}