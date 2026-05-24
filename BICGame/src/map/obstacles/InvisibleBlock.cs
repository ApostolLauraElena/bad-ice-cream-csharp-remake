/******************************************************************************
 *
 *  File: InvisibleBlock.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements an invisible wall that can't be destroyed or passed through.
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
    /// A wall that is invisible during gameplay. 
    /// Can selectively block players or enemies. 
    /// Selective blocking was not fully implemented in the final game due to time constraints.
    /// </summary>
    public class InvisibleBlock : Zid
    {
        /// <summary> If true, enemies cannot pass through this block. </summary>
        public bool BlocksEnemies { get; private set; } = false;

        /// <summary> If true, players cannot pass through this block. </summary>
        public bool BlocksPlayer { get; private set; } = true;

        /// <summary> Initializes the invisible block. Texture should be fully transparent or a debug helper. </summary>
        public InvisibleBlock(Game game) : base(game, "wall_invisible.png")
        {
            // Optional: Ensure the sprite is not rendered at all during runtime
            // sprite.Visible = false; 
        }
    }
}
