using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src.map.tiles
{
    public class RegenTile : Tile
    {
        /// <summary> Initializes the regeneration tile. ID: 3 </summary>
        public RegenTile(Game game) : base(game, 3, "regen_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}