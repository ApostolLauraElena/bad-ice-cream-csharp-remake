/******************************************************************************
 *
 *  File: Sprite2D.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: A class which displays an entire 2D texture or a part of it.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.render;
using Raylib_cs;
using System.Diagnostics;
using System.Numerics;

namespace BICEngine.core;


/// <summary>
/// A node that displays a 2D texture. 
/// The texture displayed can be a frame from a sprite sheet animation.
/// </summary>
public class Sprite2D : Node2D
{

    public enum OriginAnchorOption
    {
        TopLeft,
        TopMid,
        TopRight,
        MidLeft,
        Centered,
        MidRight,
        BottomLeft,
        BottomMid,
        BottomRight
    }

    /// <summary>
    /// Emitted when frame changes, contains 1 parameter, the new frame value
    /// </summary>
    public readonly Signal FrameChanged;
    /// <summary>
    /// Emitted when texture changes, doesn't have parameters
    /// </summary>
    public readonly Signal TextureChanged;


    private int _frame = 0;
    private bool _flipV = false;
    private bool _flipH = false;
    private bool _isSourceRectOutdated = false;
    private bool _isSourcePositionOutdated = false;
    private bool _isHVOutdated = false;

    private Texture2D? _texture;

    private Vector2 _frameSize = new();
    private Vector2 _origin = new();
    private Rectangle _source = new();
    private Rectangle _dest = new();


    /// <summary>
    /// Init Sprite2D
    /// </summary>
    public Sprite2D(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        FrameChanged = new(this);
        TextureChanged = new(this);
        Offset = Vector2.Zero;
        FrameSize = Vector2.One;
    }


    public OriginAnchorOption OriginAnchor { set; get; } = OriginAnchorOption.BottomMid;



    public bool FlipV {
        get => _flipV;
        set
        {
            if (value == _flipV)
                return;
            _flipV = value;
            _isSourceRectOutdated = true;
        }
    }
    public bool FlipH {
        get => _flipH;
        set
        {
            if (value == _flipH)
                return;
            _flipH = value;
            _isSourceRectOutdated = true;
        }
    }
    public int Frame {
        get => _frame;
        set
        {
            if (value == _frame) return;
            _frame = value;
            _isSourcePositionOutdated = true;
            FrameChanged.EmitSignal(_frame);
        }
    }


    public Vector2 FrameSize {
        get => _frameSize;
        set
        {
            Debug.Assert(value.X != 0 && value.Y != 0, "Error: Sprite2D.FrameSize can't have null values");
            _frameSize = value;
            _isSourceRectOutdated = true;
            _isHVOutdated = true;
        }
    }


    public int HFrames { get; private set; }
    public int VFrames { get; private set; }
    public Vector2 Offset { get; set; }

    public Texture2D? Texture {
        get => _texture;
        set
        {
            if (_texture == null && value == null)
                return;
            if (value is Texture2D val)
            {
                if (_texture is Texture2D texture)
                {
                    if (texture.Id == val.Id)
                        return;
                }
                if (FrameSize == Vector2.One)
                    FrameSize = new Vector2(val.Width, val.Height);
            }
            _texture = value;
            _isHVOutdated = true;
            _isSourceRectOutdated = true;
            TextureChanged.EmitSignal();
        }
    }

    public Rectangle Dest
    {
        get => _dest;
    }


    /// <summary>
    /// Called when CanvasItem has been requested to redraw
    /// </summary>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    protected override void Draw(Painter painter)
    {
        if (Texture is Texture2D texture)
        {
            if (_isHVOutdated)
                CalculateHAndVFrames(texture.Width, texture.Height);
            Debug.Assert(Frame >= 0 && Frame < HFrames * VFrames, "Error, Sprite2D.Frame out of bounds\n");
            if (_isSourceRectOutdated)
                UpdateSourceRect();
            else if (_isSourcePositionOutdated)
                UpdateSourcePosition();
            UpdateDestRectAndOrigin();
            painter.DrawTexturePro(texture, _source, _dest, _origin, GlobalRotation * 180 / MathF.PI, Tint);
        }
            
    }

    /// <summary>
    /// Calculates the size of a single frame.
    /// </summary>
    /// <param name="w">Width of the texture</param>
    /// <param name="h">Height of the texture</param>
    protected void CalculateHAndVFrames(int w, int h)
    {
        HFrames = (int)(w / FrameSize.X + 0.0001f);
        VFrames = (int)(h / FrameSize.Y + 0.0001f);
        _isHVOutdated = false;
    }

    /// <summary>
    /// Calculates position and size of source rect.
    /// </summary>
    private void UpdateSourceRect()
    {
        if (FlipH)
            _source.Width = -FrameSize.X;
        else
            _source.Width = FrameSize.X;
        if (FlipV)
            _source.Height = -FrameSize.Y;
        else
            _source.Height = FrameSize.Y;
        UpdateSourcePosition();
        _isSourceRectOutdated = false;
    }


    /// <summary>
    /// Calculates position of rect.
    /// </summary>
    private void UpdateSourcePosition()
    {
        _source.X = Frame % HFrames * FrameSize.X;
        _source.Y = Frame / HFrames * FrameSize.Y;
        _isSourcePositionOutdated = false;
    }

    /// <summary>
    /// Calculates position and size and origin of dest rect. 
    /// </summary>
    private void UpdateDestRectAndOrigin()
    {
        _dest.X = GlobalPosition.X;
        _dest.Y = GlobalPosition.Y;
        _dest.Width = FrameSize.X * GlobalScale.X;
        _dest.Height = FrameSize.Y * GlobalScale.Y;

        Vector2 FinalOffset = Offset * GlobalScale / Scale;


        switch(OriginAnchor)
        {
            case OriginAnchorOption.TopLeft:
                _origin.X = FinalOffset.X;
                _origin.Y = FinalOffset.Y;
                break;
            case OriginAnchorOption.TopMid:
                _origin.X = _dest.Width / 2 + FinalOffset.X;
                _origin.Y = FinalOffset.Y;
                break;
            case OriginAnchorOption.TopRight:
                _origin.X = _dest.Width + FinalOffset.X;
                _origin.Y = FinalOffset.Y;
                break;
            case OriginAnchorOption.MidLeft:
                _origin.X = FinalOffset.X;
                _origin.Y = _dest.Height / 2 + FinalOffset.Y;
                break;
            case OriginAnchorOption.Centered:
                _origin.X = _dest.Width / 2 + FinalOffset.X;
                _origin.Y = _dest.Height / 2 + FinalOffset.Y;
                break;
            case OriginAnchorOption.MidRight:
                _origin.X = _dest.Width + FinalOffset.X;
                _origin.Y = _dest.Height / 2 + FinalOffset.Y;
                break;
            case OriginAnchorOption.BottomLeft:
                _origin.X = FinalOffset.X;
                _origin.Y = _dest.Height + FinalOffset.Y;
                break;
            case OriginAnchorOption.BottomMid:
                _origin.X = _dest.Width / 2 + FinalOffset.X;
                _origin.Y = _dest.Height + FinalOffset.Y;
                break;
            case OriginAnchorOption.BottomRight:
                _origin.X = _dest.Width + FinalOffset.X;
                _origin.Y = _dest.Height + FinalOffset.Y;
                break;
        }
    }
}
