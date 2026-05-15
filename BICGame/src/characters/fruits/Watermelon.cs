using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct simplu de tip pepene, cu scor de bază.
internal class Watermelon : Fruit
{
    /// @brief Inițializează pepenele la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Watermelon(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/pepene.png", position) 
    {
        ScoreValue = 10;
    }

}
