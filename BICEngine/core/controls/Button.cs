namespace BICEngine.core.controls;


/// <summary>
/// Button is the standard themed button. 
/// It can contain text and an icon, and it will display them according to the current Theme.
/// </summary>
public class Button : BaseButton
{

    public enum IconAlignmentOption
    {
        TopLeft,
        TopMid,
        TopRight,
        MidLeft,
        Centered,
        MidRight,
        BottomLeft,
        BottomMid,
        BottomRight
    }


    public Button(Game game) : base(game)
    {

    }

    public IconAlignmentOption IconAlignment { get; set; } = IconAlignmentOption.TopLeft;
    //public bool IsIconExpanded {get; set;} = false;

}
