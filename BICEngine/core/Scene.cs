/******************************************************************************
 *
 *  File: Scene.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Initializer for a scene (a tree of nodes).
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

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
