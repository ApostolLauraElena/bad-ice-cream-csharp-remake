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