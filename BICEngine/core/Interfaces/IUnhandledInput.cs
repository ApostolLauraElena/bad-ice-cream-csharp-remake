using BICEngine.core.systems;

namespace BICEngine.core.Interfaces;

public interface IUnhandledInput
{
    public bool UnhandledInput(InputEvent iEvent);
}
