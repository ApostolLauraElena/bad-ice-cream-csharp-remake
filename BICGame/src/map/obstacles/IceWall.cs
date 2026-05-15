using BICEngine;
using BICEngine.core;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BICGame.src.map.obstacles
{
    /// <summary> 
    /// A destructible ice wall. Can be melted by HeatTiles or destroyed by players/MovingWalls. 
    /// </summary>
    public class IceWall : Zid
    {
        /// <summary> Initializes the ice wall with its specific texture. </summary>
        public IceWall(Game game) : base(game, "wall_ice.png")
        {
            _sprite.Tint = new Color(0.5f, 0.5f, 0.5f, 0.6f);
        }

        /// <summary> 
        /// Disables collision and schedules the object for deletion from the game world. 
        /// </summary>
        public void DestroyWall()
        {
            this.HasCollision = false;
            // Marks the node to be removed safely at the end of the frame
            QueueFree();
        }
    }
}