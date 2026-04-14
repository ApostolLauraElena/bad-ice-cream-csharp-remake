using BICEngine.core.controls;
using BICEngine.core.Interfaces;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICTypes.src;
using Raylib_cs;

namespace BICEngine.core;

public class Game
{
    private Queue<Node> _pengingFree = [];

    private readonly UnorderedList<IUnhandledInput> _unhandledInputListeners = [];
    private readonly UnorderedList<Control> _controlListeners = [];

    public Game(string assetsPath, IInitRoot initRoot)
    {
        // TODO: init RenderSys in a better way, this one is for testing only
        RenderSys = new(1500, 0);
        Paused = false;

        Raylib.InitWindow(1200, 580, "Hello World");
        Raylib.SetTargetFPS(60);
        AssetManager.Init(assetsPath);

        Root = initRoot.CreateScene(this);
    }

    internal RenderSystem RenderSys { get; private set; }
    public bool Paused { get; set; }

    public Node Root { get; private set; }


    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Input.Update();
            UpdateInputListeners();
            Update(Raylib.GetFrameTime());
            RenderSys.DrawTree(Root);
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