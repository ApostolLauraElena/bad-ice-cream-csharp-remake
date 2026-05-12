using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src.map.effects
{
    /// <summary> 
    /// An interactive environmental object. Can be lit or extinguished. 
    /// Often used as a checkpoint or light source.
    /// </summary>
    public class Campfire : Node2D
    {
        private Sprite2D sprite;

        /// <summary> Gets whether the campfire is currently burning. </summary>
        public bool IsLit { get; private set; } = true;

        private float reigniteTimer = 0f;

        /// <summary> Initializes the campfire with its default texture. </summary>
        public Campfire(Game game) : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            sprite = new Sprite2D(game, new Vector2(0, 0), new Vector2(1, 1), 0f);

            // Note: Ensure campfire.png is in the root of the resources or adjust path
            sprite.Texture = AssetManager.LoadTexture("campfire.png");

            this.AddChild(sprite);
        }

        /// <summary> Extinguishes the fire. Logic for reigniting can be added to Update. </summary>
        public void Extinguish()
        {
            IsLit = false;
        }
    }
}