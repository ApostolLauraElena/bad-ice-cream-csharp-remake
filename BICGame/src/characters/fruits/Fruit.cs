using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits
{
    /// @brief Clasa de bază pentru toate fructele colectabile din joc.
    public abstract class Fruit : Node2D
    {
        protected Node2D? _playerRef;
        protected float _hitboxRadius = 25f;
        public int ScoreValue { get; protected set; } = 10;
        protected bool _isCollected = false;
        protected Sprite2D _sprite;
        public readonly Signal FruitCollected;
        protected bool _isFrozen = false;

        public Grid MapReference { get; set; }

        /// @brief Inițializează un fruct cu textura, poziția și referința către jucător.
        /// @param game Instanța jocului.
        /// @param playerRef Referința către jucătorul care poate colecta fructul.
        /// @param texture Calea relativă către textura fructului.
        /// @param position Poziția inițială în lume.
        public Fruit(Game game, Node2D? playerRef, string texture, Vector2 position = default) : base(game, position)
        {
            _playerRef = playerRef;
            this.Scale = new Vector2(2f, 2f);
            _sprite = new Sprite2D(game);
            _sprite.Texture = AssetManager.LoadTexture(texture);
            this.InheritYSortValue = true;
            AddChild(_sprite);

            this.InheritYSortValue = false;
            FruitCollected = new Signal(this);
        }

        /// @brief Actualizează starea fructului și verifică înghețarea sau colectarea.
        /// @param delta Timpul scurs de la ultimul frame.
        public override void Update(float delta)
        {
            base.Update(delta);
            if (_isCollected) return;
            CheckIceStatus();
            CheckCollisionWithPlayer();
        }

        public Vector2 GetPositionOnGrid(int tileSize)
        {
            if (tileSize == 0)
                return Vector2.Zero;
            return new Vector2(GlobalPosition.X / tileSize, GlobalPosition.Y / tileSize);
        }

        /// @brief Verifică dacă fructul se află pe un perete de gheață și îi actualizează starea.
        protected virtual void CheckIceStatus()
        {
            if (MapReference == null) return;

            int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
            int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);
            Node2D currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

            // Dacă stăm pe un IceWall
            if (currentNode is IceWall)
            {
                if (!_isFrozen)
                {
                    // Centram fructul pentru a arăta bine pe grilă
                    Position = new Vector2(currentGridX * Grid.TILE_SIZE, currentGridY * Grid.TILE_SIZE - 1);
                    _isFrozen = true;
                    Console.WriteLine($"{this.GetType().Name} a fost prins in gheata!");
                }
            }
            else // Dacă nu este IceWall
            {
                if (_isFrozen)
                {
                    _isFrozen = false;
                    Console.WriteLine($"{this.GetType().Name} s-a dezghetat!");
                }
            }
        }

        /// @brief Verifică dacă jucătorul este suficient de aproape pentru a colecta fructul.
        private void CheckCollisionWithPlayer()
        {
            if (Node.IsValid(ref  _playerRef))
            {
                float distance = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition);
                if(distance < _hitboxRadius)
                {
                    Console.WriteLine($"Ai colectat {this.GetType().Name} + {ScoreValue} puncte.");
                    _isCollected=true;
                    FruitCollected.EmitSignal(ScoreValue);
                    this.QueueFree();
                }
            }
        }

        /// @brief Verifică dacă fructul se poate deplasa la poziția cerută.
        /// @param position Poziția în lume care trebuie verificată.
        /// @return True dacă poziția este validă și liberă, altfel false.
        protected virtual bool CanMoveTo(Vector2 position)
        {
            if(MapReference == null)
            {
                return false;
            }

            int gridX = (int)Math.Round(position.X / Grid.TILE_SIZE);
            int gridY = (int)Math.Round(position.Y / Grid.TILE_SIZE);

            if(gridX <= 0 || gridY <= 0 || gridX >= MapReference.Width - 1 || gridY >= MapReference.Height - 1)
            {
                return false;
            }

            if (MapReference.IsSpaceOccupied(gridX, gridY)) 
            {
                return false;
            }
            return true;
        }
    }
}
