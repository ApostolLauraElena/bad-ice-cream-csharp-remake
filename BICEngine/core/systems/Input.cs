using BICTypes.src;
using Raylib_cs;
using System.Diagnostics;

namespace BICEngine.core.systems;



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

    public override int GetHashCode() => Value;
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


public struct InputEvent
{
    public readonly bool Pressed;
    public readonly EventType Type;

    // used to store if this InputEvent needs any combination of ctrl/alt/shift to be pressed
    // needed only for InputMap
    public readonly byte AdditionalOptions; 

    public readonly KeyboardKey Key;
    public readonly MouseButton MouseButton;


    public InputEvent(KeyboardKey key, bool pressed = true, byte additionalOptions = 0)
    {
        Key = 0;
        Key = key;
        Type = EventType.Key;
        Pressed = pressed;
        AdditionalOptions = additionalOptions;
    }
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

    public override bool Equals(object? obj) => obj is InputEvent other && this == other;
    public override int GetHashCode()
    {
        if (Type == EventType.Key)
            return Key.GetHashCode();
        return MouseButton.GetHashCode();
    }

    public bool IsPressed()
    {
        return Pressed;
    }

    public bool IsReleased()
    {
        return !Pressed;
    }

    public bool IsKeyPressed(KeyboardKey key)
    {
        return (Pressed && Type == EventType.Key && key == Key);
    }

    public bool IsMouseButtonPressed(MouseButton mouseButton)
    {
        return (Pressed && Type == EventType.MouseButton && MouseButton == mouseButton);
    }

    public bool IsKeyReleased(KeyboardKey key)
    {
        return (!Pressed && Type == EventType.Key && key == Key);
    }

    public bool IsMouseButtonReleased(MouseButton mouseButton)
    {
        return (!Pressed && Type == EventType.MouseButton && MouseButton == mouseButton);
    }

    public bool IsActionPressed(ActionName name)
    {
        return InputMap.IsActionPressed(name, this);
    }

    public bool IsActionReleased(ActionName name)
    {
        return InputMap.IsActionReleased(name, this);
    }
}


public static class InputMap
{
    public const byte Ctrl = 1;
    public const byte Alt = 1 << 1;
    public const byte Shift = 1 << 2;

    private static byte _additionalOptions = 0;

    private static readonly Dictionary<ActionName, List<InputEvent>> _commands = [];


    internal static void Update()
    {
        UpdateAdditionalOptions();
    }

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

    public static void AddAction(ActionName name, InputEvent action)
    {
        if (_commands.ContainsKey(name))
            _commands[name].Add(action);
        else
            _commands[name] = [action];
    }

    public static void RemoveAction(ActionName name)
    {
        _commands.Remove(name);
    }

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


internal static class Input
{

    private const int _mouseButtonsNr = 7; // 0-6 inclusive
    private static readonly Queue<InputEvent> _events = [];
    private static Queue<InputEvent> _cacheEvents = [];
    private static readonly UnorderedList<InputEvent> _eventsDown = [];


    public static bool IsActionJustPressed(ActionName name)
    {
        foreach (InputEvent e in _cacheEvents)
            if (InputMap.IsActionPressed(name, e))
                return true;
        return false;
    }

    public static bool IsActionJustReleased(ActionName name)
    {
        foreach (InputEvent e in _cacheEvents)
            if (InputMap.IsActionReleased(name, e))
                return true;
        return false;
    }

    public static bool IsActionPressed(ActionName name)
    {
        foreach (InputEvent e in _eventsDown)
            if (InputMap.IsActionPressed(name, e))
                return true;
        return false;
    }

    public static bool IsActionReleased(ActionName name)
    {
        return !IsActionPressed(name);
    }


    public static bool IsKeyDown(KeyboardKey key)
    {
        return Raylib.IsKeyDown(key);
    }

    public static bool IsKeyUp(KeyboardKey key)
    {
        return Raylib.IsKeyUp(key);
    }

    public static bool IsKeyPressed(KeyboardKey key)
    {
        return Raylib.IsKeyPressed(key);
    }

    public static bool IsKeyReleased(KeyboardKey key)
    {
        return Raylib.IsKeyReleased(key);
    }

    public static bool IsMouseButtonPressed(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonPressed(mouseButton);
    }

    public static bool IsMouseButtonReleased(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonReleased(mouseButton);
    }

    public static bool IsMouseButtonUp(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonUp(mouseButton);
    }

    public static bool IsMouseButtonDown(MouseButton mouseButton)
    {
        return Raylib.IsMouseButtonDown(mouseButton);
    }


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


    internal static void Update()
    {
        Debug.Assert(_events.Count == 0, "Error, file Input.cs, at the start of Input.Update _events should be empty\n");
        InputMap.Update();
        BuildInputQueue();
    }

    private static void BuildInputQueue()
    {
        BuildKeyAndMouseInputQueue();
        _cacheEvents = new(_events);
    }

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
        //Console.WriteLine($"YES {_events.Count}\n");
    }
}
