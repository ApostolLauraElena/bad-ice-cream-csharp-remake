/******************************************************************************
 *
 *  File: Button.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Button which can display text and an icon (texture).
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
/// Button is the standard themed button. 
/// It can contain text and an icon, and it will display them according to the current Theme.
/// </summary>
public class Button : BaseButton
{

    private AlignmentOption _iconAlignment = AlignmentOption.TopLeft;
    private Color _defaultTint = Color.White;
    private Color _hoverTint = new Color(0.8f, 0.8f, 0.8f);
    private Color _pressedTint = new Color(0.6f, 0.6f, 0.6f);
    private Color _disabledTint = new Color(0.2f, 0.2f, 0.2f);
    private Color _defaultBackground = new(76, 104, 164, 235);
    private Color _hoverBackground = new(104, 139, 210, 245);
    private Color _pressedBackground = new(50, 74, 126, 245);
    private Color _disabledBackground = new(42, 54, 76, 210);

    public Button(Game game) : base(game)
    {
        Icon = new TextureRect(game);
        Label = new Label(game);

        Icon.OriginAnchor = TextureRect.OriginAnchorOption.TopLeft;
        Icon.Scale = new(2.5f, 2.5f);
        IconAlignment = AlignmentOption.Centered;

        Label.TextAlignment = AlignmentOption.Centered;
        Label.IsSizeShowing = false;

        AddChild(Icon);
        AddChild(Label);
    }


    public Label Label { get; private set; }
    public TextureRect Icon { get; private set; }

    // Icon behavior
    public AlignmentOption IconAlignment
    {
        get => _iconAlignment;
        set
        {
            if (_iconAlignment == value)
                return;
            _iconAlignment = value;
            OnIconAligmentOptionChanged();
        }
    }
    //public bool IsIconExpanded {get; set;} = false;


    public override void OnZIndexChanged()
    {
        base.OnZIndexChanged();
        if (Icon != null)
        {
            Icon.ZIndex = ZIndex;
            Label.ZIndex = ZIndex;
        }

    }


    public override void Update(float delta)
    {
        base.Update(delta);
        HandleSizeAndAligment();
        HandleVisualAppearence();
    }


    protected override void Draw(Painter painter)
    {
        base.Draw(painter);
    }


    private void HandleSizeAndAligment()
    {
        Size = Vector2.Max(Vector2.Max(Size, Label.Size), Icon.Dest.Size);
        Label.Size = Size;
        // TODO: allign only when dest.size or size changes
        Icon.Offset = -Alignment.AlignRectInsideRect(Size, Icon.Dest.Size, _iconAlignment);
        Icon.IsSizeShowing = IsSizeShowing;
    }

    
    private void HandleVisualAppearence()
    {
        switch(State)
        {
            case ButtonStateOption.Normal:
                Tint = _defaultTint;
                BackgroundColor = _defaultBackground;
                break;

            case ButtonStateOption.Hover:
                Tint = _hoverTint;
                BackgroundColor = _hoverBackground;
                break;

            case ButtonStateOption.Press:
                Tint = _pressedTint;
                BackgroundColor = _pressedBackground;
                break;

            case ButtonStateOption.Disabled:
                Tint = _disabledTint;
                BackgroundColor = _disabledBackground;
                break;
        }
        Icon.Tint = Tint;
        Label.Tint = Tint;
    }


    private void OnIconAligmentOptionChanged()
    {
        Icon.Offset = -Alignment.AlignRectInsideRect(Size, Icon.Dest.Size, _iconAlignment);
    }

}


// Not implemented:
// Text behavior having more options
// flat button option
