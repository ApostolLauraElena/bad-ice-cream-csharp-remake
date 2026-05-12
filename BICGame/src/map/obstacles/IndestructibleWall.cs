using BICEngine;
using BICEngine.core;
using System;
using System.Collections.Generic;
using System.Text;

namespace BICGame.src.map.obstacles
{
    /// <summary> 
    /// A permanent wall that cannot be destroyed by any means. 
    /// Blocks all entities and causes MovingWalls to change direction.
    /// </summary>
    public class IndestructibleWall : Zid
    {
        /// <summary> Initializes the indestructible wall with its specific texture. </summary>
        public IndestructibleWall(Game game) : base(game, "wall_indestructible.png")
        {
        }
    }
}