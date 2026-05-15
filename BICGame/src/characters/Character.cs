using System.Numerics;
using BICEngine.core;
using BICEngine.core.utils;

namespace BICGame.src.characters
{
    /// @brief Clasa de bază pentru personaje jucabile și inamici.
    public class Character : Node2D
    {
        protected float speed = 0f;

        /// @brief Inițializează un personaj cu transformarea inițială.
        /// @param game Instanța jocului.
        /// @param position Poziția inițială în lume.
        /// @param scale Scala inițială a personajului.
        /// @param rotation Rotația inițială a personajului.
        public Character(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base (game, position, scale, rotation)
        {
        }

        /// @brief Verifică starea inițială a personajului după intrarea în scenă.
        protected override void Ready()
        {
            base.Ready();
            Logger.WarnIf(speed == 0, $"Speed is 0 inside {GetType().Name}");
        }


        public Vector2 GetPositionOnGrid(int tileSize)
        {
            if (tileSize == 0)
                return Vector2.Zero;
            return new Vector2(GlobalPosition.X / tileSize, GlobalPosition.Y / tileSize);
        }
    }
}
