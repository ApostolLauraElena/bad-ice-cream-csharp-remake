using Raylib_cs;
using System.Runtime.InteropServices;

namespace BadIceCream.src.core.systems;



/// <summary>
/// Is used by Input class
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public struct InputEvent
{
    public enum EventType : byte
    {
        Key,
        MouseButton
    }

    [FieldOffset(0)] public byte SpecialKeys;
    [FieldOffset(1)] public EventType Type;
    [FieldOffset(2)] public KeyboardKey Key;
    [FieldOffset(2)] public MouseButton MouseButton;

    public InputEvent(KeyboardKey key, byte specialKeys = 0)
    {
        Key = 0;
        Key = key;
        Type = EventType.Key;
        SpecialKeys = specialKeys;
    }
    public InputEvent(MouseButton mouseButton, byte specialKeys = 0)
    {
        MouseButton = 0;
        MouseButton = mouseButton;
        Type = EventType.MouseButton;
        SpecialKeys = specialKeys;
    }

    public static bool operator ==(InputEvent a, InputEvent b)
    {
        if (a.Type != b.Type)
            return false;
        if (a.Type == EventType.Key)
            return a.Key == b.Key && a.SpecialKeys == b.SpecialKeys;
        return a.MouseButton == b.MouseButton && a.SpecialKeys == b.SpecialKeys;

    }
    public static bool operator !=(InputEvent a, InputEvent b) => !(a == b);

    public override bool Equals(object? obj) => obj is InputEvent other && this == other;
    public override int GetHashCode()
    {
        if (Type == EventType.Key)
            return (SpecialKeys, Key).GetHashCode();
        return (SpecialKeys, MouseButton).GetHashCode();
    }
}

// NOT finished yet, for handling input for now use
// Raylib.IsKeyDown
// Raylib.IsKeyUp
// Raylib.IsKeyPressed
// Raylib.IsKeyReleased
public static class Input
{
    /*
    public const int Ctrl  = 1 << 24;
    public const int Alt   = 1 << 25;
    public const int Shift = 1 << 26;

    private static readonly Dictionary<string, InputEvent> _commands = [];
    private static readonly Queue<InputEvent> _events = [];

    private static int _specialKeys = 0;


    public static void Update()
    {
        BuildInputQueue();

    }

    public static void AddAction(string name, InputEvent action)
    {
        _commands[name] = action;
    }

    public static void RemoveAction(string name)
    {
        _commands.Remove(name);
    }

    public static void IsActionPressed(string name)
    {
        
    }

    private static void BuildInputQueue()
    {

    }
    */

}
