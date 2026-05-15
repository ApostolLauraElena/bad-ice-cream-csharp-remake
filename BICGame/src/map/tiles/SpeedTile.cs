using BICEngine;
using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;

namespace BICGame.src.map.tiles
{
    public class SpeedTile : Tile
    {
        /// <summary> Multiplier applied to the speed of any entity on this tile. </summary>
        public float SpeedMultiplier { get; private set; } = 1.5f;

        public SpeedTile(Game game) : base(game, 7, "speed_tile.png")
        {
            _sprite.ZIndex = -100;
        }
    }
}