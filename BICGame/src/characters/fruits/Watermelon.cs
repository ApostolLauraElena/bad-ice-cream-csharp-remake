/******************************************************************************
 *
 *  File: Watermelon.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Implements the basic watermelon collectible fruit.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// <summary>
/// Basic watermelon fruit with the default score value.
/// </summary>
internal class Watermelon : Fruit
{
    /// <summary>
    /// Initializes the watermelon fruit at the given position.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
    /// <param name="position">Initial world position.</param>
    public Watermelon(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/pepene.png", position)
    {
        ScoreValue = 10;
    }

}
