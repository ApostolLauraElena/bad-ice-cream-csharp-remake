/******************************************************************************
 *
 *  File: Painter.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Binds data to a viewport to be drawn later.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Raylib_cs;
using System.Numerics;

namespace BICEngine.core.render;


/// <summary>
/// Class that saves drawing data in a struct (DrawCommand) to be drawn later.
/// </summary>
public class Painter
{
    private readonly Viewport2D _viewport;
    private int _zIndex;
    private int _ySortValue;

    
    /// <summary>
    /// Inits Painter, it needs to know on which viewport data will be drawn.
    /// </summary>
    /// <param name="viewport">Viewport to draw on</param>
    internal Painter(Viewport2D viewport)
    {
        _viewport = viewport;
    }

    /// <summary>
    /// Used to init zIndex and ySort value once per CanvasItem (Basically
    /// if a canvas item draws multiple textures/geometry forms, these
    /// should all have the same zindex and ysortvalue because they are part
    /// of the same CanvasItem)
    /// </summary>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    /// <param name="ySortValue">a higher ySortValue means it will draw later than nodes with lower ySortValue, it only sorts elements on a specific zIndex specified inside Viewport</param>
    public void InitParams(int zIndex, int ySortValue)
    {
        _zIndex = zIndex;
        _ySortValue = ySortValue;
    }


    /// <summary>
    /// Used to draw a texture on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="texture">Texture to be drawn</param>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawTexture(Texture2D texture, int x, int y, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureDrawing(texture, x, y, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a texture on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="texture">Texture to be drawn</param>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawTexture(Texture2D texture, int x, int y, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureDrawing(texture, x, y, tint, zIndex, _ySortValue));
    }


    /// <summary>
    /// Used to draw a part of a texture on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="texture">Texture to be drawn</param>
    /// <param name="source">it's a rectangle which specifies what part of the texture to be drawn</param>
    /// <param name="dest">it's a rectangle which specifies where to draw a specific part of the texture</param>
    /// <param name="origin">specifies which is the origin of the texture, needed for rotation</param>
    /// <param name="rotation">specifies the rotation in degrees</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawTexturePro(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureProDrawing(texture, source, dest, origin, rotation, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a part of a texture on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="texture">Texture to be drawn</param>
    /// <param name="source">it's a rectangle which specifies what part of the texture to be drawn</param>
    /// <param name="dest">it's a rectangle which specifies where to draw a specific part of the texture</param>
    /// <param name="origin">specifies which is the origin of the texture, needed for rotation</param>
    /// <param name="rotation">specifies the rotation in degrees</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawTexturePro(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureProDrawing(texture, source, dest, origin, rotation, tint, zIndex, _ySortValue));
    }


    /// <summary>
    /// Used to draw a rectangle on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="width">rectangle width</param>
    /// <param name="height">rectangle height</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawRectangle(int x, int y, int width, int height, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitRectangleDrawing(x, y, width, height, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a rectangle on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="width">rectangle width</param>
    /// <param name="height">rectangle height</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawRectangle(int x, int y, int width, int height, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitRectangleDrawing(x, y, width, height, tint, zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a circle on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="radius">circle radius</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawCircle(int x, int y, float radius, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitCircleDrawing(x, y, radius, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a circle on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="radius">circle radius</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawCircle(int x, int y, float radius, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitCircleDrawing(x, y, radius, tint, zIndex, _ySortValue));
    }


    /// <summary>
    /// Used to draw a line on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">first point position on x axis</param>
    /// <param name="y">first point position on y axis</param>
    /// <param name="x2">second point position on x axis</param>
    /// <param name="y2">second point position on y axis</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawLine(int x, int y, int x2, int y2, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitLineDrawing(x, y, x2, y2, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw a line on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="x">first point position on x axis</param>
    /// <param name="y">first point position on y axis</param>
    /// <param name="x2">second point position on x axis</param>
    /// <param name="y2">second point position on y axis</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawLine(int x, int y, int x2, int y2, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitLineDrawing(x, y, x2, y2, tint, zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw text on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="text">text to be drawn</param>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="fontSize">size of the font</param>
    /// <param name="tint">blended with texture color</param>
    public void DrawText(string text, int x, int y, int fontSize, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextDrawing(text, x, y, fontSize, tint, _zIndex, _ySortValue));
    }

    /// <summary>
    /// Used to draw text on screen, it saves drawing data to a struct
    /// to be drawn later when all elements will be drawn on screen
    /// </summary>
    /// <param name="text">text to be drawn</param>
    /// <param name="x">position on x axis</param>
    /// <param name="y">position on y axis</param>
    /// <param name="fontSize">size of the font</param>
    /// <param name="tint">blended with texture color</param>
    /// <param name="zIndex">a higher zIndex means it will draw later than nodes with lower zIndex</param>
    public void DrawText(string text, int x, int y, int fontSize, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextDrawing(text, x, y, fontSize, tint, zIndex, _ySortValue));
    }


    public void DrawTextEx(Font font, string text, Vector2 pos, int fontSize, int lineSpacing, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextExDrawing(font, text, (int)pos.X, (int)pos.Y, fontSize, lineSpacing, tint, _zIndex, _ySortValue));
    }

    public void DrawTextEx(Font font, string text, Vector2 pos, int fontSize, int lineSpacing, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextExDrawing(font, text, (int)pos.X, (int)pos.Y, fontSize, lineSpacing, tint, zIndex, _ySortValue));
    }

}
