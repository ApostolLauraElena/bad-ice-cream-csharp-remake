/******************************************************************************
 *
 *  File: Label.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Used to draw text on screen.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.render;
using Raylib_cs;
using System.Numerics;

namespace BICEngine.core.controls;


/// <summary>
/// Class for drawing text on screen
/// </summary>
public class Label : Control
{

    private String _text = "";
    private Vector2 _textOffset = new(0, 0);
    private AlignmentOption _textAlignment = AlignmentOption.TopLeft;

    public Label(Game game) : base(game)
    {

    }

    public String Text
    {
        get => _text;
        set
        {
            _text = value;
            TextSize = Raylib.MeasureTextEx(Theme.Font, _text, Theme.FontSize, Theme.LineSpacing);
            OnTextAligmentOptionChanged();
        }
    }

    public Vector2 TextSize { get; private set; }

    public AlignmentOption TextAlignment {
        get => _textAlignment;
        set
        {
            if (_textAlignment == value)
                return;
            _textAlignment = value;
            OnTextAligmentOptionChanged();
        }
    }

    // for testing only
    //public override void Update(float delta)
    //{
    //    base.Update(delta);
    //    TextAlignment = (AlignmentOption)((int)Raylib.GetTime() % 9);
    //}

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        OnTextAligmentOptionChanged();
    }


    protected override void Draw(Painter painter)
    {
        base.Draw(painter);
        int textPositionX = (int)(GlobalPosition.X + _textOffset.X);
        int textPositionY = (int)(GlobalPosition.Y + _textOffset.Y);
        painter.DrawTextEx(Theme.Font, _text, new(textPositionX, textPositionY), (int)Theme.FontSize, (int)Theme.LineSpacing, Tint);
    }


    /// <summary>
    /// Called when the TextSize, Label Size or TextAlignment have changed
    /// </summary>
    private void OnTextAligmentOptionChanged()
    {
        _textOffset = Alignment.AlignRectInsideRect(Size, TextSize, _textAlignment);
    }
}
