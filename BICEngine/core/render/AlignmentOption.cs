/******************************************************************************
 *
 *  File: AlignmentOption.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Handles general aligment of UI elements.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System.Numerics;

namespace BICEngine.core.render;


public enum AlignmentOption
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
/// Handles general alignment
/// </summary>
static class Alignment
{
    
    /// <summary>
    /// Returns the offset position of the second rect inside the first rect
    /// </summary>
    static public Vector2 AlignRectInsideRect(Vector2 rectSize, Vector2 alignedRectSize, AlignmentOption aligment)
    {
        Vector2 pos = new(0, 0);

        switch (aligment)
        {
            case AlignmentOption.TopLeft:
                pos = new(0, 0);
                break;
            case AlignmentOption.TopMid:
                pos = new((rectSize.X - alignedRectSize.X) / 2, 0);
                break;
            case AlignmentOption.TopRight:
                pos = new((rectSize.X - alignedRectSize.X), 0);
                break;
            case AlignmentOption.MidLeft:
                pos = new(0, (rectSize.Y - alignedRectSize.Y) / 2);
                break;
            case AlignmentOption.Centered:
                pos = new((rectSize.X - alignedRectSize.X) / 2, (rectSize.Y - alignedRectSize.Y) / 2);
                break;
            case AlignmentOption.MidRight:
                pos = new((rectSize.X - alignedRectSize.X), (rectSize.Y - alignedRectSize.Y) / 2);
                break;
            case AlignmentOption.BottomLeft:
                pos = new(0, (rectSize.Y - alignedRectSize.Y));
                break;
            case AlignmentOption.BottomMid:
                pos = new((rectSize.X - alignedRectSize.X) / 2, (rectSize.Y - alignedRectSize.Y));
                break;
            case AlignmentOption.BottomRight:
                pos = new((rectSize.X - alignedRectSize.X), (rectSize.Y - alignedRectSize.Y));
                break;
        }

        return pos;
    }

}
