/******************************************************************************
 *
 *  File: GameUi.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements an teleporter obstacle.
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
using System.Numerics;
using System.Text;

namespace BICGame.src.map.obstacles
{
    public class Tunnel : SpecialEntity
    {
        public int WidthInTiles { get; private set; }
        public int HeightInTiles { get; private set; }

        /// <summary> 
        /// Creates a tunnel and fills it with wall components. 
        /// Use "tunnel_top.png" or similar for the visual.
        /// </summary>
        public Tunnel(Game game, int width, int height, string textureName) : base(game)
        {
            this.WidthInTiles = width;
            this.HeightInTiles = height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Cream un zid component pentru fiecare tile din suprafata tunelului
                    Zid comp = new Zid(game, textureName);

                    // Pozitionam componenta relativ la originea SpecialEntity
                    comp.Position = new Vector2(x * Grid.TILE_SIZE, y * Grid.TILE_SIZE);

                    this.AddChild(comp);
                    components.Add(comp);
                }
            }
        }
    }
}