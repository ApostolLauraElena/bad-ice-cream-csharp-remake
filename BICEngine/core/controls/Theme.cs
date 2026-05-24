/******************************************************************************
 *
 *  File: Theme.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Stores data which specifies how to draw UI elements.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

// !!NOTE!! because of limited time, only a few elements of Theme change UI appearence

using Raylib_cs;

namespace BICEngine.core.controls;

/// <summary>
/// A resource used for styling/skinning Controls (UI).
/// </summary>
public class Theme
{
    // Colors
    public Color FontColor { get; set; }
    public Color FontDisabledColor { get; set; }
    public Color FontFocusColor { get; set; }
    public Color FontHoverColor { get; set; }
    public Color FontHoverPressedColor { get; set; }
    public Color FontOutlineColor { get; set; }
    public Color FontPressedColor { get; set; }
    public Color FontShadowColor { get; set; }
    public Color IconDisabledColor { get; set; }
    public Color IconFocusColor { get; set; }
    public Color IconHoverColor { get; set; }
    public Color IconHoverPressedColor { get; set; }
    public Color IconNormalColor { get; set; }
    public Color IconPressedColor { get; set; }

    // Constants
    public float HSeparation { get; set; }
    public float IconMaxWidth { get; set; }
    public float LineSpacing { get; set; }
    public float OutlineSize { get; set; }
    public float ShadowOffsetX { get; set; }
    public float SHadowOffsetY { get; set; }
    public float ShadowOutlineSize { get; set; }

    // Fonts
    public Font Font { get; set; }
    public float FontSize { get; set; }
    
    // StyleBoxes
    public StyleBox? Disabled { get; set; }
    public StyleBox? Focus { get; set; }
    public StyleBox? Hover { get; set; }
    public StyleBox? Normal { get; set; }
    public StyleBox? Pressed { get; set; }

    public static Theme CreateDefaultTheme()
    {
        return new Theme
        {
            FontColor = new Color(220, 245, 255, 255),
            FontDisabledColor = new Color(100, 120, 140, 255),
            FontFocusColor = new Color(0, 225, 255, 255),
            FontHoverColor = new Color(255, 255, 255, 255),
            FontHoverPressedColor = new Color(180, 230, 255, 255),
            FontOutlineColor = new Color(15, 20, 40, 255),
            FontPressedColor = new Color(0, 180, 220, 255),
            FontShadowColor = new Color(10, 15, 30, 150),

            IconNormalColor = new Color(200, 240, 255, 255),
            IconHoverColor = new Color(255, 255, 255, 255),
            IconPressedColor = new Color(150, 220, 255, 255),
            IconDisabledColor = new Color(80, 100, 110, 255),
            IconFocusColor = new Color(0, 255, 255, 255),
            IconHoverPressedColor = new Color(200, 255, 255, 255),

            HSeparation = 8.0f,
            IconMaxWidth = 32.0f,
            LineSpacing = 4.0f,
            OutlineSize = 1.0f,
            ShadowOffsetX = 2.0f,
            SHadowOffsetY = 2.0f,
            ShadowOutlineSize = 1.0f,

            Font = Raylib.GetFontDefault(),
            FontSize = 16.0f
        };
    }
}


