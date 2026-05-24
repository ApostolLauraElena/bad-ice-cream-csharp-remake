/******************************************************************************
 *
 *  File: Tunnel.cs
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
    /// <summary>
    /// Multi-tile tunnel prototype kept because level factory references can still point to it.
    /// It was not fully implemented in the final game due to time constraints.
    /// </summary>
    public class Tunnel : SpecialEntity
    {
        /// <summary>
        /// Width occupied by the tunnel in grid cells.
        /// </summary>
        public int WidthInTiles { get; private set; }

        /// <summary>
        /// Height occupied by the tunnel in grid cells.
        /// </summary>
        public int HeightInTiles { get; private set; }

        /// <summary> 
        /// Creates a tunnel and fills it with wall components. 
        /// Use "tunnel_top.png" or similar for the visual.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="width">Tunnel width in tiles.</param>
        /// <param name="height">Tunnel height in tiles.</param>
        /// <param name="textureName">Texture used for each tunnel component.</param>
        public Tunnel(Game game, int width, int height, string textureName) : base(game)
        {
            this.WidthInTiles = width;
            this.HeightInTiles = height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Create one wall component for each tile occupied by the tunnel.
                    Zid comp = new Zid(game, textureName);

                    // Position each component relative to the SpecialEntity origin.
                    comp.Position = new Vector2(x * Grid.TILE_SIZE, y * Grid.TILE_SIZE);

                    this.AddChild(comp);
                    components.Add(comp);
                }
            }
        }
    }
}
