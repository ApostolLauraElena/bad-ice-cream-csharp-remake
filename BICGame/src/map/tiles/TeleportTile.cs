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