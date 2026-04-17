using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player, stops to prepare, and dashes rapidly towards them.
/// </summary>
public class Enemy8 : Enemy
{
    private enum State
    {
        Chasing,
        Preparing,
        Dashing,
        Resting
    }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;
    private Vector2 _dashDirection = Vector2.Zero;

    private float _dashSpeed = 350f; // Viteza foarte mare pentru dash
    private float _normalSpeed = 100f; // Viteza medie de urmarire

    private float _chaseDuration = 3.0f;
    private float _prepareDuration = 1.0f;
    private float _dashDuration = 0.5f;
    private float _restDuration = 1.5f;

    public Enemy8(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = _normalSpeed;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver || !Node.IsValid(ref _playerRef)) return;

        _stateTimer += delta;

        switch (_currentState)
        {
            case State.Chasing:
                MoveTowardsPlayer(delta);
                if (_stateTimer >= _chaseDuration)
                {
                    _currentState = State.Preparing;
                    _stateTimer = 0f;
                }
                break;

            case State.Preparing:
                _dashDirection = Vector2.Normalize(_playerRef!.GlobalPosition - this.GlobalPosition);
                if (_stateTimer >= _prepareDuration)
                {
                    _currentState = State.Dashing;
                    _stateTimer = 0f;
                }
                break;

            case State.Dashing:
                // Se misca foarte repede intr-o linie dreapta
                Position += _dashDirection * _dashSpeed * delta;
                // TODO când aveți harta: dacă se lovește de zid în dash, sparge zidul și trece la Resting
                if (_stateTimer >= _dashDuration)
                {
                    _currentState = State.Resting;
                    _stateTimer = 0f;
                }
                break;

            case State.Resting:
                // Se odihneste dupa dash
                if (_stateTimer >= _restDuration)
                {
                    _currentState = State.Chasing;
                    _stateTimer = 0f;
                }
                break;
        }
    }

    private void MoveTowardsPlayer(float delta)
    {
        Vector2 direction = _playerRef!.GlobalPosition - this.GlobalPosition;
        if (direction.LengthSquared() > 0)
        {
            Position += Vector2.Normalize(direction) * speed * delta;
        }
    }
}