using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using System;

namespace BICGame.src.characters.fruits
{
    public abstract class Fruit : Node2D
    {
        protected Node2D? _playerRef;
        protected float _hitboxRadius = 25f;
        public int ScoreValue { get; protected set; } = 10;
        protected bool _isCollected = false;
        protected Sprite2D _sprite;

        public Fruit(Game game, Node2D? playerRef, string texture, Vector2 position = default) : base(game, position)
        {
            _playerRef = playerRef;
            this.Scale = new Vector2(3f, 3f);
            _sprite = new Sprite2D(game);
            _sprite.Texture = AssetManager.LoadTexture(texture);
            AddChild(_sprite);
        }

        public override void Update(float delta)
        {
            base.Update(delta);
            if (_isCollected) return;
            CheckCollisionWithPlayer();
        }

        private void CheckCollisionWithPlayer()
        {
            if (Node.IsValid(ref  _playerRef))
            {
                float distance = Vector2.Distance(this.GlobalPosition, _playerRef!.GlobalPosition);
                if(distance < _hitboxRadius)
                {
                    Console.WriteLine($"[Scor] Ai colectat {this.GetType().Name}! + {ScoreValue} puncte.");
                    _isCollected=true;
                    this.QueueFree();
                }
            }
        }

        protected virtual bool CanMoveTo(Vector2 position)
        {
            return true;
        }
    }
}
