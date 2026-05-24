/******************************************************************************
 *
 *  File: Enemy11.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Implements the Blue Cow enemy that breaks nearby ice walls.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player at medium speed. Breaks surrounding ice walls, including corners, in one hit.
/// </summary>
public class Enemy11 : Enemy
{
    /// <summary>
    /// Initializes a new Enemy11 instance.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="player">Reference to the player node used for collision detection.</param>
    /// <param name="position">The initial position of the enemy.</param>
    public Enemy11(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 100f;

        SetEnemySprite("enemies/enemy11_blue_cow.png", 72f);
    }

    /// <summary>
    /// Chases the player directly and destroys nearby ice walls.
    /// </summary>
    /// <param name="delta">Time elapsed since the last frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        Vector2 direction = GetDirectionTowardsPlayer();
        if (direction.LengthSquared() > 0)
            TryMove(direction, delta);

        BreakSurroundingWalls();
    }

    /// <summary>
    /// Checks the 8 tiles surrounding the enemy and destroys any ice walls found.
    /// </summary>
    private void BreakSurroundingWalls()
    {
        Grid grid = RequireMapReference("break surrounding ice walls");

        Vector2 currentCell = GetCurrentCell();
        int destroyed = grid.DestroyIceWallsAround((int)currentCell.X, (int)currentCell.Y);

        if (destroyed > 0)
            System.Console.WriteLine($"Enemy 11 broke {destroyed} nearby ice walls.");
    }
}
