/******************************************************************************
 *
 *  File: Input.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Global functions for simple input and input mapping.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICTypes.src;
using Raylib_cs;
using System.Diagnostics;

namespace BICEngine.core.systems;



/// <summary>
/// Names to be used for InputMap
/// </summary>
public static partial class ActionNames
{
    public static readonly ActionName MoveLeft1 = new("move_left1");
    public static readonly ActionName MoveRight1 = new("move_right1");
    public static readonly ActionName MoveUp1 = new("move_up1");
    public static readonly ActionName MoveDown1 = new("move_down1");
    public static readonly ActionName UseIceAbility1 = new("use_ice_ability1");

    public static readonly ActionName MoveLeft2 = new("move_left2");
    public static readonly ActionName MoveRight2 = new("move_right2");
    public static readonly ActionName MoveUp2 = new("move_up2");
    public static readonly ActionName MoveDown2 = new("move_down2");
    public static readonly ActionName UseIceAbility2 = new("use_ice_ability2");
}


public enum EventType : byte
{
    Key,
    MouseButton
}


/// <summary>
/// Class used by InputMap to identify input with ActionNames
/// </summary>
public readonly struct ActionName
{
    public readonly int Value;


#if DEBUG
    public readonly string Name;
    private static readonly Dictionary<int, string> _names = [];
#endif

    public ActionName(string name)
    {
        Value = name.GetHashCode();

        #if DEBUG
            Name = name;
            if (_names.ContainsKey(Value))
            {
                if (_names[Value] != name)
                    Debug.Assert(false, "Hash collision in Input.ActionName, strings " + _names[Value] + " and " + name + " have the same hashcode");
            }
            else
            {
                _names[Value] = name;
            }
        #endif
    }

    /// <inheritdoc />
    public override int GetHashCode() => Value;
    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ActionName other && Value == other.Value;



    public static implicit operator int(ActionName id) => id.Value;

    public static bool operator ==(ActionName left, ActionName right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(ActionName left, ActionName right)
    {
        return !(left == right);
    }
}


/// <summary>
/// Contains the state of a single input (for example if key W is pressed)
/// </summary>
public struct InputEvent
{
    public readonly bool Pressed;
    public readonly EventType Type;

    // used to store if this InputEvent needs any combination of ctrl/alt/shift to be pressed
    // needed only for InputMap
    public readonly byte AdditionalOptions; 

    public readonly KeyboardKey Key;
    public readonly MouseButton MouseButton;


    /// <summary>
    /// Init InputEvent state
    /// </summary>
    /// <param name="key">Which key is part of the event</param>
    /// <param name="pressed">If the event was pressed or released</param>
    /// <param name="additionalOptions">This is used for InputMap, maps the CTRL, ALT and SHIFT keys, can be set using a bitwise operator like (InputMap.Ctrl | InputMap.Shift) for example</param>
    public InputEvent(KeyboardKey key, bool pressed = true, byte additionalOptions = 0)
    {
        Key = 0;
        Key = key;
        Type = EventType.Key;
        Pressed = pressed;
        AdditionalOptions = additionalOptions;
    }

    /// <summary>
    /// Init InputEvent state
    /// </summary>
    /// <param name="mouseButton">Which mouseButton is part of the event</param>
    /// <param name="pressed">If the event was pressed or released</param>
    /// <param name="additionalOptions">This is used for InputMap, maps the CTRL, ALT and SHIFT keys, can be set using a bitwise operator like (InputMap.Ctrl | InputMap.Shift) for example</param>

    public InputEvent(MouseButton mouseButton, bool pressed = true, byte additionalOptions = 0)
    {
        MouseButton = 0;
        MouseButton = mouseButton;
        Type = EventType.MouseButton;
        Pressed = pressed;
        AdditionalOptions = additionalOptions;
    }

    public static bool operator ==(InputEvent a, InputEvent b)
    {
        if (a.Type != b.Type)
            return false;
        if (a.Type == EventType.Key)
            return a.Key == b.Key;
        return a.MouseButton == b.MouseButton;

    }
    public static bool operator !=(InputEvent a, InputEvent b) => !(a == b);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is InputEvent other && this == other;
    /// <inheritdoc />
    public override int GetHashCode()
    {
        if (Type == EventType.Key)
            return Key.GetHashCode();
        return MouseButton.GetHashCode();
    }

    /// <summary>
    /// Checks if the Event is pressed
    /// </summary>
    /// <returns>Returns if the Event is pressed</returns>
    public bool IsPressed()
    {
        return Pressed;
    }

    /// <summary>
    /// Checks if the Event is released
    /// </summary>
    /// <returns>Returns if the Event is released</returns>
    public bool IsReleased()
    {
        return !Pressed;
    }

    /// <summary>
    /// Checks if this event represent a specific key being pressed
    /// </summary>
    /// <param name="key">The key checked to be pressed</param>
    /// <returns>Returns true if this event represents the param  key being pressed</returns>
    public bool IsKeyPressed(KeyboardKey key)
    {
        return (Pressed && Type == EventType.Key && key == Key);
    }

    /// <summary>
    /// Checks if this event represent a specific mouseButton being pressed
    /// </summary>
    /// <param name="mouseButton">The mouseButton checked to be pressed</param>
    /// <returns>Returns true if this event represents the param  mouseButton being pressed</returns>
    public bool IsMouseButtonPressed(MouseButton mouseButton)
    {
        return (Pressed && Type == EventType.MouseButton && MouseButton == mouseButton);
    }

    /// <summary>
    /// Checks if this event represent a specific key being released
    /// </summary>
    /// <param name="key">The key checked to be released</param>
    /// <returns>Returns true if this event represents the param key being released</returns>
    public bool IsKeyReleased(KeyboardKey key)
    {
        return (!Pressed && Type == EventType.Key && key == Key);
    }

    /// <summary>
    /// Checks if this event represent a specific mouseButton being released
    /// </summary>
    /// <param name="mouseButton">The mouseButton checked to be released</param>
    /// <returns>Returns true if this event represents the param  mouseButton being released</returns>
    public bool IsMouseButtonReleased(MouseButton mouseButton)
    {
        return (!Pressed && Type == EventType.MouseButton && MouseButton == mouseButton);
    }

    /// <summary>
    /// Checks if this event represent a specific Action being pressed
    /// </summary>
    /// <param name="name">The Action checked to be pressed</param>
    /// <returns>Returns true if this event represents the param name being pressed</returns>
    public bool IsActionPressed(ActionName name)
    {
        return InputMap.IsActionPressed(name, this);
    }

    /// <summary>
    /// Checks if this event represent a specific Action being released
    /// </summary>
    /// <param name="name">The Action checked to be released</param>
    /// <returns>Returns true if this event represents the param name being released</returns>
    public bool IsActionReleased(ActionName name)
    {
        return InputMap.IsActionReleased(name, this);
    }
}


/// <summary>
/// Maps an ActionName to one or multiple InputEvents
/// </summary>
public static class InputMap
{
    public const byte Ctrl = 1;
    public const byte Alt = 1 << 1;
    public const byte Shift = 1 << 2;

    private static byte _additionalOptions = 0;

    private static readonly Dictionary<ActionName, List<InputEvent>> _commands = [];

    /// <summary>
    /// Updates InputMap State
    /// </summary>
    internal static void Update()
    {
        UpdateAdditionalOptions();
    }

    /// <summary>
    /// Updates additionalOptions state by checking if ALT, CTRL and SHIFT were being pressed
    /// </summary>
    internal static void UpdateAdditionalOptions()
    {
        _additionalOptions = 0;
        if (Raylib.IsKeyDown(KeyboardKey.LeftAlt) || Raylib.IsKeyDown(KeyboardKey.RightAlt))
            _additionalOptions |= Alt;
        if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl))
            _additionalOptions |= Ctrl;
        if (Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.RightShift))
            _additionalOptions |= Shift;
    }

    /// <summary>
    /// Adds an InputEvent to a new ActionName or an existing one.
    /// </summary>
    /// <param name="name">name that represents the specified Input</param>
    /// <param name="action">Input mapped to the name</param>
    public static void AddAction(ActionName name, InputEvent action)
    {
        if (_commands.ContainsKey(name))
            _commands[name].Add(action);
        else
            _commands[name] = [action];
    }

    /// <summary>
    /// Removes the action from InputMap
    /// </summary>
    /// <param name="name">Action with specified name to be removed</param>
    public static void RemoveAction(ActionName name)
    {
        _commands.Remove(name);
    }


    /// <summary>
    /// Checks if the action is being pressed
    /// </summary>
    /// <param name="name">Action which is being pressed</param>
    /// <param name="iEvent">An Event state</param>
    /// <returns>Returns true if iEvent is pressed and if it matches an event part of the action, false otherwise</returns>
    public static bool IsActionPressed(ActionName name, InputEvent iEvent)
    {
        if (_commands.ContainsKey(name))
        {
            if (iEvent.Pressed)
            {
                foreach (InputEvent e in _commands[name])
                    if (iEvent == e && (iEvent.AdditionalOptions | _additionalOptions) == _additionalOptions)
                        return true;
            }
        }
        return false;
    }


    /// <summary>
    /// Checks if the action is being Released
    /// </summary>
    /// <param name="name">Action which is being released</param>
    /// <param name="iEvent">An Event state</param>
    /// <returns>Returns true if iEvent is released and if it matches an event part of the action, false otherwise</returns>
    public static bool IsActionReleased(ActionName name, InputEvent iEvent)
    {
        if (!iEvent.Pressed)
        {
            foreach (InputEvent e in _commands[name])
                if (iEvent == e)
                    return true;
        }
        return false;
    }
}


/// <summary>
/// Handles General Input checks and an inputQueue of events that will be passed to a viewport automatically
/// </summary>
internal static class Input
{

    private const int _mouseButtonsNr = 7; // 0-6 inclusive
    private static readonly Queue<InputEvent> _events = [];
    private static Queue<InputEvent> _cacheEvents = [];
    private static readonly UnorderedList<InputEvent> _eventsDown = [];


    /// <summary>
    /// Checks if action was pressed this frame
    /// </summary>
    /// <param name="name">ActionName state to be checked</param>
    /// <returns>true if the action was pressed this frame</returns>
    public static bool IsActionJustPressed(ActionName name)
    {
        foreach (InputEvent e in _cacheEvents)
            if (InputMap.IsActionPressed(name, e))
                return true;
        return false;
    }

    /// <summary>
    /// Checks if action was released this frame
    /// </summary>
    /// <param name="name">ActionName state to be checked</param>
    /// <returns>true if the action was released this frame</returns>
    public static bool IsActionJustReleased(ActionName name)
    {
        foreach (InputEvent e in _cacheEvents)
            if (InputMap.IsActionReleased(name, e))
                return true;
        return false;
    }

    /// <summary>
    /// Checks if action is pressed (always returns true if the action is pressed,
    /// if it's wanted only once per release, check IsActionJustPressed)
    /// </summary>
    /// <param name="name">ActionName state to be checked</param>
    /// <returns>true if the action is pressed</returns>
    public static bool IsActionPressed(ActionName name)
    {
        foreach (InputEvent e in _eventsDown)
            if (InputMap.IsActionPressed(name, e))
                return true;
        return false;
    }

    /// <summary>
    /// Checks if action is released (always returns true if the action is released,
    /// if it's wanted only once per release, check IsActionJustReleased)
    /// </summary>
    /// <param name="name">ActionName state to be checked</param>
    /// <returns>true if the action is released</returns>
    public static bool IsActionReleased(ActionName name)
    {
        return !IsActionPressed(name);
    }


    /// <summary>
    /// Checks if key is down
    /// </summary>
    /// <param name="key">KeyboardKey state to be checked</param>
    /// <returns>true if the key is down</returns>
    public static bool IsKeyDown(KeyboardKey key)
    {
        return Raylib.IsKeyDown(key);
    }

    /// <summary>
    /// Checks if key is up
    /// </summary>
    /// <param name="key">KeyboardKey state to be checked</param>
    /// <returns>true if the key is up</returns>
    public static bool IsKeyUp(KeyboardKey key)
    {
        return Raylib.IsKeyUp(key);
    }

    /// <summary>
    /// Checks if key is pressed
    /// </summary>
    /// <param name="key">KeyboardKey state to be checked</param>
    /// <returns>true if the key is pressed</returns>
    public static bool IsKeyPressed(KeyboardKey key)
    {
        return Raylib.IsKeyPressed(key);
    }

    /// <summary>
    /// Checks if key is released
    /// </summary>
    /// <param name="key">KeyboardKey state to be checked</param>
    /// <returns>true if the key is released</returns>
    public static bool IsKeyReleased(KeyboardKey key)
    {
        return Raylib.IsKeyReleased(key);
    }


    /// <summary>
    /// Checks if mouse button is pressed
    /// </summary>
    /// <param name="mouseButton">MouseButton state to be checked</param>
    /// <returns>true if the mouse button is pressed</returns>
    public static bool IsMouseButtonPressed(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonPressed(mouseButton);
    }


    /// <summary>
    /// Checks if mouse button is released
    /// </summary>
    /// <param name="mouseButton">MouseButton state to be checked</param>
    /// <returns>true if the mouse button is released</returns>
    public static bool IsMouseButtonReleased(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonReleased(mouseButton);
    }


    /// <summary>
    /// Checks if mouse button is up
    /// </summary>
    /// <param name="mouseButton">MouseButton state to be checked</param>
    /// <returns>true if the mouse button is up</returns>
    public static bool IsMouseButtonUp(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonUp(mouseButton);
    }


    /// <summary>
    /// Checks if mouse button is down
    /// </summary>
    /// <param name="mouseButton">MouseButton state to be checked</param>
    /// <returns>true if the mouse button is down</returns>
    public static bool IsMouseButtonDown(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonDown(mouseButton);
    }


    /// <summary>
    /// Get next input from _events Queue
    /// </summary>
    /// <returns>next input from _events Queue, null if the queue is empty</returns>
    internal static InputEvent? GetInputEvent()
    {
        if (_events.Count > 0)
        {
            InputEvent iEvent = _events.First();
            _events.Dequeue();
            return iEvent;
        }
        return null;
    }


    /// <summary>
    /// Update Input state
    /// </summary>
    internal static void Update()
    {
        Debug.Assert(_events.Count == 0, "Error, file Input.cs, at the start of Input.Update _events should be empty\n");
        InputMap.Update();
        BuildInputQueue();
    }


    /// <summary>
    /// Builds the entire InputQueue
    /// </summary>
    private static void BuildInputQueue()
    {
        BuildKeyAndMouseInputQueue();
        _cacheEvents = new(_events);
    }


    /// <summary>
    /// Builds Key and Mouse Input Queue
    /// </summary>
    private static void BuildKeyAndMouseInputQueue()
    {
        // Build Key and MouseButton Released events
        for (int i = _eventsDown.Count - 1; i >= 0; --i)
        {
            switch (_eventsDown[i].Type)
            {
                case EventType.Key:
                    if (Raylib.IsKeyUp(((KeyboardKey)_eventsDown[i].Key)))
                    {
                        _events.Enqueue(new InputEvent((KeyboardKey)_eventsDown[i].Key, false));
                        _eventsDown.RemoveAt(i);
                    }
                    break;
                case EventType.MouseButton:
                    if (Raylib.IsMouseButtonUp(((MouseButton)_eventsDown[i].Key)))
                    {
                        _events.Enqueue(new InputEvent((MouseButton)_eventsDown[i].Key, false));
                        _eventsDown.RemoveAt(i);
                    }
                    break;
            }
        }

        // Build Key Pressed events
        int keyPressed = Raylib.GetKeyPressed();
        while (keyPressed != 0)
        {
            _eventsDown.Add(new InputEvent((KeyboardKey)keyPressed, true));
            _events.Enqueue(new InputEvent((KeyboardKey)keyPressed, true));
            keyPressed = Raylib.GetKeyPressed();
        }

        // Build MouseButton Pressed events
        for (int i = 0; i < _mouseButtonsNr; ++i)
        {
            MouseButton mButton = (MouseButton)i;
            if (Raylib.IsMouseButtonPressed(mButton))
            {
                _events.Enqueue(new InputEvent(mButton, true));
                _eventsDown.Add(new InputEvent(mButton, true));
            }
        }
    }
}
