/******************************************************************************
 *
 *  File: Map.cs
 *  Copyright: 2026, Apostol Laura-Elena, etc...
 *  Description: Builds a grid navigation map with directions toward players.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.fruits;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.src.map;

/// <summary>
/// Map used by enemies and fruits to know how to get to players or away from them.
/// </summary>
public class Map : Node
{
    private readonly Grid _grid;
    private readonly Vector2[,] _map;

    private readonly Vector2 _visited = new(-2.0f, -2.0f);
    private readonly Vector2 _notVisited = new(-1.0f, -1.0f);

    private readonly Vector2[] _directions =
    {
        new(1.0f, 0.0f),
        new(0.0f, 1.0f),
        new(-1.0f, 0.0f),
        new(0.0f, -1.0f)
    };

    private int _updatesPerSecond = 0;
    private float _elapsedTime = 0.0f;

    /// <summary>
    /// Initializes the navigation map for the provided grid.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="grid">Grid used for player lookup and obstacle checks.</param>
    /// <param name="updatesPerSecond">How often the direction map refreshes.</param>
    public Map(Game game, Grid grid, int updatesPerSecond = 5) : base(game)
    {
        _grid = grid;
        _map = new Vector2[grid.Width, grid.Height];
        Width = grid.Width;
        Height = grid.Height;
        _updatesPerSecond = Math.Max(1, updatesPerSecond);
        ResetMap();
    }

    /// <summary>
    /// Width of the tracked grid in cells.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Height of the tracked grid in cells.
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Refreshes the navigation map at the configured rate.
    /// </summary>
    /// <param name="delta">Elapsed time since the previous frame.</param>
    public override void Update(float delta)
    {
        base.Update(delta);
        _elapsedTime += delta;

        if (_elapsedTime * _updatesPerSecond >= 1.0f)
        {
            _elapsedTime -= 1.0f / _updatesPerSecond;
            GenerateMap();
        }
    }

    /// <summary>
    /// Returns the raw direction matrix for debugging or visualization.
    /// </summary>
    /// <returns>The navigation matrix indexed by x, then y.</returns>
    public Vector2[,] GetMap()
    {
        return _map;
    }

    /// <summary>
    /// Finds all player cells currently registered on Grid layer 2.
    /// </summary>
    /// <returns>A queue seeded with each player position and a zero direction.</returns>
    public Queue<(Vector2, Vector2)> FindPlayersPositions()
    {
        Queue<(Vector2, Vector2)> positions = [];

        for (int x = 0; x < Width; ++x)
        {
            for (int y = 0; y < Height; ++y)
            {
                if (_grid.GetLayer2Node(x, y) is Player)
                    positions.Enqueue((new(x, y), Vector2.Zero));
            }
        }

        return positions;
    }

    /// <summary>
    /// Marks every cell as not visited before running breadth-first search.
    /// </summary>
    public void ResetMap()
    {
        for (int x = 0; x < Width; ++x)
        {
            for (int y = 0; y < Height; ++y)
                _map[x, y] = _notVisited;
        }
    }

    /// <summary>
    /// Checks whether a grid coordinate is outside the navigation matrix.
    /// </summary>
    /// <param name="pos">Grid coordinate to test.</param>
    /// <returns>True when the coordinate is outside the grid.</returns>
    public bool IsPosOutsideGrid(Vector2 pos)
    {
        return (int)pos.X < 0 || (int)pos.X >= Width || (int)pos.Y < 0 || (int)pos.Y >= Height;
    }

    /// <summary>
    /// Rebuilds directions from every reachable cell toward the closest player.
    /// </summary>
    public void GenerateMap()
    {
        ResetMap();
        Queue<(Vector2, Vector2)> positions = FindPlayersPositions();

        while (positions.Count > 0)
        {
            int levelCount = positions.Count;

            while (levelCount-- != 0)
            {
                var (pos, dir) = positions.Dequeue();
                _map[(int)pos.X, (int)pos.Y] = dir;

                foreach (Vector2 d in _directions)
                {
                    Vector2 nextPos = pos + d;

                    if (IsPosOutsideGrid(nextPos))
                        continue;

                    if (_map[(int)nextPos.X, (int)nextPos.Y] == _notVisited)
                        _map[(int)nextPos.X, (int)nextPos.Y] = _visited;
                    else
                        continue;

                    if (_grid.GetLayer2Node((int)nextPos.X, (int)nextPos.Y) is Zid { HasCollision: true })
                        continue;

                    positions.Enqueue((nextPos, -d));
                }
            }

            // Each outer loop consumes one breadth-first search distance layer.
        }
    }

    /// <summary>
    /// Gets the stored direction for a grid cell, even when the cell was not reached.
    /// </summary>
    /// <param name="tilePos">Grid coordinate to read.</param>
    /// <returns>The stored direction, or zero when outside the grid.</returns>
    public Vector2 GetDirectionTowardsClosestPlayer(Vector2 tilePos)
    {
        if (IsPosOutsideGrid(tilePos))
            return Vector2.Zero;

        return _map[(int)tilePos.X, (int)tilePos.Y];
    }

    /// <summary>
    /// Tries to get a usable direction from a grid cell toward the closest player.
    /// </summary>
    /// <param name="tilePos">Grid coordinate to read.</param>
    /// <param name="direction">Direction to take from the cell when a route exists.</param>
    /// <returns>True when the cell has a valid direction toward a player.</returns>
    public bool TryGetDirectionTowardsClosestPlayer(Vector2 tilePos, out Vector2 direction)
    {
        direction = Vector2.Zero;

        if (IsPosOutsideGrid(tilePos))
            return false;

        Vector2 storedDirection = _map[(int)tilePos.X, (int)tilePos.Y];

        if (storedDirection == _notVisited || storedDirection == _visited)
            return false;

        direction = storedDirection;
        return true;
    }

    /// <summary>
    /// Gets the direction from a fruit cell toward the closest player.
    /// </summary>
    /// <param name="fruit">Fruit whose current grid cell is used.</param>
    /// <returns>The stored direction, or zero when no route is known.</returns>
    public Vector2 GetDirectionTowardsClosestPlayer(Fruit fruit)
    {
        Vector2 fruitPos = GetNodePositionOnGrid(fruit);
        return GetDirectionTowardsClosestPlayer(fruitPos);
    }

    /// <summary>
    /// Gets the direction from a character cell toward the closest player.
    /// </summary>
    /// <param name="character">Character whose current grid cell is used.</param>
    /// <returns>The stored direction, or zero when no route is known.</returns>
    public Vector2 GetDirectionTowardsClosestPlayer(Character character)
    {
        Vector2 characterPos = GetNodePositionOnGrid(character);
        return GetDirectionTowardsClosestPlayer(characterPos);
    }

    /// <summary>
    /// Gets the direction a fruit should move to go away from players.
    /// </summary>
    /// <param name="fruit">Fruit whose current grid cell is used.</param>
    /// <returns>The opposite of the direction toward the closest player.</returns>
    public Vector2 GetDirectionAwayFromPlayers(Fruit fruit)
    {
        return -GetDirectionTowardsClosestPlayer(fruit);
    }

    /// <summary>
    /// Gets the direction a character should move to go away from players.
    /// </summary>
    /// <param name="character">Character whose current grid cell is used.</param>
    /// <returns>The opposite of the direction toward the closest player.</returns>
    public Vector2 GetDirectionAwayFromPlayers(Character character)
    {
        return -GetDirectionTowardsClosestPlayer(character);
    }

    /// <summary>
    /// Converts a node position to grid coordinates while respecting the Grid parent offset.
    /// </summary>
    /// <param name="node">Node placed either inside the grid or in world space.</param>
    /// <returns>The node position in grid cells.</returns>
    private Vector2 GetNodePositionOnGrid(Node2D node)
    {
        if (node.Parent == _grid)
            return _grid.LocalPositionToCell(node.Position);

        return _grid.WorldPositionToCell(node.GlobalPosition);
    }
}
