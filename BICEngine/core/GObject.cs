/******************************************************************************
 *
 *  File: GObject.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Handles Signals between GObject classes.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICTypes.src;

namespace BICEngine.core;

/// <summary>
/// Base class for most classes used in the Project, handles signals between GObject classes
/// </summary>
public abstract class GObject
{
    private readonly UnorderedList<Signal> _subscribedTo = new();
    private readonly UnorderedList<Signal> _signals = new();


    /// <summary>
    /// Is true if Free() was called on this node
    /// </summary>
    public bool IsFreed { get; private set; }

    /// <summary>
    /// Dissconnects signals that have methods connected to this Node.
    /// Unsubscribes objects subscribed to this object's signals
    /// </summary>
    internal virtual void Free()
    {
        IsFreed = true;
        for (int i = 0; i < _subscribedTo.Count; ++i)
            _subscribedTo[i].Dissconnect(this);
        _subscribedTo.Clear();
        for (int i = 0; i < _signals.Count; ++i)
            _signals[i].Free();
        _signals.Clear();
    }


    /// <summary>
    /// When an object subscribes to a signal, it stores the signal in a list.
    /// It's useful for when an object is freed, it can remove its instances from the signals it was subscribed to.
    /// </summary>
    /// <param name="signal"></param>
    internal void Subscribe(Signal signal)
    {
        _subscribedTo.Add(signal);
    }


    /// <summary>
    /// Removes itself from the subscribers list.
    /// Useful when the object is freed.
    /// </summary>
    internal void Unsubscribe(Signal signal)
    {
        for (int i = _subscribedTo.Count - 1; i >= 0; --i)
            if (signal == _subscribedTo[i])
            {
                _subscribedTo.RemoveAt(i);
                break;
            }
    }

    /// <summary>
    /// Adds Signal to an internal list, used for grouping signals and Freeing them easily (see GObject.Free) 
    /// </summary>
    internal void AddSignal(Signal signal)
    {
        _signals.Add(signal);
    }

}

