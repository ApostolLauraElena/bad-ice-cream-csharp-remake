/******************************************************************************
 *
 *  File: IceWall.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a basic ice destroyable wall.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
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
        /// <param name="game">Reference to the main game object.</param>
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
            // Mark the node to be removed safely at the end of the frame.
            QueueFree();
        }
    }
}
