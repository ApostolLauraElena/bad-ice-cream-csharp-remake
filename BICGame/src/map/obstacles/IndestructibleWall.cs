/******************************************************************************
 *
 *  File: IndestructibleWall.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements an indestructible wall.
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

namespace BICGame.src.map.obstacles
{
    /// <summary> 
    /// A permanent wall that cannot be destroyed by any means. 
    /// Blocks all entities and causes MovingWalls to change direction.
    /// </summary>
    public class IndestructibleWall : Zid
    {
        /// <summary> Initializes the indestructible wall with its specific texture. </summary>
        /// <param name="game">Reference to the main game object.</param>
        public IndestructibleWall(Game game) : base(game, "wall_indestructible.png")
        {
        }
    }
}
