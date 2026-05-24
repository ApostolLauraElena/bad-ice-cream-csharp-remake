/******************************************************************************
 *
 *  File: Character.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Defines shared base behavior for playable characters and enemies.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System.Numerics;
using BICEngine.core;
using BICEngine.core.utils;

namespace BICGame.src.characters
{
    /// <summary>
    /// Base class for playable characters and enemies.
    /// </summary>
    public class Character : Node2D
    {
        /// <summary>
        /// Movement speed used by derived character classes.
        /// </summary>
        protected float speed = 0f;

        /// <summary>
        /// Initializes a character with its initial transform.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="position">Initial world position.</param>
        /// <param name="scale">Initial character scale.</param>
        /// <param name="rotation">Initial character rotation.</param>
        public Character(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base (game, position, scale, rotation)
        {
        }

        /// <summary>
        /// Checks the initial character state after entering the scene.
        /// </summary>
        protected override void Ready()
        {
            base.Ready();
            Logger.WarnIf(speed == 0, $"Speed is 0 inside {GetType().Name}");
        }

        /// <summary>
        /// Returns the character position in grid coordinates.
        /// </summary>
        /// <param name="tileSize">Size of one grid tile in pixels.</param>
        /// <returns>The grid position, or zero when the tile size is invalid.</returns>
        public Vector2 GetPositionOnGrid(int tileSize)
        {
            if (tileSize == 0)
                return Vector2.Zero;
            return new Vector2(GlobalPosition.X / tileSize, GlobalPosition.Y / tileSize);
        }
    }
}
