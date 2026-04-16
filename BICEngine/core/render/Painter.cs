using Raylib_cs;
using System.Numerics;

namespace BICEngine.core.render;
public class Painter
{
    private readonly Viewport2D _viewport;
    private int _zIndex;
    private int _ySortValue;

    internal Painter(Viewport2D viewport)
    {
        _viewport = viewport;
    }

    public void InitParams(int zIndex, int ySortValue)
    {
        _zIndex = zIndex;
        _ySortValue = ySortValue;
    }


    public void DrawTexture(Texture2D texture, int x, int y, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureDrawing(texture, x, y, tint, _zIndex, _ySortValue));
    }

    public void DrawTexture(Texture2D texture, int x, int y, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureDrawing(texture, x, y, tint, zIndex, _ySortValue));
    }

    public void DrawTexturePro(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureProDrawing(texture, source, dest, origin, rotation, tint, _zIndex, _ySortValue));
    }

    public void DrawTexturePro(Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextureProDrawing(texture, source, dest, origin, rotation, tint, zIndex, _ySortValue));
    }


    public void DrawRectangle(int x, int y, int width, int height, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitRectangleDrawing(x, y, width, height, tint, _zIndex, _ySortValue));
    }

    public void DrawRectangle(int x, int y, int width, int height, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitRectangleDrawing(x, y, width, height, tint, zIndex, _ySortValue));
    }

    public void DrawCircle(int x, int y, float radius, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitCircleDrawing(x, y, radius, tint, _zIndex, _ySortValue));
    }

    public void DrawCircle(int x, int y, float radius, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitCircleDrawing(x, y, radius, tint, zIndex, _ySortValue));
    }

    public void DrawLine(int x, int y, int x2, int y2, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitLineDrawing(x, y, x2, y2, tint, _zIndex, _ySortValue));
    }

    public void DrawLine(int x, int y, int x2, int y2, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitLineDrawing(x, y, x2, y2, tint, zIndex, _ySortValue));
    }

    public void DrawText(string text, int x, int y, int fontSize, Color tint)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextDrawing(text, x, y, fontSize, tint, _zIndex, _ySortValue));
    }

    public void DrawText(string text, int x, int y, int fontSize, Color tint, int zIndex)
    {
        _viewport.AddDrawCommand(new DrawCommand().InitTextDrawing(text, x, y, fontSize, tint, zIndex, _ySortValue));
    }

}
