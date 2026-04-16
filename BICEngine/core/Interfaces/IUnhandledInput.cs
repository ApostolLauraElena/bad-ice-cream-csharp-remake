using BICEngine.core.systems;

namespace BICEngine.core.interfaces;

public interface IUnhandledInput
{
    public bool UnhandledInput(InputEvent iEvent);
}
