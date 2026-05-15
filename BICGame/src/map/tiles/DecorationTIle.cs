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
        /// <summary> Initializes a decorative tile using the floor.png texture. </summary>
        public DecorationTile(Game game) : base(game, 0, "floor_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}