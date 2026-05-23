/******************************************************************************
 *
 *  File: GameUi.cs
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
    public class Tile : Node2D
    {
        public int TileId { get; private set; }
        protected Sprite2D _sprite;
        /// <summary>
        /// Initializes a new tile with an ID and loads its texture from the tiles subfolder.
        /// </summary>
        /// <param name="game"></param>
        /// <param name="id"></param>
        /// <param name="textureRelativePath"></param>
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
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void SetGridPosition(int x, int y)
        {
            this.Position = new Vector2(x * 32, y * 32);
        }
    }
}