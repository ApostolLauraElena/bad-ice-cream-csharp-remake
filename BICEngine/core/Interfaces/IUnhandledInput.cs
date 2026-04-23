using BICEngine.core.systems;

namespace BICEngine.core.interfaces;

/// <summary>
/// Interface for classes who want to handle 'unhandled input'.
/// 'Unhandled input' is input which wasn't consumed by other classes. (like UI elemnets or other nodes
/// that consume input)
/// </summary>
public interface IUnhandledInput
{
    /// <summary>
    /// Handles 'unhandled input'.
    /// 'Unhandled input' is input which wasn't consumed by other classes. (like UI elemnets or other nodes
    /// that consume input)
    /// </summary>
    /// <param name="iEvent">Event to be handled</param>
    /// <returns>true if the input was consumed, false otherwise.</returns>
    public bool UnhandledInput(InputEvent iEvent);
}
