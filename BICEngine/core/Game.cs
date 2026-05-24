/******************************************************************************
 *
 *  File: Game.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Handles everything related to the Game.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/


using BICEngine.core.controls;
using BICEngine.core.interfaces;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICTypes.src;
using Raylib_cs;

namespace BICEngine.core;


/// <summary>
/// Main class of the game
/// Handles the window, Game state (paused/running), sequence order of events
/// (First the input updates, then the game updates, then the game draws, then the game removes some nodes
/// from the scene that were set to be freed at the end of frame
/// </summary>
public class Game
{

    public readonly int Width = 16 * 90;
    public readonly int Height = 9 * 90;

    private Queue<Node> _pengingFree = [];
    private bool _isExitRequested = false;

    private readonly UnorderedList<IUnhandledInput> _unhandledInputListeners = [];
    private readonly UnorderedList<Control> _controlListeners = [];
    private readonly List<Viewport2D> _viewports = [];

    /// <summary>
    /// Inits window, AssetManagerm and creates the root scene
    /// </summary>
    /// <param name="assetsPath">Path to textures of the game (can be relative or absolute)</param>
    /// <param name="initRoot">Root scene</param>
    public Game(string assetsPath, IScene initRoot)
    {
        Paused = false;

        Raylib.InitWindow(Width, Height, "Hello World");
        Raylib.SetTargetFPS(60);
        AssetManager.Init(assetsPath);

        Root = new Viewport2D(this, (ushort)(Height + 200), 0, Width, Height);
        Root.ProcessMode = Node.ProcessModeOption.ProcessModeAlways;
        Root.AddChild(initRoot.CreateScene(this));
    }

    public bool Paused { get; set; }

    public Viewport2D Root { get; private set; }

    public void RequestExit()
    {
        _isExitRequested = true;
    }

    /// <summary>
    /// Runs the game, handles input update, game update, draw, and freeing nodes at the end of frame
    /// </summary>
    public void Run()
    {
        while (!Raylib.WindowShouldClose() && !_isExitRequested)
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

    /// <summary>
    /// Adds node to a queue. All nodes of this queue will be removed from the sceneTree at the end of frame.
    /// </summary>
    /// <param name="node">Node to be removed</param>
    internal void PendFree(Node node)
    {
        _pengingFree.Enqueue(node);
    }

    /// <summary>
    /// Update Root Scene
    /// </summary>
    /// <param name="delta">Time elapsed since the last Update call</param>
    private void Update(float delta)
    {
        Root.UpdateTree(delta);
        Root.UpdatePhysicsProcessTree(delta);
    }

    /// <summary>
    /// Removes all the nodes from sceneTree that were set to be removed at the end of frame.
    /// See PendFree for more details.
    /// </summary>
    private void FreeQueue()
    {
        while (_pengingFree.Count > 0)
        {
            Node node = _pengingFree.Dequeue();
            node.FreeTree();
        }
        // TODO: normal logic
    }

    /// <summary>
    /// Draws the entire root scene on the screen
    /// </summary>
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

    /// <summary>
    /// Adds a viewport reference to the Game.
    /// This is done automatically inside Viewport2D.
    /// </summary>
    /// <param name="viewport2D">Class for rendering some nodes on a specific texture.</param>
    internal void AddViewport(Viewport2D viewport2D)
    {
        _viewports.Add(viewport2D);
    }


    // Functions from here might move to a viewport later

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
