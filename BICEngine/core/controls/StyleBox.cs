/******************************************************************************
 *
 *  File: Stylebox.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Classes for changing UI appearence.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

// !!NOTE!! because of limited time, these classes don't actually change UI appearence


using Raylib_cs;

namespace BICEngine.core.controls;


/// <summary>
/// StyleBox is an abstract base class for drawing stylized boxes for UI elements.
/// </summary>
public abstract class StyleBox
{
    public float ContentMarginBottom { get; set; } = -1.0f;
    public float ContentMarginLeft { get; set; } = -1.0f;
    public float ContentMarginRight { get; set; } = -1.0f;
    public float ContentMarginTop { get; set; } = -1.0f;


    //void _draw(to_canvas_item: RID, rect: Rect2) virtual required const
    //Rect2 _get_draw_rect(rect: Rect2) virtual const
    //Vector2 _get_minimum_size() virtual const
    //bool _test_mask(point: Vector2, rect: Rect2) virtual const
    //void draw(canvas_item: RID, rect: Rect2) const
    //float get_content_margin(margin: Side) const
    //CanvasItem get_current_item_drawn() const
    //float get_margin(margin: Side) const
    //Vector2 get_minimum_size() const
    //Vector2 get_offset() const
    //void set_content_margin(margin: Side, offset: float)
    //void set_content_margin_all(offset: float)
    //bool test_mask(point: Vector2, rect: Rect2) const
}


/// <summary>
/// An empty StyleBox that can be used to display nothing instead of the default style 
/// (e.g. it can "disable" focus styles).
/// </summary>
public class StyleBoxEmpty : StyleBox
{

}

/// <summary>
/// A StyleBox that displays a single line of a given color and thickness.
/// </summary>
public class StyleBoxLine : StyleBox
{
    public Color Color { get; set; } = new(0.0f, 0.0f, 0.0f, 1.0f);
    public float GrowBegin { get; set; } = 1.0f;
    public float GrowEnd { get; set; } = 1.0f;
    public int Thickness { get; set; } = 1;
    public bool Vertical { get; set; } = false;
}


/// <summary>
/// A texture-based nine-patch StyleBox. 
/// This stylebox performs a 3×3 scaling of a texture, where only the center cell is fully stretched. 
/// This makes it possible to design bordered styles regardless of the stylebox's size.
/// </summary>
public class StyleBoxTexture : StyleBox
{
    // enum AxisStretchMode :

    // AxisStretchMode AXIS_STRETCH_MODE_STRETCH = 0
    // Stretch the stylebox's texture. This results in visible distortion unless the texture size matches the stylebox's size perfectly.

    // AxisStretchMode AXIS_STRETCH_MODE_TILE = 1
    // Repeats the stylebox's texture to match the stylebox's size according to the nine-patch system.

    // AxisStretchMode AXIS_STRETCH_MODE_TILE_FIT = 2
    // Repeats the stylebox's texture to match the stylebox's size according to the nine-patch system.Unlike AXIS_STRETCH_MODE_TILE, the texture may be slightly stretched to make the nine - patch texture tile seamlessly.
    // AxisStretchMode axis_stretch_horizontal = 0
    // AxisStretchMode axis_stretch_vertical = 0
    public bool DrawCenter { get; set; } = true;
    public float ExpandMarginBottom { get; set; } = 0.0f;
    public float ExpandMarginLeft { get; set; } = 0.0f;
    public float ExpandMarginRight { get; set; } = 0.0f;
    public float ExpandMarginTop { get; set; } = 0.0f;
    public Color ModulateColor { get; set; } = new(1.0f, 1.0f, 1.0f, 1.0f);
    public Rectangle RegionRect { get; set; } = new(0.0f, 0.0f, 0.0f, 0.0f);
    public Texture2D Texture { get; set; }
    public float TextureMarginBottom { get; set; } = 0.0f;
    public float TextureMarginLeft { get; set; } = 0.0f;
    public float TextureMarginRight { get; set; } = 0.0f;
    public float TextureMarginTop { get; set; } = 0.0f;


    //float get_expand_margin(margin: Side) const
    //float get_texture_margin(margin: Side) const
    //void set_expand_margin(margin: Side, size: float)
    //void set_expand_margin_all(size: float)
    //void set_texture_margin(margin: Side, size: float)
    //void set_texture_margin_all(size: float)
}


/// <summary>
/// A customizable StyleBox that doesn't use a texture.
/// By configuring various properties of this style box, you can achieve many common looks without the need of a texture. 
/// This includes optionally rounded borders, antialiasing, shadows, and skew.
/// </summary>
//public class StyleBoxFlat : StyleBox
//{

//}