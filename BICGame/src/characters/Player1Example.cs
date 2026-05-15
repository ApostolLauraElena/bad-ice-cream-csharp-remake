using BICEngine.core;
using BICEngine.core.resources;
using BICEngine.core.systems;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.characters;

/// @brief Configurare concretă pentru primul jucător, folosind tastele WASD și Tab.
public class Player1Example : Player
{
    /// @brief Inițializează primul jucător, animațiile și maparea input-ului.
    /// @param game Instanța jocului.
    /// @param position Poziția inițială în lume.
    /// @param scale Scala inițială a jucătorului.
    /// @param rotation Rotația inițială a jucătorului.
    public Player1Example(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        Texture2D moveTexture = AssetManager.LoadTexture("character_1-8.png");

        _animation.AddAnimation((int)AnimationNames.MoveLeft, moveTexture, new(16, 20), 1, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveUp, moveTexture, new(16, 20), 3, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveRight, moveTexture, new(16, 20), 2, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.MoveDown, moveTexture, new(16, 20), 0, 0, 3, 6);
        _animation.AddAnimation((int)AnimationNames.Idle, moveTexture, new(16, 20), 0, 1, 1, 6);

        _moveLeft = ActionNames.MoveLeft1;
        _moveRight = ActionNames.MoveRight1;
        _moveUp = ActionNames.MoveUp1;
        _moveDown = ActionNames.MoveDown1;
        _useIceAbility = ActionNames.UseIceAbility1;

        this.ZIndex = 10;

        InputMap.AddAction(_moveLeft, new(KeyboardKey.A));
        InputMap.AddAction(_moveRight, new(KeyboardKey.D));
        InputMap.AddAction(_moveUp, new(KeyboardKey.W));
        InputMap.AddAction(_moveDown, new(KeyboardKey.S));
        InputMap.AddAction(_useIceAbility, new(KeyboardKey.Tab));
    }
}
