using BICEngine.core;
using BICGame.src.map;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct care se teleportează periodic după o animație de micșorare.
internal class Cherry : Fruit
{
    private float _timer = 0;
    private float _teleportTime = 4f;
    private Random _rng = new Random();

    // Stările animației
    private enum CherryState { Idle, Shrinking, Growing }
    private CherryState _currentState = CherryState.Idle;

    // Setările pentru efectul de Scale
    private float _maxScale = 2f;   // Dimensiunea ei standard (din clasa de bază)
    private float _scaleSpeed = 8f; // Cât de rapid face animația (unități pe secundă)

    /// @brief Inițializează cireșele la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Cherry(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/cirese.png", position)
    {
        ScoreValue = 40;
        this.Scale = new Vector2(_maxScale, _maxScale);
    }

    /// @brief Actualizează animația de scalare, teleportarea și logica de bază a fructului.
    /// @param delta Timpul scurs de la ultimul frame.
    public override void Update(float delta)
    {
        base.Update(delta); // Logica de îngheț și coliziuni

        // Dacă e înghețată, se oprește și animația de scale în locul în care era (efect cool!)
        if (_isCollected || MapReference == null || _isFrozen) return;

        // Logica animației și a teleportării
        switch (_currentState)
        {
            case CherryState.Idle:
                _timer += delta;
                if (_timer >= _teleportTime)
                {
                    _timer = 0f;
                    _currentState = CherryState.Shrinking; // Începe să se facă mică
                }
                break;

            case CherryState.Shrinking:
                float shrinkVal = Scale.X - (_scaleSpeed * delta);

                if (shrinkVal <= 0.1f) // Când s-a făcut suficient de mică
                {
                    Scale = new Vector2(0.1f, 0.1f);
                    Teleport(); // Acum o mutăm fizic, cât timp e "invizibilă"
                    _currentState = CherryState.Growing; // Începe să crească la loc
                }
                else
                {
                    Scale = new Vector2(shrinkVal, shrinkVal);
                }
                break;

            case CherryState.Growing:
                float growVal = Scale.X + (_scaleSpeed * delta);

                if (growVal >= _maxScale) // Când a ajuns la loc la mărimea maximă
                {
                    Scale = new Vector2(_maxScale, _maxScale);
                    _currentState = CherryState.Idle; // Reîncepe cronometrul de 4 secunde
                }
                else
                {
                    Scale = new Vector2(growVal, growVal);
                }
                break;
        }
    }

    /// @brief Mută cireșele într-o celulă liberă aleasă aleatoriu.
    private void Teleport()
    {
        if (MapReference == null)
            return;

        bool foundSpot = false;
        int randomGridX = 0;
        int randomGridY = 0;
        int attempts = 0;

        while (!foundSpot && attempts < 50)
        {
            randomGridX = _rng.Next(1, MapReference.Width - 1);
            randomGridY = _rng.Next(1, MapReference.Height - 1);

            // Ne asigurăm că noua poziție e liberă de obstacole
            if (!MapReference.IsSpaceOccupied(randomGridX, randomGridY))
            {
                foundSpot = true;
            }

            attempts++;
        }

        if (foundSpot)
        {
            Position = new Vector2(randomGridX * Grid.TILE_SIZE, randomGridY * Grid.TILE_SIZE);
            Console.WriteLine($"[Cherry] S-a teleportat la Grid({randomGridX}, {randomGridY})");
        }
    }
}
