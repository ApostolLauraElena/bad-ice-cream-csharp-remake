/******************************************************************************
 *
 *  File: CanvasItem.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Base class for everything that is drawn on screen.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.render;
using Raylib_cs;

namespace BICEngine.core;


/// <summary>
/// Inherits Node
/// Inherited by Classes that need to draw on screen.
/// </summary>
public abstract class CanvasItem : Node
{
    /// <summary>
    /// Emitted when the _visibleValue changes, has 1 parameter, the new visibleValue
    /// </summary>
    public readonly Signal VisibilityChanged;

    // this value is added to ZIndex getter if TopLevel is true
    private const int _topLevelPower = 1000000000;

    private bool _visible;
    private bool _visibleValue;
    private int _zIndex;

    /// <summary>
    /// Init CanvasItem
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    public CanvasItem(Game game) : base(game)
    {
        VisibilityChanged = new(this);

        _visible = true;
        VisibleValue = true;
        ZIndex = 0;
    }

    /// <summary>
    /// If it's set to true, the ZIndex will have it's value incremented by _topLevelPower.
    /// Zindex is capped at _topLevelPower without TopLevel true so it works as intended
    /// </summary>
    public bool TopLevel { get; set; }


    public Color Tint { get; set; } = Color.White;


    /// <summary>
    /// Propriety that handles Visibility for current node and it's children when it's modified
    /// </summary>
    public bool Visible
    {
        get => _visible;
        set 
        {
            if (_visible == value)
                return;
            _visible = value;
            if (value == false)
                VisibleValue = false;
            else {
                if (Parent is CanvasItem parent)
                    VisibleValue = parent.VisibleValue;
                else
                    VisibleValue = true;
            }
            VisibilityUpdate();
        }
    }

    /// <summary>
    /// Actual Visibility value for current node.
    /// If an ancestor of this node has Visible set to false, this node will have VisibleValue to false.
    /// (that happens only if all ancestors until the ancestor with Visible = false are CanvasItem)
    /// Otherwise, VisibleValue will be the same as Visible for this node
    /// </summary>
    public bool VisibleValue {
        get => _visibleValue;
        set
        {
            if (_visibleValue == value)
                return;
            _visibleValue = value;
            VisibilityChanged.EmitSignal(_visibleValue);
        }
    }

    /// <summary>
    /// Represents the order in which Nodes are drawn.
    /// Nodes with higher ZIndex are drawn later.
    /// </summary>
    public int ZIndex {
        get => TopLevel ? _zIndex + _topLevelPower : _zIndex;
        set
        {
            _zIndex = Math.Clamp(value, -_topLevelPower, _topLevelPower - 1);
            OnZIndexChanged();
        }
    }


    // TODO: add this functionality later if needed
    // bool show_behind_parent;




    /// <summary>
    /// This method should be implemented by nodes who want to be part of Ysort
    /// </summary>
    public virtual int GetYSortValue()
    {
        return 0;
    }


    public virtual void OnZIndexChanged()
    {

    }


    /// <summary>
    /// If the CanvasItem can draw on screen, it calls Draw function.
    /// </summary>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    internal virtual void InvokeDraw(Painter painter)
    {
        if (VisibleValue)
        {
            painter.InitParams(ZIndex, 0);
            Draw(painter);
        }
    }

    /// <summary>
    /// Draws something on screen at the end of Frame.
    /// This function only Saves the Data that is supposed to be drawn.
    /// The Drawing is executed by Viewport2D in a separated thread.
    /// </summary>
    /// <param name="painter">Class that saves drawing data in a struct to be drawn later</param>
    protected virtual void Draw(Painter painter)
    {

    }

    /// <summary>
    /// Update VisibleValue Propriety of the entire subTree when Visible is changed
    /// </summary>
    private void VisibilityUpdate()
    {
        for(int i = 0; i < _children.Count; ++i)
        {
            if (_children[i] is CanvasItem canvasChild)
            {
                if (VisibleValue == false)
                    canvasChild.VisibleValue = false;
                else
                    canvasChild.VisibleValue = canvasChild.Visible;
                canvasChild.VisibilityUpdate();
            }
        }
    }


}
