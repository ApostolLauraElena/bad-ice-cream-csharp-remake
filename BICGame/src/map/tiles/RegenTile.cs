/******************************************************************************
 *
 *  File: RegenTile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a tile that can automatically generate Ice Walls on itself.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src.map.tiles
{
    /// <summary>
    /// Regeneration tile prototype kept for map references.
    /// Automatic ice regeneration was not fully implemented in time.
    /// </summary>
    public class RegenTile : Tile
    {
        /// <summary> Initializes the regeneration tile. ID: 3 </summary>
        public RegenTile(Game game) : base(game, 3, "regen_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}
