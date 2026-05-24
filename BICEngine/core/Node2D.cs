/******************************************************************************
 *
 *  File: Node2D.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Basic Node for drawing on screen, it has coordinates and scale.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.render;
using Raylib_cs;
using System.Numerics;

namespace BICEngine.core;

/// <summary>
/// Basic Node for drawing on screen, it has coordinates and scale
/// </summary>
public class Node2D : CanvasItem
{

    private bool _isLocalTransformChanged = false;

    private Vector2 _position;
    private float _rotation;
    private Vector2 _scale;
    private int _ySortValue;
    private Vector2 _globalScale;

    private Matrix3x2 _localTransform;
    private Matrix3x2 _globalTransform;


    /// <summary>
    /// Init Node2D
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="position">Relative position</param>
    /// <param name="scale">Relative scale, if it's set to null, it will assign the default value Vector2.One</param>
    public Node2D(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game)
    {
        Position = position;
        Scale = scale ?? Vector2.One;
        Rotation = rotation;
        UpdateGlobalProperties();
        InheritYSortValue = false;
    }

    /// <summary>
    /// Position is the relative position in the SceneTree
    /// </summary>
    public Vector2 Position {
        get => _position;
        set
        {
            _position = value;
            _isLocalTransformChanged = true;
        }
    }

    /// <summary>
    /// Scale is the relative scale in the sceneTree
    /// </summary>
    public Vector2 Scale {
        get => _scale;
        set
        {
            _scale = value;
            _isLocalTransformChanged = true;
        }
    }

    /// <summary>
    /// Rotation is relative rotation in the sceneTree
    /// </summary>
    public float Rotation {
        get => _rotation;
        set
        {
            _rotation = value;
            _isLocalTransformChanged = true;
        }
    }

    /// <summary>
    /// GlobalPosition is the actual position of the node on screen.
    /// It works by adding the GlobalPosition of it's parent with the relative position of this node.
    /// </summary>
    public Vector2 GlobalPosition { get; private set; }

    /// <summary>
    /// GlobalScale is the actual scale of the node.
    /// </summary>
    public Vector2 GlobalScale
    {
        get => _globalScale;
        private set
        {
            _globalScale = value;
            OnGlobalScaleChanged();
        }
    }

    /// <summary>
    /// GlobalRotation is the actual rotation of the node.
    /// </summary>
    public float GlobalRotation { get; private set; }


    public bool InheritYSortValue { get; set; }


    /// <summary>
    /// The nodes with higher YSortValue are being drawn later
    /// Only applies to the nodes with a particular ZIndexValue
    /// </summary>
    public override int GetYSortValue()
    {
        if (InheritYSortValue && Parent is Node2D p)
            _ySortValue = p._ySortValue;
        else
            _ySortValue = Math.Clamp((int)GlobalPosition.Y, 0, Game.Root.MaxYSortValue);

        return _ySortValue;
    }


    /// <summary>
    /// Updates the node, refreshes its global transformation properties, and propagates the update to all children.
    /// </summary>
    /// <inheritdoc/>
    public override void UpdateTree(float delta)
    {
        if (CanProcess())
        {
            Update(delta);
            UpdateGlobalProperties();
        }
        for (int i = 0; i < _children.Count; ++i)
            _children[i].UpdateTree(delta);
    }

    /// <summary>
    /// Invokes Draw if 
    /// </summary>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    internal override void InvokeDraw(Painter painter)
    {
        if (VisibleValue)
        {
            painter.InitParams(ZIndex, GetYSortValue());
            Draw(painter);
        }
    }

    protected virtual void OnGlobalScaleChanged()
    {

    }

    /// <summary>
    /// Draws origin on screen
    /// </summary>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    protected void DrawOrigin(Painter painter)
    {
        int lSize = 2;
        int lLength = 10;
        painter.DrawRectangle((int)GlobalPosition.X - lSize, (int)GlobalPosition.Y - lLength, lSize * 2, lLength * 2, Color.Red);
        painter.DrawRectangle((int)GlobalPosition.X - lLength, (int)GlobalPosition.Y - lSize, lLength * 2, lSize * 2, Color.Red);
        painter.DrawCircle((int)GlobalPosition.X, (int)GlobalPosition.Y, 6, Color.Black);
    }

    /// <summary>
    /// Update node's global transformation properties
    /// </summary>
    private void UpdateGlobalProperties()
    {
        if (_isLocalTransformChanged)
        {
            _localTransform = Matrix3x2.CreateScale(_scale) * Matrix3x2.CreateRotation(_rotation) * Matrix3x2.CreateTranslation(_position);
            _isLocalTransformChanged = false;
        }
        if (Parent is Node2D p)
            _globalTransform = _localTransform * p._globalTransform;
        else
            _globalTransform = _localTransform;

        GlobalRotation = MathF.Atan2(_globalTransform.M12, _globalTransform.M11);
        GlobalPosition = _globalTransform.Translation;
        GlobalScale = new Vector2(MathF.Sqrt(_globalTransform.M11 * _globalTransform.M11 + _globalTransform.M12 * _globalTransform.M12), 
                                    MathF.Sqrt(_globalTransform.M21 * _globalTransform.M21 + _globalTransform.M22 * _globalTransform.M22));
    }
}
