using BICEngine.core;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct simplu de tip cocos, cu scor de bază.
internal class Cocos : Fruit
{
    /// @brief Inițializează nuca de cocos la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Cocos(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/cocos.png", position)
    {
        ScoreValue = 10;
    }

}
