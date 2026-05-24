/******************************************************************************
 *
 *  File: ShowMap.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Graphical component responsible for drawing directional arrows over the grid to
 *  visualize movement vectors and assist in debugging map logic.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine.core;
using BICEngine.core.render;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.map;

/// <summary>
/// Debug overlay that draws navigation directions over the grid.
/// </summary>
public class ShowMap : Node2D
{
    private Map _map;

    /// <summary>
    /// Initializes the navigation debug overlay.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="map">Navigation map to visualize.</param>
    public ShowMap(Game game, Map map) : base(game)
    {
        _map = map;
        ZIndex = 30;
    }

    /// <summary>
    /// Draws one arrow for every valid direction cell in the navigation map.
    /// </summary>
    /// <param name="painter">Painter used for debug drawing.</param>
    protected override void Draw(Painter painter)
    {
        base.Draw(painter);

        Vector2[,] map = _map.GetMap();

        // Dynamically retrieve sizes to ensure out-of-bound stability
        int rows = map.GetLength(0); // i tracks rows (Y)
        int cols = map.GetLength(1); // j tracks columns (X)

        for (int i = 0; i < rows; ++i)
        {
            for (int j = 0; j < cols; ++j)
            {
                if (IsValidDirection(map[i, j]))
                {
                    // Columns modify X positioning and rows modify Y positioning.
                    float renderX = GlobalPosition.X + j * 32.0f;
                    float renderY = GlobalPosition.Y + i * 32.0f;

                    DrawArrow(painter, map[i, j], new Vector2(renderX, renderY));
                }
            }
        }
    }

    /// <summary>
    /// Checks whether a direction is one cardinal grid step.
    /// </summary>
    /// <param name="dir">Direction vector to inspect.</param>
    /// <returns>True when the direction is one cardinal step.</returns>
    public bool IsValidDirection(Vector2 dir)
    {
        return (MathF.Abs(dir.X) + MathF.Abs(dir.Y) == 1.0f) && (dir.X == 0 || dir.Y == 0);
    }

    /// <summary>
    /// Draws an arrow from integer coordinates.
    /// </summary>
    /// <param name="painter">Painter used for drawing.</param>
    /// <param name="startX">Arrow start x coordinate.</param>
    /// <param name="startY">Arrow start y coordinate.</param>
    /// <param name="direction">Cardinal arrow direction.</param>
    /// <param name="length">Arrow shaft length.</param>
    /// <param name="headSize">Arrow head size.</param>
    void DrawArrow(Painter painter, int startX, int startY, Vector2 direction, int length, int headSize)
    {
        // 1. Calculate the end point of the main shaft
        int endX = startX + (int)(direction.X * length);
        int endY = startY + (int)(direction.Y * length);

        // Draw the main shaft
        painter.DrawLine(startX, startY, endX, endY, Color.Black);

        // 2. Initialize arrowhead wing coordinates
        int leftWingX = endX;
        int leftWingY = endY;
        int rightWingX = endX;
        int rightWingY = endY;

        if (direction.X != 0)
        { // Horizontal movement: (1, 0) or (-1, 0)
          // Wings push back horizontally, spread out vertically
            leftWingX -= (int)(direction.X * headSize);
            leftWingY -= headSize;

            rightWingX -= (int)(direction.X * headSize);
            rightWingY += headSize;
        }
        else if (direction.Y != 0)
        { // Vertical movement: (0, 1) or (0, -1)
          // Wings push back vertically, spread out horizontally
            leftWingX -= headSize;
            leftWingY -= (int)(direction.Y * headSize);

            rightWingX += headSize;
            rightWingY -= (int)(direction.Y * headSize);
        }

        // Draw the arrowhead wings
        painter.DrawLine(endX, endY, leftWingX, leftWingY, Color.Black);
        painter.DrawLine(endX, endY, rightWingX, rightWingY, Color.Black);
    }

    /// <summary>
    /// Draws an arrow using vector-based position data.
    /// </summary>
    /// <param name="painter">Painter used for drawing.</param>
    /// <param name="direction">Cardinal arrow direction.</param>
    /// <param name="position">Arrow start position.</param>
    private void DrawArrow(Painter painter, Vector2 direction, Vector2 position)
    {
        DrawArrow(painter, (int)position.X, (int)position.Y, direction, 12, 5);
    }
    


}
