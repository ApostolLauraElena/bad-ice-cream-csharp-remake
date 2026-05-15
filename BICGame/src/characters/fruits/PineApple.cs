using BICEngine.core;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits;

/// @brief Fruct zburător care poate trece peste obstacole și își schimbă scala peste gheață.
internal class Pineapple : Fruit
{
    private float _speed = 120f; // Viteză medie
    private float _timer = 0;
    private float _time = 1.5f; // Schimbă direcția puțin mai des
    private Vector2 _targetPosition;
    private Vector2 _currentDirection = Vector2.Zero;
    private bool _isMoving = false;
    private Random _rng = new Random();

    private readonly Vector2[] _directions =
    {
        new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)
    };

    /// @brief Inițializează ananasul la poziția dată.
    /// @param game Instanța jocului.
    /// @param playerRef Referința către jucătorul care poate colecta fructul.
    /// @param position Poziția inițială în lume.
    public Pineapple(Game game, Node2D playerRef, Vector2 position = default) : base(game, playerRef, "fruits/ananas.png", position)
    {
        ScoreValue = 70; // Scor specific pentru Ananas
        PickRandomDirection();
        
        this.Scale = new Vector2(2.2f, 2.2f);
        this.InheritYSortValue = false;
        if (_sprite != null)
        {
            _sprite.InheritYSortValue = false;
            _sprite.Offset = new(-5.0f, 0.0f);
        }
    }

    /// @brief Actualizează deplasarea ananasului și efectul de zbor peste gheață.
    /// @param delta Timpul scurs de la ultimul frame.
    public override void Update(float delta)
    {
        base.Update(delta); // Verifică automat dacă intră în gheață

        // Dacă e colectat, nu are hartă sau e prins în gheață, anulăm mișcarea
        if (_isCollected || MapReference == null || _isFrozen)
        {
            _isMoving = false;
            return;
        }

        if (!_isMoving)
        {
            _timer += delta;
            if (_timer >= _time)
            {
                _timer = 0;
                PickRandomDirection();
            }

            float nextPosX = Position.X + (_currentDirection.X * Grid.TILE_SIZE);
            float nextPosY = Position.Y + (_currentDirection.Y * Grid.TILE_SIZE);
            Vector2 nextPosition = new Vector2(nextPosX, nextPosY);

            // Folosește noul CanMoveTo modificat mai jos
            if (CanMoveTo(nextPosition))
            {
                _targetPosition = nextPosition;
                _isMoving = true;
            }
            else
            {
                // Dacă se lovește de marginea hărții sau dă de jucător, alege altă direcție
                PickRandomDirection();
            }
        }
        else
        {
            float step = _speed * delta;
            Vector2 vectorToTarget = _targetPosition - Position;

            if (vectorToTarget.Length() <= step)
            {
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
    /// Suprascriem verificarea coliziunilor special pentru Ananas (Fly + Avoid Player)
    /// </summary>
    /// @param position Poziția în lume care trebuie verificată.
    /// @return True dacă ananasul poate zbura în celula respectivă, altfel false.
    protected override bool CanMoveTo(Vector2 position)
    {
        if (MapReference == null)
        {
            return false;
        }

        int gridX = (int)Math.Round(position.X / Grid.TILE_SIZE);
        int gridY = (int)Math.Round(position.Y / Grid.TILE_SIZE);

        // 1. Verificăm să nu iasă din marginile exterioare ale hărții
        if (gridX <= 0 || gridY <= 0 || gridX >= MapReference.Width - 1 || gridY >= MapReference.Height - 1)
        {
            return false;
        }

        // 2. Zboară peste obstacole (SĂRIM PESTE verificarea MapReference.IsSpaceOccupied)

        // 3. Nu calcă pe jucător
        if (MapReference.IsCharacterAt(gridX, gridY))
        {
            return false;
        }

        return true; // Poate zbura aici!
    }

    /// @brief Actualizează scala ananasului când zboară peste un perete de gheață.
    protected override void CheckIceStatus()
    {
        if (MapReference == null) return;

        // Aflăm pe ce căsuță din grilă zboară acum
        int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
        int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);

        Node2D currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

        // Dacă zboară peste un perete de gheață
        if (currentNode is IceWall)
        {
            // Îl facem mai mare (pare că vine spre cameră)
            this.Scale = new Vector2(3f, 3f);
            _sprite.ZIndex = 100;
        }
        else
        {
            // Revine la dimensiunea normală când zboară peste podeaua goală
            this.Scale = new Vector2(2.2f, 2.2f);
            _sprite.ZIndex = 0;
        }
    }
}
