using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src.map.obstacles
{
    /// <summary> Base class for all obstacle objects in Layer 2. </summary>
    public class Zid : Node2D
    {
        protected Sprite2D _sprite;

        /// <summary> Indicates if this obstacle blocks movement. </summary>
        public bool HasCollision { get; protected set; } = true;

        /// <summary> Initializes a new wall obstacle with a texture from the tiles folder. </summary>
        public Zid(Game game, string textureRelativePath)
            : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            _sprite = new Sprite2D(game, new Vector2(0, 0), new Vector2(1, 1), 0f);

            // Texture path matches AssetManager logic
            _sprite.Texture = AssetManager.LoadTexture("tiles/" + textureRelativePath);

            this.AddChild(_sprite);
        }

        /// <summary> Sets the world position based on grid coordinates. </summary>
        public void SetGridPosition(int x, int y)
        {
            this.Position = new Vector2(x * Grid.TILE_SIZE, y * Grid.TILE_SIZE);
        }
    }
}