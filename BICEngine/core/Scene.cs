namespace BICEngine.core;

/// <summary>
/// Interface for creating a class that can create a scene
/// </summary>
public interface IScene
{
    /// <summary>
    /// Creates a scene, a scene is a main node with children and have some predefined values already set
    /// </summary>
    /// <param name="game">reference to the game this node is part off</param>
    /// <returns>Returns the root node of the scene</returns>
    public Node CreateScene(Game game);
}
