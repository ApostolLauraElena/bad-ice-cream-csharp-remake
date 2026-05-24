/******************************************************************************
 *
 *  File: BaseButton.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Base class for different types of buttons.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core.systems;
using BICTypes.src;
using Raylib_cs;

namespace BICEngine.core.controls;

/// <summary>
/// BaseButton is an abstract base class for GUI buttons. It doesn't display anything by itself.
/// </summary>
public abstract class BaseButton : Control
{
    public enum ActionModeOption
    {
        ButtonRelease,
        ButtonPress
    }

    public enum ButtonStateOption
    {
        Normal,
        Hover,
        Press,
        Disabled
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
    private bool _isPressed = false;
    private bool _isMouseOverControl = false;

    public BaseButton(Game game) : base(game)
    {
        ButtonDown = new(this);
        ButtonUp = new(this);
        Pressed = new(this);
        Toggled = new(this);
    }

    public byte ButtonMask { get; set; } = MouseLeft;

    /// <summary>
    /// Useful only when IsToggleModeActive is set to true.
    /// Shows if the button is pressed down.
    /// </summary>
    public bool IsPressed
    {
        get => _isPressed;
        internal set
        {
            if (value == _isPressed)
                return;
            if (value == true)
                ButtonDown.EmitSignal();
            else
                ButtonUp.EmitSignal();

            _isPressed = value;

        }
    }

    public bool IsDisabled { get; set; } = false;

    public bool IsToggleModeActive { get; set; } = false;

    public ButtonStateOption State { get; set; } = ButtonStateOption.Normal;

    public ButtonGroup? ButtonGroup {
        get => _buttonGroup; 
        set
        {
            _buttonGroup = value;
            _buttonGroup?.AddButton(this);
        }
    }

    public void Toggle(bool isToggled)
    {
        if (IsToggleModeActive)
        {
            Toggled.EmitSignal(isToggled);
            IsPressed = isToggled;
        }
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        HandleBehaviour();
    }


    /// <summary>
    /// Handles Mouse States and emitting Signals
    /// </summary>
    private void HandleBehaviour()
    {
        if (!Visible)
            return;
        _isMouseOverControl = IsMouseOverControl();
        if (IsDisabled)
        {
            State = ButtonStateOption.Disabled;
            return;
        }
        else
        {
            if (State == ButtonStateOption.Disabled)
                State = ButtonStateOption.Normal;
        }

        switch(State)
        {
            case ButtonStateOption.Press:
                HandlePressState();
                break;
            case ButtonStateOption.Normal:
                HandleNormalState();
                break;
            case ButtonStateOption.Hover:
                HandleHoverState();
                break;
        }
    }

    private void HandlePressState()
    {
        if (Input.IsMouseButtonReleased(MouseButton.Left))
        {
            if (_isMouseOverControl)
            {
                Pressed.EmitSignal();
                Toggle(!IsPressed);

                if (IsToggleModeActive && IsPressed)
                    return;
                
                State = ButtonStateOption.Hover;
            }
            else
            {
                if (IsToggleModeActive && IsPressed)
                    return;
                State = ButtonStateOption.Normal;
            }
        }
    }

    private void HandleHoverState()
    {
        if (_isMouseOverControl)
        {
            if (Input.IsMouseButtonPressed(MouseButton.Left))
            {
                State = ButtonStateOption.Press;
                if (!IsToggleModeActive)
                    IsPressed = true;
            }
        }
        else
        {
            State = ButtonStateOption.Normal;
        }
    }

    private void HandleNormalState()
    {
        if (_isMouseOverControl)
            State = ButtonStateOption.Hover;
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
        button.Pressed.ConnectSignal(this, () => OnButtonPressed(button));
    }

    public void OnButtonPressed(BaseButton button)
    {
        if (button is Button btn)
            Console.WriteLine(btn.Label.Text);
        if (_activeButton != button && Node.IsValid(ref _activeButton)) {
            _activeButton!.Toggle(false);
            _activeButton!.State = BaseButton.ButtonStateOption.Normal;
        }

        _activeButton = button;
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