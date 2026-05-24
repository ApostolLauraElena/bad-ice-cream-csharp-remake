/******************************************************************************
 *
 *  File: Control.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Base class for all GUI controls.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.render;
using BICEngine.core.systems;
using Raylib_cs;
using System.Numerics;

namespace BICEngine.core.controls;


// TODO: finish Control class



/// <summary>
/// Base class for all GUI controls. Adapts its position and size based on its parent control.
/// </summary>
public class Control : CanvasItem
{

    public enum MouseFilterOption
    {
        Stop,
        Pass,
        Ignore
    }

    private Theme _defaultTheme = Theme.CreateDefaultTheme();
    private Theme _theme;
    private Vector2 _minS = Vector2.Zero;
    private Vector2 _customMinSize = Vector2.Zero;

    // Transform
    private bool _isLocalTransformChanged = false;
    private Vector2 _size;
    private Vector2 _position;
    private float _rotation;
    private Vector2 _scale;

    private Matrix3x2 _localTransform;
    private Matrix3x2 _globalTransform;

    public Control(Game game) : base(game)
    {
        _theme = _defaultTheme;
        Scale = Vector2.One;
        ZIndex = 100;
        UpdateGlobalProperties();
    }


    public Theme Theme
    {
        get => _theme;
        set
        {
            if (value == null)
                _theme = _defaultTheme;
            else
                _theme = value;
        }
    }


    // Layout
    public Vector2 CustomMinimumSize
    {
        get => _customMinSize;
        set
        {
            _customMinSize = value;
            EnsureMinSize();
        }
    }


    public Vector2 Size
    {
        get => _size;
        set
        {
            _size = value;
            EnsureMinSize();
            OnSizeChanged();
        }
    }

    public bool IsSizeShowing { get; set; } = true;
    public Color BackgroundColor { get; set; } = new Color(0.3f, 0.5f, 1.0f, 0.5f);

    // Mouse
    public MouseFilterOption MouseFilter { set; get; } = MouseFilterOption.Stop;





    /// <summary>
    /// Position is the relative position in the SceneTree
    /// </summary>
    public Vector2 Position
    {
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
    public Vector2 Scale
    {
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
    public float Rotation
    {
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
    public Vector2 GlobalScale { get; private set; }

    /// <summary>
    /// GlobalRotation is the actual rotation of the node.
    /// </summary>
    public float GlobalRotation { get; private set; }

    
    private Vector2 _minSize {
        get => _minS; 
        set 
        {
            _minS = value;
            EnsureMinSize();
        } 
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

    public bool IsMouseOverControl()
    {
        Vector2 mousePos = Raylib.GetMousePosition();

        bool isInsideXAxis = (mousePos.X >= GlobalPosition.X && mousePos.X <= GlobalPosition.X + Size.X);
        bool isInsideYAxis = (mousePos.Y >= GlobalPosition.Y && mousePos.Y <= GlobalPosition.Y + Size.Y);

        return isInsideXAxis && isInsideYAxis;
    }

    internal virtual bool GUIInput(InputEvent iEvent)
    {
        return false;
    }

    protected virtual void OnSizeChanged()
    {

    }

    protected void DrawOrigin(Painter painter)
    {
        int lSize = 2;
        int lLength = 10;
        painter.DrawRectangle((int)GlobalPosition.X - lSize, (int)GlobalPosition.Y - lLength, lSize * 2, lLength * 2, Color.Red);
        painter.DrawRectangle((int)GlobalPosition.X - lLength, (int)GlobalPosition.Y - lSize, lLength * 2, lSize * 2, Color.Red);
        painter.DrawCircle((int)GlobalPosition.X, (int)GlobalPosition.Y, 6, Color.Black);
    }

    protected override void Draw(Painter painter)
    {
        base.Draw(painter);
        if (IsSizeShowing)
            painter.DrawRectangle((int)GlobalPosition.X, (int)GlobalPosition.Y, (int)Size.X, (int)Size.Y, BackgroundColor);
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
        if (Parent is Control p)
            _globalTransform = _localTransform * p._globalTransform;
        else
            _globalTransform = _localTransform;

        GlobalRotation = MathF.Atan2(_globalTransform.M12, _globalTransform.M11);
        GlobalPosition = _globalTransform.Translation;
        GlobalScale = new Vector2(MathF.Sqrt(_globalTransform.M11 * _globalTransform.M11 + _globalTransform.M12 * _globalTransform.M12),
                                  MathF.Sqrt(_globalTransform.M21 * _globalTransform.M21 + _globalTransform.M22 * _globalTransform.M22));
    }

    private void EnsureMinSize()
    {
        _size = Vector2.Max(Vector2.Max(_size, _minS), _customMinSize);
    }
}


// Not Implemented:

// Layout

// public bool ClipContents { get; set; }
// Layout Mode: Anchors/Position
// Anchors Preset: Custom/Full Rect/Top Left ... 
// public float AnchorLeft { get; set; }
// public float AnchorRight { get; set; }
// public float AnchorBottom { get; set; }
// public float AnchorTop { get; set; }

// Focus

// NodePath focus_neighbor_bottom NodePath("")
// NodePath focus_neighbor_left NodePath("")
// NodePath focus_neighbor_right NodePath("")
// NodePath focus_neighbor_top NodePath("")
// NodePath focus_next NodePath("")
// NodePath focus_previous NodePath("")
// public FocusBehaviorRecursive focus_behavior_recursive { get; set; }
// public FocusMode focus_mode { get; set; }


// Container sizing

// horizontal : fill, shrink left, center, right, expand
// veritcal : same as above

// Mouse

// BehaviorRecursiveOption BehaviorRecursive
// bool ForcePassScrollEvents
// DefaultCursorShapeOption DefaultCursorShape
