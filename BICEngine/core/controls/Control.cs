using BICEngine.core.systems;

namespace BICEngine.core.controls;
public class Control : CanvasItem
{

    public Control(Game game) : base(game)
    {

    }

    internal bool GUIInput(InputEvent iEvent)
    {
        return false;
    }
}
