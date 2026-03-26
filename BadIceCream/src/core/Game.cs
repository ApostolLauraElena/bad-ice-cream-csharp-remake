using BadIceCream.src.core.render;
using BadIceCream.src.core.resources;
using Raylib_cs;
using System.Numerics;

namespace BadIceCream.src.core;

public class Game
{
    private Node _rootNode;
    private Queue<Node> _pengingFree = [];

    public Game()
    {
        // TODO: init RenderSys in a better way, this one is for testing only
        RenderSys = new(1500, 0);
        Paused = false;

        Raylib.InitWindow(1200, 580, "Hello World");
        Raylib.SetTargetFPS(60);
        AssetManager.Init();

        _rootNode = InitRoot.CreateScene(this);
    }

    internal RenderSystem RenderSys { get; private set; }
    public bool Paused { get; set; }

    public Node GetRoot()
    {
        return _rootNode;
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Update(Raylib.GetFrameTime());
            RenderSys.DrawTree(_rootNode);
            RenderSys.ExecuteCommands();
            FreeQueue();
        }
        Raylib.CloseWindow();
        AssetManager.Dispose();
    }

    public void PendFree(Node node)
    {
        _pengingFree.Enqueue(node);
    }

    private void Update(float delta)
    {
        _rootNode.UpdateTree(delta);
        _rootNode.UpdatePhysicsProcessTree(delta);
    }

    private void FreeQueue()
    {
        while (_pengingFree.Count > 0)
        {
            Node node = _pengingFree.Dequeue();
            node.FreeTree();
        }
        // TODO: normal logic
    }
}