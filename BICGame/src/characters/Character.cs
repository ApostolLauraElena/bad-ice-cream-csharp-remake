using System.Numerics;
using BICEngine.core;
using BICEngine.core.utils;

namespace BICGame.src.characters
{
    /// <summary>
    /// Base class for playable characters end enemies
    /// </summary>
    public class Character : Node2D
    {
        protected float speed = 0f;
        public Character(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base (game, position, scale, rotation)
        {
        }

        protected override void Ready()
        {
            base.Ready();
            Logger.WarnIf(speed == 0, $"Speed is 0 inside {GetType().Name}");
        }
    }
}
