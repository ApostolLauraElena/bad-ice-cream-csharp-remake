using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct simplu de tip măr, cu scor de bază.
internal class Apple : Fruit
{
    /// @brief Inițializează mărul la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Apple(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/mar.png", position)
    {
        ScoreValue = 10;
    }

}
