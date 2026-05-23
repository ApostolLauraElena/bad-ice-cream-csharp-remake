/******************************************************************************
 *
 *  File: GameUi.cs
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
    public class TeleportTile : Tile
    {
        /// <summary>
        /// Reference to the paired teleport destination.
        /// </summary>
        public TeleportTile? TargetTeleport { get; set; }

        public TeleportTile(Game game) : base(game, 6, "teleport_tile.png")
        {
            _sprite.ZIndex = -100;
        }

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