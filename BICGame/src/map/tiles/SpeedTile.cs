/******************************************************************************
 *
 *  File: SpeedTile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a tile that gives the active character a movement increase.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;

namespace BICGame.src.map.tiles
{
    /// <summary>
    /// Speed tile prototype kept for map references.
    /// Character speed effects were not fully implemented in time.
    /// </summary>
    public class SpeedTile : Tile
    {
        /// <summary> Multiplier applied to the speed of any entity on this tile. </summary>
        public float SpeedMultiplier { get; private set; } = 1.5f;

        /// <summary>
        /// Initializes the speed tile visual.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        public SpeedTile(Game game) : base(game, 7, "speed_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}
