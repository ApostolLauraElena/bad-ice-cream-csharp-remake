using Raylib_cs;
using System.Diagnostics;

namespace BadIceCream.src.core.render;


internal class RenderSystem
{
    public readonly ushort MaxYSortValue;


    private readonly int _zIndexForYSort;
    private readonly SortedDictionary<int, List<DrawCommand>> _zMap = [];
    private readonly List<List<DrawCommand>> _ySort;
    private readonly Painter _painter;

    internal RenderSystem(ushort maxYSortValue, int zIndexForYSort)
    {
        MaxYSortValue = maxYSortValue;
        _ySort = new(maxYSortValue + 1);
        for (int i = 0; i <= maxYSortValue; ++i)
            _ySort.Add([]);
        _zIndexForYSort = zIndexForYSort;
        _zMap[zIndexForYSort] = [];
        _painter = new(this);
    }

    internal void DrawTree(Node node)
    {
        if (node is CanvasItem canv)
        {
            canv.InvokeDraw(_painter);
        }
        for (int i = 0; i < node.GetChildCount(); ++i)
        {
            DrawTree(node.GetChild(i));
        }
    }

    internal void AddDrawCommand(DrawCommand command)
    {
        // The Y sort is applied only to the nodes with Z sort equal to _zIndexForYSort
        if (command.ZIndex == _zIndexForYSort)
        {
            Debug.Assert(command.YSortValue >= 0 && command.YSortValue < _ySort.Count, "RenderSystem.AddDrawCommand YSortValue out of bounds\n");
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
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);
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
        Raylib.EndDrawing();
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
}
