using BICEngine.core.controls;
using BICEngine.core.interfaces;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICTypes.src;
using Raylib_cs;

namespace BICEngine.core;

public class Game
{

    public readonly int Width = 1200;
    public readonly int Height = 580;

    private Queue<Node> _pengingFree = [];

    private readonly UnorderedList<IUnhandledInput> _unhandledInputListeners = [];
    private readonly UnorderedList<Control> _controlListeners = [];
    private readonly List<Viewport2D> _viewports = [];

    public Game(string assetsPath, IInitRoot initRoot)
    {
        Paused = false;

        Raylib.InitWindow(Width, Height, "Hello World");
        Raylib.SetTargetFPS(60);
        AssetManager.Init(assetsPath);

        Root = new Viewport2D(this, (ushort)(Height + 200), 0, Width, Height);
        Root.AddChild(initRoot.CreateScene(this));
    }

    public bool Paused { get; set; }

    public Viewport2D Root { get; private set; }


    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Input.Update();
            UpdateInputListeners();
            Update(Raylib.GetFrameTime());
            Draw();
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
        Root.UpdateTree(delta);
        Root.UpdatePhysicsProcessTree(delta);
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

    internal void AddInputListener(Node node)
    {
        if (node is Control control)
            _controlListeners.Add(control);
        else if (node is IUnhandledInput unhandledInput)
            _unhandledInputListeners.Add(unhandledInput);
    }

    internal void Draw()
    {
        _viewports.Add(Root);
        if (Root.GetChildCount() > 0)
        {
            Root.DrawTree(Root.GetChild(0), Root.Painter, 0);
            _viewports.OrderBy(v => v).ToList();

            for(int i = _viewports.Count - 1; i >= 0; --i)
                _viewports[i].ExecuteCommands();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.White);
            Root.DrawNow();
            Raylib.EndDrawing();
            for (int i = _viewports.Count - 1; i >= 0; --i)
                _viewports[i].ClearCommands();
        }
        _viewports.Clear();
    }

    internal void AddViewport(Viewport2D viewport2D)
    {
        _viewports.Add(viewport2D);
    }

    private void PopulateInputListeners(Node node)
    {
        AddInputListener(node);
        for(int i = 0; i < node.GetChildCount(); ++i)
            PopulateInputListeners(node.GetChild(i)); 
    }

    private void ClearInputListeners()
    {
        _controlListeners.Clear();
        _unhandledInputListeners.Clear();
    }

    private void UpdateInputListeners()
    {
        PopulateInputListeners(Root);
        InputEvent? iEvent = Input.GetInputEvent();
        while(iEvent != null)
        {
            InputEvent ev = (InputEvent)iEvent;
            if (ev.IsKeyPressed(KeyboardKey.P)) 
                Paused = !Paused;
            bool isInputEventConsumed = false;
            foreach (Control control in _controlListeners)
            {
                if (control.GUIInput((InputEvent)iEvent))
                {
                    isInputEventConsumed = true;
                    break;
                }
            }

            if (isInputEventConsumed)
            {
                iEvent = Input.GetInputEvent();
                continue;
            }

            foreach(IUnhandledInput unhandledInput in _unhandledInputListeners)
            {
                if (unhandledInput.UnhandledInput((InputEvent)iEvent))
                {
                    isInputEventConsumed = true;
                    break;
                }
            }

            iEvent = Input.GetInputEvent();
        }
        ClearInputListeners();
    }
}