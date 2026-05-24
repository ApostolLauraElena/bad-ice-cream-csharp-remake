/******************************************************************************
 *
 *  File: DrawCommand.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Stores drawing data.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Raylib_cs;
using System.Numerics;
using System.Runtime.InteropServices;

namespace BICEngine.core.render;


/// <summary>
/// Used by Viewport2D to store drawing data
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public struct DrawCommand()
{
    // Used by all commands
    [FieldOffset(0)] public int Type;
    [FieldOffset(4)] public int ZIndex;
    [FieldOffset(8)] public int YSortValue;
    [FieldOffset(28)] public Color Tint; // 4 bytes

    // used by most commands
    [FieldOffset(12)] public int X;
    [FieldOffset(16)] public int Y;

    // Used by DrawRectangle
    [FieldOffset(20)] public int Width;
    [FieldOffset(24)] public int Height;

    // Used by DrawText, DrawTextEx
    [FieldOffset(32)] public string Text = "";
    [FieldOffset(40)] public int FontSize;
    [FieldOffset(44)] public int LineSpacing;
    [FieldOffset(48)] public Font Font; // probably more than 60 bytes

    // Used by DrawTexture, DrawTexturePro
    [FieldOffset(40)] public Texture2D Texture; // 20 bytes
    
    // Used by DrawCircle
    [FieldOffset(40)] public float Radius;

    // Used by DrawLine
    [FieldOffset(40)] public int X2;
    [FieldOffset(44)] public int Y2;

    

    // Used by DrawTexturePro
    [FieldOffset(12)] public Rectangle Source;
    [FieldOffset(60)] public Rectangle Dest;
    [FieldOffset(76)] public Vector2 Origin; // Around the Origin takes place the rotation
    [FieldOffset(84)] public float Rotation;


    /// <summary>
    /// Store values to use for Raylib.DrawTexture, Type 0
    /// </summary>
    internal DrawCommand InitTextureDrawing(Texture2D texture, int x, int y, Color tint, int zIndex, int ySortValue)
    {
        Texture = texture;
        X = x;
        Y = y;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Tint = tint;
        Type = 0;
        return this;
    }


    /// <summary>
    /// Store values to use for Raylib.DrawCircle, Type 1
    /// </summary>
    /// <param name="x">Center of the circle</param>
    /// <param name="y">Center of the circle</param>
    internal DrawCommand InitCircleDrawing(int x, int y, float radius, Color tint, int zIndex, int ySortValue)
    {
        X = x;
        Y = y;
        Radius = radius;
        Tint = tint;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Type = 1;
        return this;
    }

    /// <summary>
    /// Store values to use for Raylib.DrawRectangle, Type 2
    /// </summary>
    internal DrawCommand InitRectangleDrawing(int x, int y, int width, int height, Color tint, int zIndex, int ySortValue)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Tint = tint;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Type = 2;
        return this;
    }

    /// <summary>
    /// Store values to use for Raylib.DrawLine, Type 3
    /// </summary>
    internal DrawCommand InitLineDrawing(int x, int y, int x2, int y2, Color tint, int zIndex, int ySortValue)
    {
        X = x;
        Y = y;
        X2 = x2;
        Y2 = y2;
        Tint = tint;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Type = 3;
        return this;
    }

    /// <summary>
    /// Store values to use for Raylib.DrawText, Type 4
    /// </summary>
    internal DrawCommand InitTextDrawing(string text, int x, int y, int fontSize, Color tint, int zIndex, int ySortValue)
    {
        Text = text;
        X = x;
        Y = y;
        FontSize = fontSize;
        Tint = tint;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Type = 4;
        return this;
    }

    /// <summary>
    /// Store values to use for Raylib.DrawTexturePro, Type 5
    /// </summary>
    internal DrawCommand InitTextureProDrawing(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint, int zIndex, int ySortValue)
    {
        Texture = texture;
        Source = source;
        Dest = dest;
        Origin = origin;
        Rotation = rotation;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Tint = tint;
        Type = 5;
        return this;
    }

    /// <summary>
    /// Store values to use for Raylib.DrawText, Type 6
    /// </summary>
    internal DrawCommand InitTextExDrawing(Font font, string text, int x, int y, int fontSize, int lineSpacing, Color tint, int zIndex, int ySortValue)
    {
        Text = text;
        X = x;
        Y = y;
        FontSize = fontSize;
        Tint = tint;
        ZIndex = zIndex;
        YSortValue = ySortValue;
        Type = 6;
        LineSpacing = lineSpacing;
        Font = font;
        return this;
    }
}
