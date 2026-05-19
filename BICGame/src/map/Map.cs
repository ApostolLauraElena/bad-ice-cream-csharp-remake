
using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.fruits;
using BICGame.src.map.obstacles;
using System.Numerics;

namespace BICGame.src.map;


/// <summary>
/// Map used by Enemies and Fruits to know how to get to the players and away from them.
/// NOTE!!!!
/// For it to work, when the characters or fruit move on the grid, they need to check
/// if they can move to that tile, and if they can, they need to update their position on the grid
/// ENDNOTE!!!
/// </summary>
public class Map : Node
{
    private readonly Grid _grid;

    private readonly Vector2[,] _map;

    private readonly Vector2 _visited = new(-2.0f, -2.0f);
    private readonly Vector2 _notVisited = new(-1.0f, -1.0f);

    private readonly Vector2[] _directions = {
        new(1.0f, 0.0f), new(0.0f, 1.0f),
        new(-1.0f, 0.0f), new(0.0f, -1.0f)
    };

    private int _updatesPerSecond = 0;
    private float _elapsedTime = 0.0f;

    public Map(Game game, Grid grid, int updatesPerSecond = 5) : base(game)
    {
        _grid = grid;
        _map = new Vector2[grid.Height, grid.Width];
        Width = grid.Width;
        Height = grid.Height;
        _updatesPerSecond = updatesPerSecond;
    }


    public int Width { get; set; }
    public int Height { get; set; }


    public override void Update(float delta)
    {
        base.Update(delta);
        _elapsedTime += delta;
        if (_elapsedTime * _updatesPerSecond >= 1.0f)
        {
            if (_updatesPerSecond == 0)
                _updatesPerSecond = 1;
            _elapsedTime -= 1.0f / _updatesPerSecond;
            GenerateMap();
        }
    }

    public Vector2[,] GetMap()
    {
        return _map;
    }


    public Queue<(Vector2, Vector2)> FindPlayersPositions()
    {
        Queue<(Vector2, Vector2)> positions = [];
        for (int i = 0; i < Width; ++i)
        {
            for (int j = 0; j < Height; ++j)
            {
                if (_grid.GetLayer2Node(i, j) is Player)
                {
                    positions.Enqueue((new(i, j), new(0, 0)));
                }
            }
        }

        return positions;
    }

    public void ResetMap()
    {
        for (int i = 0; i < Height; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                _map[i, j] = _notVisited;
            }
        }
    }

    public bool IsPosOutsideGrid(Vector2 pos)
    {
        return ((int)pos.X < 0 || (int)pos.X >= Width || (int)pos.Y < 0 || (int)pos.Y > Height);
    }

    public void GenerateMap()
    {
        ResetMap();
        Queue<(Vector2, Vector2)> positions = FindPlayersPositions();

        
        int distanceToPlayers = 0;


        while(positions.Count > 0)
        {
            int nr = positions.Count;
            while(nr-- != 0)
            {
                var (pos, dir) = positions.Dequeue();
                _map[(int)pos.X, (int)pos.Y] = dir;


                foreach(Vector2 d in _directions)
                {
                    Vector2 nextPos = pos + d;
                    if (IsPosOutsideGrid(nextPos))
                        continue;
                    if (_map[(int)nextPos.X, (int)nextPos.Y] == _notVisited)
                        _map[(int)nextPos.X, (int)nextPos.Y] = _visited;
                    else
                        continue;

                    if (_grid.GetLayer2Node((int)nextPos.X, (int)nextPos.Y) is Zid zid)
                        if (zid.HasCollision)
                            continue;

                    positions.Enqueue((nextPos, -d));

                }
            }
            ++distanceToPlayers;
        }
    }


    public Vector2 GetDirectionTowardsClosestPlayer(Vector2 tilePos)
    {
        if (IsPosOutsideGrid(tilePos))
            return Vector2.Zero;
        return _map[(int)tilePos.X, (int)tilePos.Y];
    }

    public Vector2 GetDirectionTowardsClosestPlayer(Fruit fruit)
    {
        Vector2 fruitPos = fruit.GetPositionOnGrid(Grid.TILE_SIZE);
        return GetDirectionTowardsClosestPlayer(fruitPos);
    }

    public Vector2 GetDirectionTowardsClosestPlayer(Character character)
    {
        Vector2 characterPos = character.GetPositionOnGrid(Grid.TILE_SIZE);
        return GetDirectionTowardsClosestPlayer(characterPos);
    }

    public Vector2 GetDirectionAwayFromPlayers(Fruit fruit)
    {
        return -GetDirectionTowardsClosestPlayer(fruit);
    }

    public Vector2 GetDirectionAwayFromPlayers(Character character)
    {
        return -GetDirectionTowardsClosestPlayer(character);
    }
}
