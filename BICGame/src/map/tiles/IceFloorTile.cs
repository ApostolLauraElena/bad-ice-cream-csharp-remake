/******************************************************************************
 *
 *  File: IceFloorTile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a slippery tile.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine;
using BICEngine.core;
using System;
using System.Collections.Generic;
using System.Text;


namespace BICGame.src.map.tiles
{
        /// <summary> 
        /// Ice floor tile. When the player is on this, they slide until hitting a wall. 
        /// Sliding behavior was not fully implemented in time, but the tile remains available for map references.
        /// </summary>
    public class IceFloorTile : Tile
    {
        /// <summary>
        /// Initializes the ice floor tile visual.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        public IceFloorTile(Game game) : base(game, 1, "ice_floor.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}
