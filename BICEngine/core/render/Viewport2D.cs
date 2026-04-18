using Raylib_cs;
using System.Diagnostics;

namespace BICEngine.core.render;


// TODO: implement culling for DrawCommand (only add items to _ySort and _zMap that are visible on screen)
public class Viewport2D : Node2D, IComparable
{
    public readonly ushort MaxYSortValue;
    public readonly Painter Painter;

    internal RenderTexture2D RenderTexture;

    private Viewport2D? _viewportTarget = null;
    private readonly int _zIndexForYSort;
    private readonly SortedDictionary<int, List<DrawCommand>> _zMap = [];
    private readonly List<List<DrawCommand>> _ySort;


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
        //Scale = new(0.5f, 1);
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

    public int CompareTo(Object? other)
    {
        if (other is Viewport2D otherViewport)
            return this.LevelInTree.CompareTo(otherViewport.LevelInTree);
        return 0;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        //Scale += new Vector2(1, 0) * delta * 0.01f;
        UpdateSourceRectAndOrigin();
        UpdateDestRectAndOrigin();
    }

    protected override void Draw(Painter painter)
    {
        painter.DrawTexturePro(RenderTexture.Texture, SourceRect, DestRect, new(0, 0), GlobalRotation * 180 / MathF.PI, Color.White);
    }

    internal void DrawNow()
    {
        Raylib.DrawTexturePro(RenderTexture.Texture, SourceRect, DestRect, new(0, 0), GlobalRotation * 180 / MathF.PI, Color.White);
    }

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
                for (int i = viewport2D._viewportTarget!.GetChildCount() - 1; i >= 0; --i)
                    DrawTree(viewport2D._viewportTarget!.GetChild(i), viewport2D.Painter, level + 1);
            }
            else
            {
                for (int i = node.GetChildCount() - 1; i >= 0; --i)
                    DrawTree(node.GetChild(i), viewport2D.Painter, level + 1);
            }
            Game.AddViewport(viewport2D);
        }
        else
            for (int i = node.GetChildCount() - 1; i >= 0; --i)
                DrawTree(node.GetChild(i), painter, level);
    }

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

    internal void ClearCommands()
    {
        foreach (List<DrawCommand> yCommandList in _ySort)
            yCommandList.Clear();
        foreach (var commandList in _zMap.Values)
            commandList.Clear();
    }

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
            default:
                break;
        }
    }

    private void UpdateDestRectAndOrigin()
    {
        DestRect = new(GlobalPosition.X, GlobalPosition.Y, RenderTexture.Texture.Width * GlobalScale.X, RenderTexture.Texture.Height * GlobalScale.Y);
    }

    private void UpdateSourceRectAndOrigin()
    {
        SourceRect = new(0, 0, RenderTexture.Texture.Width, -RenderTexture.Texture.Height);
    }
}
