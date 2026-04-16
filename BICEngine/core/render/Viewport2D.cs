using Raylib_cs;
using System.Diagnostics;
using System.Reflection;

namespace BICEngine.core.render;



public class Viewport2D : Node2D
{
    public readonly ushort MaxYSortValue;
    public readonly Painter Painter;

    internal RenderTexture2D RenderTexture;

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
    }

    public Rectangle SourceRect { get; set; }
    public Rectangle DestRect { get; set; }

    public Cam2D CamTarget { get; set; }


    public int LevelInTree { get; private set; } = 0;

    public int CompareTo(Viewport2D other)
    {
        return this.LevelInTree.CompareTo(other.LevelInTree);
    }

    public override void Update(float delta)
    {
        base.Update(delta);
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
            for (int i = 0; i < node.GetChildCount(); ++i)
                DrawTree(node.GetChild(i), viewport2D.Painter, level + 1);
            Game.AddViewport(viewport2D);
        }
        else
            for (int i = 0; i < node.GetChildCount(); ++i)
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

        Raylib.ClearBackground(Color.Black);
        foreach (var (key, commandList) in _zMap)
        {
            if (key == _zIndexForYSort)
            {
                foreach (List<DrawCommand> yCommandList in _ySort)
                    foreach(DrawCommand command in yCommandList)
                        ExecuteCommand(command);
            }
            else
            {
                foreach(DrawCommand command in commandList)
                    ExecuteCommand(command);
            }
        }

        Raylib.EndMode2D();

        // Here I should write the UI

        Raylib.EndTextureMode();

        ClearCommands();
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

    private void ClearCommands()
    {
        foreach(List<DrawCommand> yCommandList in _ySort)
            yCommandList.Clear();
        foreach(var commandList in _zMap.Values)
            commandList.Clear();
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
