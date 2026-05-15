using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct simplu de tip banană, cu scor de bază.
internal class Banana : Fruit
{
    /// @brief Inițializează banana la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Banana(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/banana.png", position)
    {
        ScoreValue = 10;
    }

}
