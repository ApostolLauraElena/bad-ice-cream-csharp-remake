using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.enemies;

//Zboară peste obstacole, viteză medie. To do: e exact ca la enemy6 cand voi avea Grid-ul, Enemy 6 se va opri în ziduri, iar Enemy 9 le va ignora.
/// <summary>
/// Represents a fast enemy that continuously tracks and chases the player across the map.
/// </summary>
public class Enemy9 : Enemy
{
    /// <summary>
    /// Initializes a new Enemy6 instance with a high movement speed.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node to chase and check collisions against.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy9(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 100f;
    }
    /// <summary>
    /// Calculates the direction towards the player, updates the position to chase them, 
    /// and checks for collisions.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta); // Aici se va apela automat si logica de coliziune din Enemy.cs

        if (Node.IsValid(ref _playerRef))
        {
            Vector2 direction = _playerRef!.GlobalPosition - this.GlobalPosition;
            if (direction.LengthSquared() > 0)
            {
                _direction = Vector2.Normalize(direction);
                Position += _direction * speed * delta;
            }
        }
    }
}