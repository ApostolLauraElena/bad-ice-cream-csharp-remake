using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy that chases the player and periodically stops to create or break a line of ice.
/// </summary>
public class Enemy7 : Enemy
{
    private enum State { Chasing, Preparing }

    private State _currentState = State.Chasing;
    private float _stateTimer = 0f;

    private float _chaseDuration = 4.0f; 
    private float _prepareDuration = 1.5f;

    public Enemy7(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = 120f;

        Texture2D tex = AssetManager.LoadTexture("hop.png");
        _animation.AddAnimation(0, tex, new(2, 2), 0, 0, 1, 6);
        _animation.Play(0);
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
                    System.Console.WriteLine("Enemy 7 se oprește ca să cripteze gheața...");
                }
                break;

            case State.Preparing:
                if (_stateTimer >= _prepareDuration)
                {
                    CastIceLine();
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

    /// <summary>
    /// Logic to interact with the Grid and create/break an ice line.
    /// </summary>
    private void CastIceLine()
    {
        System.Console.WriteLine("Enemy 7 a format o linie de gheață!");

        // TODO: Aici va veni comunicarea cu clasa Grid.
        // Îi vei spune direcția în care se uită inamicul și gridul va umple matricea 
        // cu tile-uri de gheață până întâlnește un obstacol.
    }
}