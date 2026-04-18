using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player slowly, but gets tired and rests for a few seconds.
/// </summary>
public class Enemy4 : Enemy
{
    private enum State
    {
        Flying,
        Resting
    }

    private State _currentState = State.Flying;
    private float _stateTimer = 0f;
    
    private float _flyDuration = 4.0f; // Zboara 4 secunde
    private float _restDuration = 2.0f; // Se odihneste 2 secunde

    public Enemy4(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 60f; // Viteza lenta

        Texture2D tex = AssetManager.LoadTexture("hop.png");
        _animation.AddAnimation(0, tex, new(32, 32), 0, 0, 3, 6); // Id 0: Flying
        _animation.AddAnimation(1, tex, new(32, 32), 1, 0, 1, 0); // Id 1: Resting
        _animation.Play(0, 1.0f, true);
    }

    public override void Update(float delta)
    {
        base.Update(delta); 
        if (_isGameOver) return; 

        _stateTimer += delta;

        if (_currentState == State.Flying)
        {
            // Daca zboara, urmareste player-ul
            if (Node.IsValid(ref _playerRef))
            {
                Vector2 direction = _playerRef!.GlobalPosition - this.GlobalPosition;
                if (direction.LengthSquared() > 0)
                {
                    _direction = Vector2.Normalize(direction);
                    Position += _direction * speed * delta;
                }
            }

            // Verificam dacă a obosit
            if (_stateTimer >= _flyDuration)
            {
                _currentState = State.Resting;
                _stateTimer = 0f;
                _animation.Play(1); // Schimba animatia pe somn
            }
        }
        else if (_currentState == State.Resting)
        {
            // Cand se odihnește, nu modificam Position. Doar asteptam.
            if (_stateTimer >= _restDuration)
            {
                _currentState = State.Flying;
                _stateTimer = 0f;
                _animation.Play(0, 1.0f, true); // Revine la zbor
            }
        }
    }
}