/******************************************************************************
 *
 *  File: Fruit.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Defines the shared behavior for collectible fruit objects.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.resources;
using BICGame.src.map;
using BICGame.src.map.obstacles;
using System;
using System.Numerics;

namespace BICGame.src.characters.fruits
{
    /// <summary>
    /// Base class for every collectible fruit in the game.
    /// </summary>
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

        /// <summary>
        /// Initializes a fruit with its texture, position, and player reference.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="playerRef">Reference to the player that can collect the fruit.</param>
        /// <param name="texture">Relative path to the fruit texture.</param>
        /// <param name="position">Initial world position.</param>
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

        /// <summary>
        /// Updates fruit state and checks whether it is frozen or collected.
        /// </summary>
        /// <param name="delta">Elapsed time since the previous frame.</param>
        public override void Update(float delta)
        {
            base.Update(delta);
            if (_isCollected) return;
            CheckIceStatus();
            CheckCollisionWithPlayer();
        }

        /// <summary>
        /// Returns the fruit position in grid coordinates.
        /// </summary>
        /// <param name="tileSize">Size of one grid tile in pixels.</param>
        /// <returns>The fruit grid position, or zero when the tile size is invalid.</returns>
        public Vector2 GetPositionOnGrid(int tileSize)
        {
            if (tileSize == 0)
                return Vector2.Zero;
            return new Vector2(GlobalPosition.X / tileSize, GlobalPosition.Y / tileSize);
        }

        /// <summary>
        /// Checks whether the fruit is on an ice wall and updates the frozen state.
        /// </summary>
        protected virtual void CheckIceStatus()
        {
            if (MapReference == null) return;

            int currentGridX = (int)Math.Round(Position.X / Grid.TILE_SIZE);
            int currentGridY = (int)Math.Round(Position.Y / Grid.TILE_SIZE);
            Node2D currentNode = MapReference.GetLayer2Node(currentGridX, currentGridY);

            if (currentNode is IceWall)
            {
                if (!_isFrozen)
                {
                    Position = new Vector2(currentGridX * Grid.TILE_SIZE, currentGridY * Grid.TILE_SIZE - 1);
                    _isFrozen = true;
                    Console.WriteLine($"{this.GetType().Name} a fost prins in gheata!");
                }
            }
            else
            {
                if (_isFrozen)
                {
                    _isFrozen = false;
                    Console.WriteLine($"{this.GetType().Name} s-a dezghetat!");
                }
            }
        }

        /// <summary>
        /// Checks whether the player is close enough to collect the fruit.
        /// </summary>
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

        /// <summary>
        /// Checks whether the fruit can move to the requested position.
        /// </summary>
        /// <param name="position">World position that should be checked.</param>
        /// <returns>True when the position is valid and free; otherwise, false.</returns>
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
