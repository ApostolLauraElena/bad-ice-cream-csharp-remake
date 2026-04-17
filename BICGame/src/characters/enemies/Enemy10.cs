using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player slowly. It can break an ice wall after hitting it 3 times.
/// </summary>
public class Enemy10 : Enemy
{
    private int _wallHits = 0;

    public Enemy10(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 60f; 

        Texture2D tex = AssetManager.LoadTexture("hop.png");
        _animation.AddAnimation(0, tex, new(2, 2), 0, 0, 1, 6);
        _animation.Play(0);
    }

    public override void Update(float delta)
    {
        base.Update(delta); 
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        Vector2 direction = _playerRef!.GlobalPosition - this.GlobalPosition;
        if (direction.LengthSquared() > 0)
        {
            Position += Vector2.Normalize(direction) * speed * delta;
        }
    }

    /// <summary>
    /// Call this method when the enemy collides with an ice wall on the Grid.
    /// </summary>
    public void HitIceWall(/* Aici vei pune ca parametru zidul lovit, ex: Zid wall */)
    {
        _wallHits++;
        System.Console.WriteLine($"Enemy 10 a lovit zidul! (Lovitura {_wallHits}/3)");

        if (_wallHits >= 3)
        {
            System.Console.WriteLine("Enemy 10 a SPART zidul de gheață!");
            _wallHits = 0; // Resetăm contorul

            // TODO: Aici vei apela funcția din Grid sau QueueFree pe zid pentru a-l distruge
            // ex: wall.QueueFree();
        }
    }
}