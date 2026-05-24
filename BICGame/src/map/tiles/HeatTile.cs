/******************************************************************************
 *
 *  File: GameUi.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements an tile that can melt Ice Walls after a short period of time.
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

namespace BICGame.src.map.tiles
{
    public class HeatTile : Tile
    {
        private float meltTime = 3.0f;
        private float timer = 0f;

        public HeatTile(Game game) : base(game, 8, "heat_tile.png")
        {
        }

        /// <summary> Updates melting timer if an ice wall is detected above. </summary>
        public void CheckIceMelting(float deltaTime, bool hasIceOnTop)
        {
            if (hasIceOnTop)
            {
                timer += deltaTime;
                if (timer >= meltTime)
                {
                    // Logic to trigger ice destruction will be handled in Grid
                    timer = 0;
                }
            }
            else
            {
                timer = 0;
            }
        }

        /// <summary> Returns true if the melting timer has reached its limit. </summary>
        public bool IsMeltComplete() => timer >= meltTime;
    }
}