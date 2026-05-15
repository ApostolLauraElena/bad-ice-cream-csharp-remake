using BICEngine.core;
using BICGame.src.map;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct rapid care încearcă să se îndepărteze inteligent de jucător.
internal class Pear : Fruit
{
    private float _speed = 250f;       // Viteză FOARTE mare (Nuca avea 150)
    private float _runDistance = 300f; // Distanța de la care te simte și începe să fugă

    private bool _isMoving = false;
    private Vector2 _targetPosition;

    /// @brief Inițializează para la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Pear(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/para.png", position)
    {
        ScoreValue = 60; // Scorul pentru pară

        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// @brief Actualizează fuga față de jucător și starea de îngheț.
    /// @param delta Timpul scurs de la ultimul frame.
    public override void Update(float delta)
    {
        base.Update(delta); // Logica de bază (dacă pui gheață peste ea, va îngheța)

        if (_isCollected)
            return;

        // Dacă ai înghețat-o tu, se oprește și se centrează pe grilă
        if (_isFrozen)
        {
            _isMoving = false;
            Position = new Vector2(
                (float)Math.Round(Position.X / Grid.TILE_SIZE) * Grid.TILE_SIZE,
                (float)Math.Round(Position.Y / Grid.TILE_SIZE) * Grid.TILE_SIZE
            );
            return;
        }

        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        // --- LOGICA DE FUGĂ INTELIGENTĂ ---
        if (!_isMoving)
        {
            if (Node.IsValid(ref _playerRef))
            {
                float distToPlayer = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition);

                if (distToPlayer < _runDistance)
                {
                    Vector2[] escapeDirs = { new(0, -1), new(0, 1), new(-1, 0), new(1, 0) };
                    Vector2 bestPos = Position;
                    float maxDist = -1f;
                    bool foundEscape = false;

                    // Testăm toate cele 4 direcții din jur
                    foreach (var dir in escapeDirs)
                    {
                        int checkX = currentGridX + (int)dir.X;
                        int checkY = currentGridY + (int)dir.Y;
                        Vector2 checkPos = new Vector2(checkX * Grid.TILE_SIZE, checkY * Grid.TILE_SIZE);

                        if (CanMoveTo(checkPos))
                        {
                            float distFromNextToPlayer = Vector2.Distance(checkPos, _playerRef!.GlobalPosition);

                            if (distFromNextToPlayer > maxDist)
                            {
                                maxDist = distFromNextToPlayer;
                                bestPos = checkPos;
                                foundEscape = true;
                            }
                        }
                    }

                    if (foundEscape)
                    {
                        _targetPosition = bestPos;
                        _isMoving = true;
                    }
                }
            }
        }

        if (_isMoving)
        {
            float step = _speed * delta;
            Vector2 vectorToTarget = _targetPosition - Position;

            if (vectorToTarget.Length() <= step)
            {
                Position = _targetPosition; // Așezare PERFECTĂ pe grilă
                _isMoving = false;
            }
            else
            {
                Position += Vector2.Normalize(vectorToTarget) * step;
            }
        }
    }
}
