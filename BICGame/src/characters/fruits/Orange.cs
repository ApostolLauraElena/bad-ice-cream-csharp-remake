using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct simplu de tip portocală, cu scor de bază.
internal class Orange : Fruit
{
    /// @brief Inițializează portocala la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Orange(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/portocala.png", position)
    {
        ScoreValue = 10;
    }

}
