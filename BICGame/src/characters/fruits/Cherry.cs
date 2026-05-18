/******************************************************************************
 *
 *  File: Cherry.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements the cherry fruit teleport behavior.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.map;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// <summary>
/// Fruit that periodically teleports after a shrinking animation.
/// </summary>
internal class Cherry : Fruit
{
    private float _timer = 0;
    private float _teleportTime = 4f;
    private Random _rng = new Random();

    /// <summary>
    /// Animation states used during teleporting.
    /// </summary>
    private enum CherryState { Idle, Shrinking, Growing }
    private CherryState _currentState = CherryState.Idle;

    private float _maxScale = 2f;
    private float _scaleSpeed = 8f;

    /// <summary>
    /// Initializes the cherry fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Cherry(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/cirese.png", position)
    {
        ScoreValue = 40;
        this.Scale = new Vector2(_maxScale, _maxScale);
    }

    /// <summary>
    /// Updates scaling animation, teleport timing, and base fruit behavior.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);

        if (_isCollected || MapReference == null || _isFrozen) return;

        switch (_currentState)
        {
            case CherryState.Idle:
                _timer += delta;
                if (_timer >= _teleportTime)
                {
                    _timer = 0f;
                    _currentState = CherryState.Shrinking;
                }
                break;

            case CherryState.Shrinking:
                float shrinkVal = Scale.X - (_scaleSpeed * delta);

                if (shrinkVal <= 0.1f)
                {
                    Scale = new Vector2(0.1f, 0.1f);
                    Teleport();
                    _currentState = CherryState.Growing;
                }
                else
                {
                    Scale = new Vector2(shrinkVal, shrinkVal);
                }
                break;

            case CherryState.Growing:
                float growVal = Scale.X + (_scaleSpeed * delta);

                if (growVal >= _maxScale)
                {
                    Scale = new Vector2(_maxScale, _maxScale);
                    _currentState = CherryState.Idle;
                }
                else
                {
                    Scale = new Vector2(growVal, growVal);
                }
                break;
        }
    }

    /// <summary>
    /// Moves the cherry fruit to a random free grid cell.
    /// </summary>
    private void Teleport()
    {
        if (MapReference == null)
            return;

        bool foundSpot = false;
        int randomGridX = 0;
        int randomGridY = 0;
        int attempts = 0;

        while (!foundSpot && attempts < 50)
        {
            randomGridX = _rng.Next(1, MapReference.Width - 1);
            randomGridY = _rng.Next(1, MapReference.Height - 1);

            if (!MapReference.IsSpaceOccupied(randomGridX, randomGridY))
            {
                foundSpot = true;
            }

            attempts++;
        }

        if (foundSpot)
        {
            Position = new Vector2(randomGridX * Grid.TILE_SIZE, randomGridY * Grid.TILE_SIZE);
            Console.WriteLine($"[Cherry] S-a teleportat la Grid({randomGridX}, {randomGridY})");
        }
    }
}
