/******************************************************************************
 *
 *  File: DecorationTile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a decorative floor tile used as the background of the level.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using System;
using System.Collections.Generic;
using System.Text;
using BICEngine;
using BICEngine.core;
using System;
using System.Numerics;

namespace BICGame.src.map.tiles
{
    /// <summary> 
    /// Just for decoration. Represents a standard floor tile with no special effects. 
    /// </summary>
    public class DecorationTile : Tile
    {
        /// <summary> Initializes a decorative tile using the floor texture. </summary>
        /// <param name="game">Reference to the main game object.</param>
        public DecorationTile(Game game) : base(game, 0, "floor_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}
