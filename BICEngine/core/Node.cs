/******************************************************************************
 *
 *  File: Node.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Most Basic class used in the SceneTree (Component Pattern).
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICTypes.src;
using System.Diagnostics;

namespace BICEngine.core;


/// <summary>
/// Most Basic class used in the SceneTree.
/// Basic functionality: 
/// - Updates all it's children and itself (is called from Game every frame)
/// - It's Process can be paused (Update won't do anything if the node is paused)
/// - Handles removing and adding children to itself
/// </summary>
public class Node : GObject
{
    /// <summary>
    /// Checks if a Node is null or already freed.
    /// If the node is already freed, sets the instance to null.
    /// </summary>
    /// <typeparam name="T">Specific Node class</typeparam>
    /// <param name="node">Node instance</param>
    /// <returns>Returns true if the node isn't null and isn't freed, otherwise returns false</returns>
    public static bool IsValid<T>(ref T? node) where T : Node
    {
        if (node != null && node.IsFreed)
            node = null;
        return (node != null);
    }

    public enum ProcessModeOption
    {
        ProcessModePausable,
        ProcessModeWhenPaused,
        ProcessModeAlways,
        ProcessModeDisabled,
        ProcessModeInherit
    }

    public readonly long id;
    /// <summary>
    /// Emitted when the node enters SceneTree, doesn't have parameters
    /// </summary>
    public readonly Signal TreeEntered;

    protected readonly UnorderedList<Node> _children = new();

    private ProcessModeOption _processMode = ProcessModeOption.ProcessModePausable;
    private static long _id = 0;
    private int _index = -1; // this is the index of this node in Parent._children container
    private bool _isInsideSceneTree = false;


    /// <summary>
    /// Init Node
    /// </summary>
    /// <param name="game">reference to the game this node is part off</param>
    public Node(Game game) : base()
    {
        id = _id;
        ++_id;
        Game = game;

        TreeEntered = new(this);
    }


    
    /// <summary>
    /// Refereence to the game this node is part off
    /// </summary>
    public Game Game { get;}

    

    /// <summary>
    /// Defines when it processes, it can influence it's children
    /// </summary>
    public ProcessModeOption ProcessMode {
        get => _processMode; 
        set
        {
            if (value == _processMode)
                return;

            _processMode = value;
            UpdateTreeProcessModeValue();

        } 
    }


    /// <summary>
    /// Defines when it processes, only for this Node
    /// </summary>
    public ProcessModeOption ProcessModeValue { get; private set; }

    public Node? Parent { get; private set; }


    /// <summary>
    /// Update current node and all it's children
    /// </summary>
    /// <param name="delta">Time between current and last frame</param>
    public virtual void UpdateTree(float delta)
    {
        if (CanProcess())
            Update(delta);
        for (int i = 0; i < _children.Count; ++i)
            _children[i].UpdateTree(delta);
    }

    /// <summary>
    /// Update current node only
    /// </summary>
    /// <param name="delta">Time between current and last frame</param>
    public virtual void Update(float delta)
    {
    }

    /// <summary>
    /// Update current node's physics and all it's children physics
    /// </summary>
    /// <param name="delta">Time between current and last frame</param>
    public void UpdatePhysicsProcessTree(float delta)
    {
        PhysicsProcess(delta);
        for (int i = 0; i < _children.Count; ++i)
            _children[i].UpdatePhysicsProcessTree(delta);
    }

    /// <summary>
    /// Update current node's physics only
    /// </summary>
    /// <param name="delta">Time between current and last frame</param>
    public virtual void PhysicsProcess(float delta)
    {
        if (!CanProcess())
            return;
    }

    /// <summary>
    /// Remove the child with the specified index.
    /// This action happens after all drawing calls, not when this function is called
    /// </summary>
    /// <param name="index">Index of child to be removed</param>
    public void RemoveChild(int index)
    {
        Debug.Assert(index >= 0 && index < _children.Count, $"RemoveChild called on {this.GetType().Name} id {_id} with index {index} but there are only {_children.Count} elements\n");
        _children[index].QueueFree();
    }


    /// <summary>
    /// Add node as a children to this node
    /// </summary>
    /// <param name="child">Node to be added</param>
    public void AddChild(Node child)
    {

        _children.Add(child);   
        child.Parent = this;
        if (_isInsideSceneTree == true || Game.Root == this)
            child.EnteredSceneTree();

        child._index = _children.Count - 1;
    }

    /// <summary>
    /// Returns reference to the child at the specified index
    /// </summary>
    /// <param name="index">Index of Node to be returned</param>
    /// <returns>Child reference</returns>
    public Node GetChild(int index)
    {
        Debug.Assert(index >= 0 && index < _children.Count, "Node.GetChild index out of bound\n");
        return _children[index];
    }

    /// <summary>
    /// Return index to this node's position in it's parent's children container.
    /// Example (if Parent isn't null), Parent.GetChild(_index) is current node.
    /// _index could change when slibings nodes are removed from parent
    /// </summary>
    /// <returns>This is the position in it's parent's children container</returns>
    public int GetIndex()
    {
        return _index;
    }

    /// <summary>
    /// Returns number of children of current node
    /// </summary>
    /// <returns>Number of children</returns>
    public int GetChildCount()
    {
        return _children.Count;
    }


    /// <summary>
    /// Tells game to remove this node from sceneTree and remove all it's instances at the end of frame
    /// </summary>
    public void QueueFree()
    {
        Game.PendFree(this);
    }

    /// <summary>
    /// If this node can process, returns true, otherwise false, depending on ProcessMode
    /// </summary>
    /// <returns>If current node can process</returns>
    public bool CanProcess()
    {
        if (ProcessModeValue == ProcessModeOption.ProcessModeAlways)
            return true;
        if (ProcessModeValue == ProcessModeOption.ProcessModeDisabled)
            return false;
        if (ProcessModeValue == ProcessModeOption.ProcessModePausable)
        {
            return !Game.Paused;
        }
        if (ProcessModeValue == ProcessModeOption.ProcessModeWhenPaused)
            return Game.Paused;
        Debug.Assert(true, "Error, Method Node.CanProcess assert should be unreachable\n");
        return false;
    }

    /// <summary>
    /// This method frees the node from the sceneTree and removes all it's references to it
    /// Can crash the game if it's called at the wrong time, better call QueueFree unless
    /// you know what are you doing
    /// </summary>

    internal void FreeTree()
    {
        for (int i = 0; i < _children.Count; ++i)
            _children[i].FreeTree();
        Free();
        if (Parent != null)
            Parent.RemoveChildNow(_index);
    }

    /// <summary>
    /// Called once after the node enters the SceneTree
    /// The order of calls is: first children, then current node
    /// </summary>
    protected virtual void Ready()
    {
    }

    /// <summary>
    /// Removes specified child from this node when it's called.
    /// Should be called only by Free
    /// </summary>
    /// <param name="index">Index of Node to be removed</param>
    private void RemoveChildNow(int index)
    {
        Debug.Assert(index >= 0 && index < _children.Count, $"RemoveChild called on {this.GetType().Name} id {_id} with index {index} but there are only {_children.Count} elements\n");
        _children.Last()._index = index;
        _children[index]._index = -1;
        _children.RemoveAt(index);
    }

    /// <summary>
    /// Logic that happens when the node entered SceneTree
    /// Calls EnteredSceneTree first on this node then all it's children.
    /// Calls Ready() first on it's children then on this node
    /// </summary>
    internal void EnteredSceneTree()
    {
        _isInsideSceneTree = true;
        TreeEntered.EmitSignal();
        for (int i = 0; i < _children.Count; ++i)
            _children[i].EnteredSceneTree();
        Ready();
    }


    /// <summary>
    /// Updates this node ProcessModeValue and to all of it's children if neccesary
    /// </summary>
    private void UpdateTreeProcessModeValue()
    {
        UpdateProcessValue();
        for (int i = 0; i < _children.Count; ++i)
            _children[i].UpdateTreeProcessModeValue();
    }

    /// <summary>
    /// Update this node ProcessModeValue
    /// </summary>
    private void UpdateProcessValue()
    {
        if (Parent == null)
        {
            if (_processMode == ProcessModeOption.ProcessModeInherit)
                ProcessModeValue = ProcessModeOption.ProcessModePausable;
            else
                ProcessModeValue = _processMode;
        }
        else
        {
            if (_processMode == ProcessModeOption.ProcessModeInherit)
                ProcessModeValue = Parent.ProcessModeValue;
            else
                ProcessModeValue = _processMode;
        }
    }
}