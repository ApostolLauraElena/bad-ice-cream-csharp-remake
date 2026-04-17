using BICEngine.core;
using BICEngine.core.resources;
using System.Numerics;
using System;
using Raylib_cs;

namespace BICGame.src.characters.enemies;

/// <summary>
/// Enemy with 2 forms. Form 1 has a predefined pattern. Form 2 is fast and moves randomly.
/// Transforms into Form 2 when touching another Enemy2.
/// </summary>
public class Enemy2 : Enemy
{
    private enum Form
    {
        Form1,
        Form2
    }

    private Form _currentForm = Form.Form1;
    private float _speedForm1 = 70f; // Lent
    private float _speedForm2 = 180f; // Rapid

    // Variabile pentru Forma 1 (Pattern)
    private float _patternTimer = 0f;
    private float _timeToChangePattern = 2.0f;
    private int _directionIndex = 0;
    private readonly Vector2[] _pattern = { new Vector2(0, -1), new Vector2(0, 1) }; // Sus -> Jos

    // Variabile pentru Forma 2 (Random)
    private float _randomTimer = 0f;
    private float _timeToChangeRandom = 1.5f;
    private Random _rng = new Random();

    public Enemy2(Game game, Node2D player, Vector2 position = default)
        : base(game, player, position)
    {
        speed = _speedForm1;
        _direction = _pattern[_directionIndex];

        Texture2D tex = AssetManager.LoadTexture("hop.png");
        _animation.AddAnimation(0, tex, new(32, 32), 0, 0, 1, 0); 
        _animation.AddAnimation(1, tex, new(32, 32), 1, 0, 1, 0);
        _animation.Play(0);
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isGameOver) return;

        if (_currentForm == Form.Form1)
        {
            UpdateForm1(delta);
            CheckCollisionWithOtherEnemy2();
        }
        else
        {
            UpdateForm2(delta);
        }

        Position += _direction * speed * delta;
    }

    private void UpdateForm1(float delta)
    {
        _patternTimer += delta;
        if (_patternTimer >= _timeToChangePattern)
        {
            _patternTimer = 0f;
            _directionIndex = (_directionIndex + 1) % _pattern.Length;
            _direction = _pattern[_directionIndex];
        }
    }

    private void UpdateForm2(float delta)
    {
        _randomTimer += delta;
        if (_randomTimer >= _timeToChangeRandom)
        {
            _randomTimer = 0f;
            // directie random (sus, jos, stanga sau dreapta)
            int dir = _rng.Next(0, 4);
            _direction = dir switch
            {
                0 => new Vector2(0, -1),
                1 => new Vector2(0, 1),
                2 => new Vector2(-1, 0),
                _ => new Vector2(1, 0)
            };
        }
    }

    private void CheckCollisionWithOtherEnemy2()
    {
        if (Parent == null) return;

        // Căutăm prin toți copiii nodului părinte să vedem dacă ne lovim de un alt Enemy2
        for (int i = 0; i < Parent.GetChildCount(); i++)
        {
            Node child = Parent.GetChild(i);
            if (child is Enemy2 otherEnemy && otherEnemy != this && otherEnemy._currentForm == Form.Form1)
            {
                float distance = Vector2.Distance(this.GlobalPosition, otherEnemy.GlobalPosition);
                if (distance < 20f) // S-au atins
                {
                    TransformToForm2();
                    otherEnemy.TransformToForm2();
                }
            }
        }
    }

    private void TransformToForm2()
    {
        _currentForm = Form.Form2;
        speed = _speedForm2;
        _animation.Play(1); // Schimbă aspectul vizual
    }
}