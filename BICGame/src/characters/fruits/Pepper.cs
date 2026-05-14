using BICEngine.core;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct care se deplasează lent și poate topi pereții de gheață.
internal class Pepper : Fruit
{
    private float _speed = 60f; // Viteză lentă
    private float _timer = 0;
    private float _time = 2.5f; // Schimbă direcția mai rar (fiind lent)
    private Vector2 _targetPosition;
    private Vector2 _currentDirection = Vector2.Zero;
    private bool _isMoving = false;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    /// @brief Inițializează ardeiul la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Pepper(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ardei.png", position)
    {
        ScoreValue = 80;
        PickRandomDirection();


        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
        }
    }

    /// @brief Actualizează deplasarea ardeiului și interacțiunea cu gheața.
    /// @param delta Timpul scurs de la ultimul frame.
    public override void Update(float delta)
    {
        base.Update(delta); // Aici se va apela CheckIceStatus() ca să topească gheața

        if (_isCollected || MapReference == null)
            return;

        if (!_isMoving)
        {
            _timer += delta;
            if (_timer >= _time)
            {
                _timer = 0;
                PickRandomDirection();
            }

            // AICI E FIX-UL: Aflăm grila perfectă curentă
            int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
            int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

            // Calculăm destinația folosind int-urile grilei, ca să fie mereu multiplu perfect de TILE_SIZE (32, 64, 96 etc.)
            Vector2 nextPosition = new Vector2(
                (currentGridX + _currentDirection.X) * Grid.TILE_SIZE,
                (currentGridY + _currentDirection.Y) * Grid.TILE_SIZE
            );

            if (CanMoveTo(nextPosition))
            {
                _targetPosition = nextPosition;
                _isMoving = true;
            }
            else
            {
                PickRandomDirection();
            }
        }
        else
        {
            float step = _speed * delta;
            Vector2 vectorToTarget = _targetPosition - Position;

            if (vectorToTarget.Length() <= step)
            {
                // Aici îl așezăm FORȚAT și precis pe grid la finalul mișcării
                Position = _targetPosition;
                _isMoving = false;
            }
            else
            {
                Position += Vector2.Normalize(vectorToTarget) * step;
            }
        }
    }

    /// @brief Alege aleatoriu următoarea direcție de deplasare.
    private void PickRandomDirection()
    {
        _currentDirection = _directions[_rng.Next(_directions.Length)];
    }

    /// <summary>
    /// Suprascriem verificarea ca să îi permitem să intre în IceWall și să evite player-ul.
    /// </summary>
    /// @param position Poziția în lume care trebuie verificată.
    /// @return True dacă ardeiul poate intra în celula respectivă, altfel false.
    protected override bool CanMoveTo(Vector2 position)
    {
        if (MapReference == null) return false;

        int gridX = (int)Math.Round(position.X / Grid.TILE_SIZE);
        int gridY = (int)Math.Round(position.Y / Grid.TILE_SIZE);

        // 1. Nu iese din hartă
        if (gridX <= 0 || gridY <= 0 || gridX >= MapReference.Width - 1 || gridY >= MapReference.Height - 1)
            return false;

        // 2. Nu calcă pe player
        if (MapReference.IsCharacterAt(gridX, gridY))
            return false;

        // 3. Verificăm obstacolele
        if (MapReference.IsSpaceOccupied(gridX, gridY))
        {
            Node2D node = MapReference.GetLayer2Node(gridX, gridY);

            // Dacă e gheață, e perfect, poate trece prin ea ca să o topească!
            if (node is IceWall)
            {
                return true;
            }

            // Dacă e IndestructibleWall sau altceva, se blochează
            return false;
        }

        return true;
    }

    /// <summary>
    /// Suprascriem interacțiunea cu gheața. În loc să înghețe, Ardeiul Iute topește peretele.
    /// </summary>
    protected override void CheckIceStatus()
    {
        if (MapReference == null) return;

        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        Node2D currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

        if (currentNode is IceWall iceWall)
        {
            // 1. Distrugem nodul vizual (din motorul tău / Godot)
            iceWall.QueueFree();

            // 2. Ștergem referința din Grilă (Layer 2) ca celelalte caractere să știe că e liber!
            MapReference.ClearNodeFromLayer(2, currentGridX, currentGridY);

            Console.WriteLine("[ChiliPepper] Un perete de gheata s-a topit!");
        }
    }
}
