using BICEngine.core;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct care fuge de jucător și poate încerca să se ascundă în gheață.
internal class Nut : Fruit
{
    private float _speed = 150f;
    private float _runDistance = 250f;

    private bool _isMoving = false;
    private Vector2 _targetPosition;

    private float _stunTimer = 0f;
    private bool _wasFrozen = false;

    /// @brief Inițializează nuca la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Nut(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/nuca.png", position)
    {
        ScoreValue = 50;
        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// @brief Actualizează fuga, starea de îngheț și deplasarea nucii.
    /// @param delta Timpul scurs de la ultimul frame.
    public override void Update(float delta)
    {
        base.Update(delta); // Fruit rezolvă starea de _isFrozen

        if (_isCollected)
            return;

        // --- 1. LOGICA DE STUN / DEZGHEȚARE ---
        if (_isFrozen)
        {
            _wasFrozen = true;
            _isMoving = false;

            // O forțăm să fie centrată perfect pe grilă când îngheață
            Position = new Vector2(
                (float)Math.Round(Position.X / Grid.TILE_SIZE) * Grid.TILE_SIZE,
                (float)Math.Round(Position.Y / Grid.TILE_SIZE) * Grid.TILE_SIZE
            );
            return;
        }
        else if (_wasFrozen)
        {
            _wasFrozen = false;
            _stunTimer = 1.0f; // 1 secundă de cooldown
        }

        if (_stunTimer > 0)
        {
            _stunTimer -= delta;
        }

        // Calculăm grila EXACTĂ în care se află acum
        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        // Luăm decizii de drum DOAR când stă pe loc într-o căsuță perfect
        if (!_isMoving)
        {
            bool isGoingToIce = false;

            // --- 2. ÎNCERCĂM SĂ NE ASCUNDEM (doar dacă nu are Stun) ---
            if (_stunTimer <= 0)
            {
                Vector2[] directions = { new(0, -1), new(0, 1), new(-1, 0), new(1, 0) };
                foreach (var dir in directions)
                {
                    int checkX = currentGridX + (int)dir.X;
                    int checkY = currentGridY + (int)dir.Y;
                    Node2D node = MapReference?.GetLayer2Node(checkX, checkY);

                    if (node is IceWall)
                    {
                        _targetPosition = new Vector2(checkX * Grid.TILE_SIZE, checkY * Grid.TILE_SIZE);
                        _isMoving = true;
                        isGoingToIce = true;
                        Console.WriteLine("[Nut] Nuca fuge in gheata!");
                        break;
                    }
                }
            }

            // --- 3. LOGICA DE FUGĂ ANTI-COLȚURI (dacă nu fuge spre gheață) ---
            if (!isGoingToIce && Node.IsValid(ref _playerRef))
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

                        // Dacă se poate duce în acea căsuță...
                        if (CanMoveTo(checkPos))
                        {
                            // Calculăm ce distanță ar fi față de jucător de acolo
                            float distFromNextToPlayer = Vector2.Distance(checkPos, _playerRef!.GlobalPosition);

                            // O alegem pe cea care ne dă cea mai MARE distanță
                            if (distFromNextToPlayer > maxDist)
                            {
                                maxDist = distFromNextToPlayer;
                                bestPos = checkPos;
                                foundEscape = true;
                            }
                        }
                    }

                    // Am găsit o ieșire validă
                    if (foundEscape)
                    {
                        _targetPosition = bestPos;
                        _isMoving = true;
                    }
                }
            }
        }

        // --- 4. EXECUTAREA GLISĂRII ---
        if (_isMoving)
        {
            float step = _speed * delta;
            Vector2 vectorToTarget = _targetPosition - Position;

            if (vectorToTarget.Length() <= step)
            {
                Position = _targetPosition; // Așezare PERFECTĂ pe grilă la sfârșitul glisării
                _isMoving = false;
            }
            else
            {
                Position += Vector2.Normalize(vectorToTarget) * step;
            }
        }
    }
}
