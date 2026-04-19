using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.enemies;
/// <summary>
/// Represents an enemy that moves in a predefined pattern (Up -> Right -> Down -> Left).
/// Currently uses a timer to change directions.
/// </summary>
public class Enemy1 : Enemy
{
    private float _timer = 0f;
    private float _timeToChange = 2.0f;
    private int _directionIndex = 0;

    private readonly Vector2[] _pattern = {
        new Vector2(0, -1),
        new Vector2(1, 0),
        new Vector2(0, 1),
        new Vector2(-1, 0)
    };

    /// <summary>
    /// Initializes a new Enemy1 instance with a slow movement speed.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy1(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 80f;
        _direction = _pattern[_directionIndex];
    }
    /// <summary>
    /// Updates the enemy's position based on its predefined pattern. 
    /// Changes direction when the timer exceeds the limit and checks for collisions.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta); // Apeleaza coliziunea automata

        _timer += delta;
        if (_timer >= _timeToChange)
        {
            _timer = 0f;
            _directionIndex = (_directionIndex + 1) % _pattern.Length;
            _direction = _pattern[_directionIndex];
        }

        Position += _direction * speed * delta;
    }
}

