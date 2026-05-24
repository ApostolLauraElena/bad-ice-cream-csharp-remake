/******************************************************************************
 *
 *  File: TeleportTile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a tile similar with the Tunnel.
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
using System.Numerics;
using System.Text;

namespace BICGame.src.map.tiles
{
    /// <summary>
    /// Teleport tile prototype kept for map references.
    /// Full player teleport integration was not implemented in time.
    /// </summary>
    public class TeleportTile : Tile
    {
        /// <summary>
        /// Reference to the paired teleport destination.
        /// </summary>
        public TeleportTile? TargetTeleport { get; set; }

        /// <summary>
        /// Initializes the teleport tile visual.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        public TeleportTile(Game game) : base(game, 6, "teleport_tile.png")
        {
            _sprite.ZIndex = -100;
        }

        /// <summary>
        /// Returns the paired teleport destination when one is configured.
        /// </summary>
        /// <returns>The paired teleport position, or this tile position when unpaired.</returns>
        public Vector2 GetDestination()
        {
            if (TargetTeleport != null)
            {
                return TargetTeleport.Position;
            }
            return this.Position; 
        }
    }
}
