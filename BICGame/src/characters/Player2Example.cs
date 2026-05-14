using BICEngine.core;
using BICEngine.core.resources;
using BICEngine.core.systems;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters;

/// @brief Configurare concretă pentru al doilea jucător, folosind tastele săgeți.
public class Player2Example : Player
{
    /// @brief Inițializează al doilea jucător, animațiile și maparea input-ului.
    /// @param game Instanța jocului.
    /// @param position Poziția inițială în lume.
    /// @param scale Scala inițială a jucătorului.
    /// @param rotation Rotația inițială a jucătorului.
    public Player2Example(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        Texture2D moveTexture = AssetManager.LoadTexture("character_1-8.png");

        _animation.AddAnimation((int)AnimationNames.MoveLeft,  moveTexture, new(16, 20), 1, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveUp,    moveTexture, new(16, 20), 3, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveRight, moveTexture, new(16, 20), 2, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveDown,  moveTexture, new(16, 20), 0, 0 + 3, 3, 6);
        _animation.AddAnimation((int)AnimationNames.Idle,      moveTexture, new(16, 20), 0, 1 + 3, 1, 6);

        _moveLeft = ActionNames.MoveLeft2;
        _moveRight = ActionNames.MoveRight2;
        _moveUp = ActionNames.MoveUp2;
        _moveDown = ActionNames.MoveDown2;
        InputMap.AddAction(_moveLeft, new(KeyboardKey.Left));
        InputMap.AddAction(_moveRight, new(KeyboardKey.Right));
        InputMap.AddAction(_moveUp, new(KeyboardKey.Up));
        InputMap.AddAction(_moveDown, new(KeyboardKey.Down));
    }
}
