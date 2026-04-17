using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player at medium speed. Breaks surrounding ice walls (including corners) in one hit.
/// </summary>
public class Enemy11 : Enemy
{
    public Enemy11(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 100f; 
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

        // La fiecare frame, verificăm și distrugem gheața din jur
        BreakSurroundingWalls();
    }

    /// <summary>
    /// Checks the 8 tiles surrounding the enemy and destroys any ice walls found.
    /// </summary>
    private void BreakSurroundingWalls()
    {
        // TODO: Când Harta e gata, aici vei interoga clasa Grid.
        // Îi vei da GlobalPosition-ul inamicului și vei cere cele 8 tile-uri adiacente.
        // Dacă printre ele există obiecte de tip 'Zid de gheata', le dai QueueFree().
    }
}