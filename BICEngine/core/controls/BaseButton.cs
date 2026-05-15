
using BICTypes.src;

namespace BICEngine.core.controls;

/// <summary>
/// BaseButton is an abstract base class for GUI buttons. It doesn't display anything by itself.
/// </summary>
public abstract class BaseButton : Control
{
    enum ActionModeOption
    {
        ButtonRelease,
        ButtonPress
    }

    public static readonly byte MouseLeft = 1 << 0;
    public static readonly byte MouseRight = 1 << 1;
    public static readonly byte MouseMiddle = 1 << 2;


    /// <summary>
    /// Emitted when button starts being held down.
    /// </summary>
    public readonly Signal ButtonDown;

    /// <summary>
    /// Emitted when the button stops being held down.
    /// </summary>
    public readonly Signal ButtonUp;

    /// <summary>
    /// Emitted when the button is toggled or pressed.
    /// This is on ButtonDown if ActionMode is ActionModeOption.ButtonPress and on ButtonUp otherwise.
    /// If you need to know the button's pressed state (and toggle_mode is active), use toggled instead.
    /// </summary>
    public readonly Signal Pressed;

    /// <summary>
    /// Emitted when the button was just toggled between pressed and normal states (only if toggle_mode is active). 
    /// The new state is contained in the toggled_on argument.
    /// </summary>
    public readonly Signal Toggled;

    private ButtonGroup? _buttonGroup;

    public BaseButton(Game game) : base(game)
    {
        ButtonDown = new(this);
        ButtonUp = new(this);
        Pressed = new(this);
        Toggled = new(this);
    }

    public byte ButtonMask { get; set; } = MouseLeft;

    public bool IsPressed { get; internal set; } = false;
    public bool IsKeepPressedOutside { get; set; } = false;

    public ButtonGroup? ButtonGroup {
        get => _buttonGroup; 
        set
        {
            _buttonGroup = value;
            _buttonGroup?.AddButton(this);
        }
    }


    public void Press()
    {

    }
}



/// <summary>
/// A group of buttons that doesn't allow more than one button to be pressed at a time.
/// </summary>
public class ButtonGroup : GObject
{
    private readonly UnorderedList<BaseButton> _group = [];

    private BaseButton? _activeButton;


    public void AddButton(BaseButton button)
    {
        if (_group.Contains(button))
            return;
        _group.Add(button);
        button.Pressed.ConnectSignal(this, (args) => OnButtonPressed(button));
    }

    public void OnButtonPressed(BaseButton button)
    {
        if (_activeButton != button && Node.IsValid(ref _activeButton))
            _activeButton!.IsPressed = false;

        _activeButton = button;
        button.Press();
    }

    public void RemoveButton(BaseButton button)
    {
        if (button == _activeButton)
            _activeButton = null;
        for(int i = 0; i < _group.Count; ++i)
            if (_group[i] == button)
                _group.RemoveAt(i);
    }

}