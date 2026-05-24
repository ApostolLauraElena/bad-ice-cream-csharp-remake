/******************************************************************************
 *
 *  File: Tile.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Coordinates all the tiles inside the folder.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map.obstacles;
using Raylib_cs;
using System;
using System.Numerics;

namespace BICGame.src.map.tiles
{
    /// <summary>
    /// Base visual tile node used by layer 1 of the grid.
    /// </summary>
    public class Tile : Node2D
    {
        /// <summary>
        /// Numeric identifier used by level data for this tile type.
        /// </summary>
        public int TileId { get; private set; }
        protected Sprite2D _sprite;
        /// <summary>
        /// Initializes a new tile with an ID and loads its texture from the tiles subfolder.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="id">Tile identifier.</param>
        /// <param name="textureRelativePath">Texture path relative to the tiles folder.</param>
        public Tile(Game game, int id, string textureRelativePath)
            : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            this.TileId = id;

            _sprite = new Sprite2D(game, new Vector2(0, 0), new Vector2(1, 1), 0f);

            _sprite.Texture = AssetManager.LoadTexture("tiles/" + textureRelativePath);

            this.AddChild(_sprite);
        }
        /// <summary>
        /// Sets the tile's world position based on grid coordinates and tile size.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        public void SetGridPosition(int x, int y)
        {
            this.Position = new Vector2(x * 32, y * 32);
        }
    }
}
