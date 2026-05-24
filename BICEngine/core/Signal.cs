/******************************************************************************
 *
 *  File: Signal.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Observer Pattern, let's objects emit and connect to signals.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICTypes.src;

namespace BICEngine.core;


/// <summary>
/// An event driven communication class that connects observers to subjects without direct coupling 
/// When creating a Signal for a class of yours, the signal needs to be created like
/// Signal SignalName = new(this);
/// </summary>
public class Signal
{
    private readonly Dictionary<GObject, UnorderedList<Action<object[]>>> _connections = [];
    private readonly Dictionary<GObject, UnorderedList<Action>> _connectionsNoParams = [];

    /// <summary>
    /// Init Signal
    /// </summary>
    /// <param name="gObject">The object that creates and owns this signal, used to automate memory cleanup and disconnection</param>
    public Signal(GObject gObject)
    {
        gObject.AddSignal(this);
    }

    /// <summary>
    /// Pairs a callback to this signal to be called when the signal is emmited (see EmitSignal)
    /// </summary>
    /// <param name="obj">Object of the function connected</param>
    /// <param name="action">Function called when signal is emited, needs parameters</param>
    public void ConnectSignal(GObject obj, Action<object[]> action)
    {
        if (!_connections.TryGetValue(obj, out UnorderedList<Action<object[]>>? connection))
        {
            connection = new();
            _connections[obj] = connection;
            obj.Subscribe(this);
        }
        connection.Add(action);
    }

    /// <summary>
    /// Pairs a callback to this signal to be called when the signal is emmited (see EmitSignal)
    /// </summary>
    /// <param name="obj">Object of the function connected</param>
    /// <param name="action">Function called when signal is emited, doesn't need parameters</param>
    public void ConnectSignal(GObject obj, Action action)
    {
        if (!_connectionsNoParams.TryGetValue(obj, out UnorderedList<Action>? connection))
        {
            connection = new();
            _connectionsNoParams[obj] = connection;
            obj.Subscribe(this);
        }
        connection.Add(action);
    }

    /// <summary>
    /// Calls all the functions it is connected to (see ConnectSignal)
    /// </summary>
    /// <param name="args">Parameters needed for the functions connected</param>
    public void EmitSignal(params object[] args)
    {
        foreach (var connection in _connections.Values)
        {
            for (int i = connection.Count - 1; i >= 0; --i)
            {
                connection[i](args);
            }
        }
        EmitSignal();
    }

    /// <summary>
    /// Calls all the functions it is connected to (see ConnectSignal)
    /// </summary>
    public void EmitSignal()
    {
        foreach (var connection in _connectionsNoParams.Values)
        {
            for (int i = connection.Count - 1; i >= 0; --i)
            {
                connection[i]();
            }
        }
    }

    /// <summary>
    /// Disconnects all the functions of a particular object connected to this signal 
    /// </summary>
    public void Dissconnect(GObject obj)
    {
        _connections.Remove(obj);
        _connectionsNoParams.Remove(obj);
    }

    /// <summary>
    /// This method is called when the Object that owns this signal is Freed.
    /// It unsubscribes all the objects that were connected to this signal.
    /// </summary>
    public void Free()
    {
        foreach (var gObject in _connections.Keys)
            gObject.Unsubscribe(this);
        foreach (var gObject in _connectionsNoParams.Keys)
            gObject.Unsubscribe(this);
        _connections.Clear();
        _connectionsNoParams.Clear();
    }
}
