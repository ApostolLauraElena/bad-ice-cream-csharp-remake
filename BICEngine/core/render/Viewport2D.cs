/******************************************************************************
 *
 *  File: Viewport2D.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Used to draw on a texture instead of drawing on the screen.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.controls;
using Raylib_cs;
using System.Diagnostics;

namespace BICEngine.core.render;


// TODO: implement culling for DrawCommand (only add items to _ySort and _zMap that are visible on screen)
// even though it's not needed for the project because almost everything is already on the screen anyways

/// <summary>
/// A specific view to be drawn on instead of drawing directly to the window
/// </summary>
public class Viewport2D : Node2D, IComparable
{
    public readonly ushort MaxYSortValue;
    public readonly Painter Painter;

    internal RenderTexture2D RenderTexture;

    private Viewport2D? _viewportTarget = null;
    private readonly int _zIndexForYSort;
    private readonly SortedDictionary<int, List<DrawCommand>> _zMap = [];
    private readonly List<List<DrawCommand>> _ySort;

    private readonly SortedDictionary<int, Node> _zMapUI = [];


    /// <summary>
    /// Inits Viewport
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="maxYSortValue">how big the ysort array should be</param>
    /// <param name="zIndexForYSort">on which zindex it happens the y sorting</param>
    /// <param name="width">width of the viewport</param>
    /// <param name="height">height of the viewport</param>
    public Viewport2D(Game game, ushort maxYSortValue, int zIndexForYSort, int width, int height) : base(game)
    {
        MaxYSortValue = maxYSortValue;
        _ySort = new(maxYSortValue + 1);
        for (int i = 0; i <= maxYSortValue; ++i)
            _ySort.Add([]);
        _zIndexForYSort = zIndexForYSort;
        _zMap[zIndexForYSort] = [];
        Painter = new(this);
        RenderTexture = Raylib.LoadRenderTexture(width, height);
        SourceRect = new(0, 0, width, height);
        CamTarget = new(game);
    }

    /// <summary>
    /// Inits Viewport
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="zIndexForYSort">on which zindex it happens the y sorting</param>
    /// <param name="width">width of the viewport</param>
    /// <param name="height">height of the viewport</param>
    public Viewport2D(Game game, int zIndexForYSort, int width, int height) : base(game)
    {
        MaxYSortValue = (ushort)height;
        _ySort = new(height + 1);
        for (int i = 0; i <= MaxYSortValue; ++i)
            _ySort.Add([]);
        _zIndexForYSort = zIndexForYSort;
        _zMap[zIndexForYSort] = [];
        Painter = new(this);
        RenderTexture = Raylib.LoadRenderTexture(width, height);
        SourceRect = new(0, 0, width, height);
        CamTarget = new(game);
    }

    public Rectangle SourceRect { get; set; }
    public Rectangle DestRect { get; set; }

    public Color BackgroundColor { get; set; } = Color.Black;

    public Cam2D CamTarget { get; set; }

    public Viewport2D? ViewportTarget {
        get => _viewportTarget;
        set
        {
            _viewportTarget = value;
        }
    }

    public int LevelInTree { get; private set; } = 0;


    /// <inheritdoc/>
    public int CompareTo(Object? other)
    {
        if (other is Viewport2D otherViewport)
            return this.LevelInTree.CompareTo(otherViewport.LevelInTree);
        return 0;
    }

    /// <inheritdoc/>
    public override void Update(float delta)
    {
        base.Update(delta);
        UpdateSourceRectAndOrigin();
        UpdateDestRectAndOrigin();
    }

    internal static void UpdateZOrderForUI(Node node, Viewport2D parentViewport)
    {
        if (node is Control control)
        {
            parentViewport._zMapUI.Add(control.ZIndex, control);
        }
        
        if (node is Viewport2D viewport)
        {
            parentViewport._zMapUI.Add(viewport.ZIndex, viewport);
            for (int i = 0; i < node.GetChildCount(); ++i)
            {
                UpdateZOrderForUI(node.GetChild(i), viewport);
            }
        }
        else
        {
            for (int i = 0; i < node.GetChildCount(); ++i)
            {
                UpdateZOrderForUI(node.GetChild(i), parentViewport);
            }
        }
    }

    

    /// <summary>
    /// Draw the viewport texture the moment this function is called.
    /// It is used automatically by the main viewport to draw the entire world on screen
    /// </summary>
    internal void DrawNow()
    {
        Raylib.DrawTexturePro(RenderTexture.Texture, SourceRect, DestRect, new(0, 0), GlobalRotation * 180 / MathF.PI, Color.White);
    }


    /// <summary>
    /// Saves all drawing data internally to be drawn later
    /// It goes trough the entire node tree
    /// </summary>
    /// <param name="node">Starting node</param>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    /// <param name="level">which level is this viewport on (basically counts how many viewports this node has as grand parents)</param>
    internal void DrawTree(Node node, Painter painter, int level)
    {
        if (node is CanvasItem canv)
        {
            canv.InvokeDraw(painter);
        }
        if (node is Viewport2D viewport2D)
        {
            viewport2D.LevelInTree = level + 1;
            if (Node.IsValid(ref viewport2D._viewportTarget))
            {
                for (int i = 0; i < viewport2D._viewportTarget!.GetChildCount(); ++i)
                    DrawTree(viewport2D._viewportTarget!.GetChild(i), viewport2D.Painter, level + 1);
            }
            else
            {
                for (int i = 0; i < node.GetChildCount(); ++i)
                    DrawTree(node.GetChild(i), viewport2D.Painter, level + 1);
            }
            Game.AddViewport(viewport2D);
        }
        else
            for (int i = 0; i < node.GetChildCount(); ++i)
                DrawTree(node.GetChild(i), painter, level);
    }

    /// <summary>
    /// Saves a drawing command to be sorted later
    /// </summary>
    /// <param name="command">Drawing command to be saved</param>
    internal void AddDrawCommand(DrawCommand command)
    {
        // The Y sort is applied only to the nodes with Z sort equal to _zIndexForYSort
        if (command.ZIndex == _zIndexForYSort)
        {
            Debug.Assert(command.YSortValue >= 0 && command.YSortValue < _ySort.Count, "Viewport2D.AddDrawCommand YSortValue out of bounds\n");
            _ySort[command.YSortValue].Add(command);
        }
        else
        {
            if (!_zMap.TryGetValue(command.ZIndex, out List<DrawCommand>? commandList))
            {
                commandList = [];
                _zMap[command.ZIndex] = commandList;
            }
            commandList.Add(command);
        }
    }

    /// <summary>
    /// Draws the entire viewport on a texture, to draw the viewport on screen,
    /// DrawNow needs to be called by the root viewport
    /// </summary>
    internal void ExecuteCommands()
    {

        Raylib.BeginTextureMode(RenderTexture);

        Raylib.BeginMode2D(CamTarget.CreateCamera2D());

        Raylib.ClearBackground(BackgroundColor);
        
        ExecuteCommandsFor(this);


        Raylib.EndMode2D();

        // Here I should write the UI

        Raylib.EndTextureMode();
    }

    /// <summary>
    /// Clear the old drawing commands
    /// </summary>
    internal void ClearCommands()
    {
        foreach (List<DrawCommand> yCommandList in _ySort)
            yCommandList.Clear();
        foreach (var commandList in _zMap.Values)
            commandList.Clear();
    }

    /// <inheritdoc/>
    protected override void Draw(Painter painter)
    {
        painter.DrawTexturePro(RenderTexture.Texture, SourceRect, DestRect, new(0, 0), GlobalRotation * 180 / MathF.PI, Color.White);
    }

    /// <summary>
    /// Specifies which viewport draws on this viewport, usually the viewport will draw on itself
    /// </summary>
    /// <param name="viewport">Viewport to draw on</param>
    private void ExecuteCommandsFor(Viewport2D viewport)
    {
        foreach (var (key, commandList) in viewport._zMap)
        {
            if (key == viewport._zIndexForYSort)
            {
                foreach (List<DrawCommand> yCommandList in viewport._ySort)
                    foreach (DrawCommand command in yCommandList)
                        ExecuteCommand(command);
            }
            else
            {
                foreach (DrawCommand command in commandList)
                    ExecuteCommand(command);
            }
        }
    }

    /// <summary>
    /// Draws from the command data on the screen when this function is called
    /// </summary>
    /// <param name="command">command data to be drawn</param>
    private void ExecuteCommand(DrawCommand command)
    {
        switch (command.Type)
        {
            case 0:
                Raylib.DrawTexture(command.Texture, command.X, command.Y, command.Tint);
                break;
            case 1:
                Raylib.DrawCircle(command.X, command.Y, command.Radius, command.Tint);
                break;
            case 2:
                Raylib.DrawRectangle(command.X, command.Y, command.Width, command.Height, command.Tint);
                break;
            case 3:
                Raylib.DrawLine(command.X, command.Y, command.X2, command.Y2, command.Tint);
                break;
            case 4:
                Raylib.DrawText(command.Text, command.X, command.Y, command.FontSize, command.Tint);
                break;
            case 5:
                Raylib.DrawTexturePro(command.Texture, command.Source, command.Dest, command.Origin, command.Rotation, command.Tint);
                break;
            case 6:
                Raylib.DrawTextEx(command.Font, command.Text, new(command.X, command.Y), command.FontSize, command.LineSpacing, command.Tint);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Update where the viewport will be drawn
    /// </summary>
    private void UpdateDestRectAndOrigin()
    {
        DestRect = new(GlobalPosition.X, GlobalPosition.Y, RenderTexture.Texture.Width * GlobalScale.X, RenderTexture.Texture.Height * GlobalScale.Y);
    }

    /// <summary>
    /// Update which part of the viewport is used for drawing
    /// </summary>
    private void UpdateSourceRectAndOrigin()
    {
        SourceRect = new(0, 0, RenderTexture.Texture.Width, -RenderTexture.Texture.Height);
    }
}
