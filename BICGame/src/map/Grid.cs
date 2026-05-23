/******************************************************************************
 *
 *  File: Grid.cs
 *  Copyright: 2026, Apostol Laura-Elena, Hermeziu Claudiu Alexandru 
 *  Description: Stores map layers, obstacle cells, and active characters.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.fruits;
using BICGame.src.map.effects;
using BICGame.src.map.obstacles;
using BICGame.src.map.tiles;
using System.Numerics;
using System.Xml.Linq;

namespace BICGame.src.map
{
    public class Grid : Node2D
    {
        public const int TILE_SIZE = 32;


        private int[,] _layer1Data;
        private Dictionary<int, Tile> _layer1Nodes = new Dictionary<int, Tile>();

        private Dictionary<int, Node2D> _layer2Nodes = new Dictionary<int, Node2D>();
        private Dictionary<int, Fruit> _layer3Nodes = new Dictionary<int, Fruit>();
        private Dictionary<int, Campfire> _layer4Nodes = new Dictionary<int, Campfire>();

        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Character> ActiveCharacters { get; private set; } = new List<Character>();

        public Grid(Game game, int width, int height)
            : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            this.Width = width;
            this.Height = height;
            _layer1Data = new int[width, height];
        }

        /// <summary>
        /// Converts 2D grid coordinates to a unique 1D dictionary key.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public Tile? GetLayer1Tile(int x, int y)
        {
            if (_layer1Nodes.TryGetValue(GetKey(x, y), out Tile? tile)) return tile;
            return null;
        }


        public Node2D? GetLayer2Node(int x, int y)
        {
            if (_layer2Nodes.TryGetValue(GetKey(x, y), out Node2D? node)) return node;
            return null;
        }

        public Fruit? GetLayer3Node(int x, int y)
        {
            if (_layer3Nodes.TryGetValue(GetKey(x, y), out Fruit? node)) return node;
            return null;
        }

        public Campfire? GetLayer4Node(int x, int y)
        {
            if (_layer4Nodes.TryGetValue(GetKey(x, y), out Campfire? fire)) return fire;
            return null;
        }

        /// <summary> Converts 2D grid coordinates to a unique 1D dictionary key. </summary>
        public int GetKey(int x, int y) => x + (y * Width);

        /// <summary>
        /// Converts grid coordinates to the local position used by nodes parented to this grid.
        /// </summary>
        public Vector2 CellToLocalPosition(int x, int y) => new Vector2(x * TILE_SIZE, y * TILE_SIZE);

        /// <summary>
        /// Converts a local grid-space position to the nearest grid cell.
        /// </summary>
        public Vector2 LocalPositionToCell(Vector2 localPosition)
        {
            return new Vector2(
                (int)Math.Round(localPosition.X / TILE_SIZE),
                (int)Math.Round(localPosition.Y / TILE_SIZE)
            );
        }

        /// <summary>
        /// Converts a world position to the nearest grid cell.
        /// </summary>
        public Vector2 WorldPositionToCell(Vector2 worldPosition)
        {
            return LocalPositionToCell(worldPosition - GlobalPosition);
        }

        /// <summary>
        /// Returns true when the coordinates are inside the grid array.
        /// </summary>
        public bool IsInsideGrid(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height;
        }

        /// <summary>
        /// Returns true when the coordinates are inside the playable area, excluding the border walls.
        /// </summary>
        public bool IsInsidePlayableArea(int x, int y)
        {
            return x > 0 && y > 0 && x < Width - 1 && y < Height - 1;
        }

        public void SetNodeOnLayer(int layer, int x, int y, Node2D node)
        {
            int key = GetKey(x, y);
            if (layer == 2) _layer2Nodes[key] = node;
            else if (layer == 3) _layer3Nodes[key] = (Fruit)node;
        }

        /// <summary> Removes an entity from a specific coordinate (used when moving). </summary>
        public void ClearNodeFromLayer(int layer, int x, int y)
        {
            int key = GetKey(x, y);
            if (layer == 2) _layer2Nodes.Remove(key);
            else if (layer == 3) _layer3Nodes.Remove(key);
        }

        public void InitializeMap()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                    {
                        AddObstacle(x, y, new IndestructibleWall(this.Game));
                    }
                    else
                    {

                        _layer1Data[x, y] = 0;
                    }
                }
            }

            GenerateLayer1Visuals();

            DisableYSortRecursive(this);
        }

        public void ClearAll()
        {
            // 1. Manually iterate and Free every child to avoid engine index collisions
            int childCount = this.GetChildCount();
            for (int i = childCount - 1; i >= 0; i--)
            {
                var child = this.GetChild(i);
                // Only free if it's a game-managed object (like Wall, Enemy, Fruit)
                // If your engine allows checking type, ensure we don't accidentally free the Camera/Grid itself
                child.QueueFree();
            }

            // 2. Clear all tracking dictionaries
            _layer1Nodes.Clear();
            _layer2Nodes.Clear();
            _layer3Nodes.Clear();
            _layer4Nodes.Clear();
            ActiveCharacters.Clear();

            // 3. Reset state
            Array.Clear(_layer1Data, 0, _layer1Data.Length);
        }

        /// <summary>
        /// Spawns visual nodes for the background layer (Layer 1) based on the grid data.
        /// </summary>
        private void GenerateLayer1Visuals()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    int type = _layer1Data[x, y];
                    Tile? tile = null;

                    // Mapping IDs to their respective Tile classes as defined in GDD
                    switch (type)
                    {
                        case 0:
                            tile = new DecorationTile(this.Game);
                            break;
                        case 1:
                            tile = new IceFloorTile(this.Game);
                            break;
                        case 2:
                            tile = new HeatTile(this.Game);
                            break;
                        case 3:
                            tile = new RegenTile(this.Game);
                            break;
                        case 4:
                            tile = new SpeedTile(this.Game);
                            break;
                        case 6:
                            tile = new TeleportTile(this.Game);
                            break;
                    }

                    if (tile != null)
                    {
                        tile.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
                        this.AddChild(tile);
                        _layer1Nodes[GetKey(x, y)] = tile;
                    }
                }
            }
        }
        /// <summary>
        /// Places an obstacle on Layer 2 and handles cleanup of old ones.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="zid"></param>
        public void AddObstacle(int x, int y, Zid zid)
        {
            int key = GetKey(x, y);
            zid.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);

            DisableYSortRecursive(zid);

            if (_layer2Nodes.ContainsKey(key))
            {
                Node2D nodeVechi = _layer2Nodes[key];
                nodeVechi.QueueFree();
            }

            _layer2Nodes[key] = zid;
            this.AddChild(zid);
        }

        /// <summary>
        /// Checks if Layer 2 is occupied at the specified coordinates.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool IsSpaceOccupied(int x, int y)
        {
            return _layer2Nodes.ContainsKey(GetKey(x, y));
        }

        /// <summary>
        /// Checks if a cell contains a collidable wall or is outside the grid.
        /// </summary>
        public bool IsBlockingObstacle(int x, int y)
        {
            if (!IsInsideGrid(x, y))
                return true;

            return GetLayer2Node(x, y) is Zid { HasCollision: true };
        }

        /// <summary>
        /// Checks if a character or enemy can move to a grid cell.
        /// </summary>
        public bool CanMoveToCell(int x, int y, bool ignoreObstacles = false, bool ignoreCharacters = false)
        {
            if (!IsInsidePlayableArea(x, y))
                return false;

            if (!ignoreObstacles && IsBlockingObstacle(x, y))
                return false;

            if (!ignoreCharacters && IsCharacterAt(x, y))
                return false;

            return true;
        }

        /// <summary>
        /// Creates an ice wall at the given cell when the cell is free.
        /// </summary>
        public bool TryAddIceWall(int x, int y)
        {
            if (!CanMoveToCell(x, y))
                return false;

            AddObstacle(x, y, new IceWall(Game));
            return true;
        }

        /// <summary>
        /// Destroys an ice wall at the given cell, if one exists there.
        /// </summary>
        public bool TryDestroyIceWall(int x, int y)
        {
            if (GetLayer2Node(x, y) is not IceWall iceWall)
                return false;

            iceWall.DestroyWall();
            ClearNodeFromLayer(2, x, y);
            return true;
        }

        /// <summary>
        /// Destroys all ice walls in the eight cells surrounding the given cell.
        /// </summary>
        public int DestroyIceWallsAround(int centerX, int centerY)
        {
            int destroyed = 0;

            for (int offsetX = -1; offsetX <= 1; offsetX++)
            {
                for (int offsetY = -1; offsetY <= 1; offsetY++)
                {
                    if (offsetX == 0 && offsetY == 0)
                        continue;

                    if (TryDestroyIceWall(centerX + offsetX, centerY + offsetY))
                        destroyed++;
                }
            }

            return destroyed;
        }

        /// <summary>
        /// Creates or destroys an ice line starting from the cell in front of a character.
        /// If the first cell is an ice wall, contiguous ice walls are destroyed; otherwise, ice walls are created until blocked.
        /// </summary>
        public int ToggleIceLineFromCell(int startX, int startY, Vector2 direction, int maxTiles = 0)
        {
            Vector2 gridDirection = ToCardinalDirection(direction);
            if (gridDirection == Vector2.Zero)
                return 0;

            int currentX = startX + (int)gridDirection.X;
            int currentY = startY + (int)gridDirection.Y;

            if (!IsInsidePlayableArea(currentX, currentY))
                return 0;

            bool isDestroying = GetLayer2Node(currentX, currentY) is IceWall;
            int changedTiles = 0;

            while (IsInsidePlayableArea(currentX, currentY))
            {
                if (IsCharacterAt(currentX, currentY))
                    break;

                Node2D? currentNode = GetLayer2Node(currentX, currentY);

                if (isDestroying)
                {
                    if (currentNode is not IceWall)
                        break;

                    if (TryDestroyIceWall(currentX, currentY))
                        changedTiles++;
                }
                else
                {
                    if (currentNode != null)
                        break;

                    if (TryAddIceWall(currentX, currentY))
                        changedTiles++;
                    else
                        break;
                }

                if (maxTiles > 0 && changedTiles >= maxTiles)
                    break;

                currentX += (int)gridDirection.X;
                currentY += (int)gridDirection.Y;
            }

            return changedTiles;
        }

        /// <summary>
        /// Converts any non-zero direction to the dominant cardinal grid direction.
        /// </summary>
        private static Vector2 ToCardinalDirection(Vector2 direction)
        {
            if (direction.LengthSquared() == 0)
                return Vector2.Zero;

            return Math.Abs(direction.X) > Math.Abs(direction.Y)
                ? new Vector2(Math.Sign(direction.X), 0)
                : new Vector2(0, Math.Sign(direction.Y));
        }

        public void LoadMapFromStrings(string[] layout)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _layer1Data[x, y] = 1;
                }
            }

            GenerateLayer1Visuals();


            for (int y = 0; y < Height; y++)
            {
                string rand = layout[y];
                for (int x = 0; x < Width; x++)
                {
                    char c = rand[x];
                    if (c == 'W')
                    {
                        AddObstacle(x, y, new IndestructibleWall(this.Game));
                    }
                    else if (c == 'I')
                    {
                        AddObstacle(x, y, new IceWall(this.Game));
                    }
                }
            }
        }

        public void AddSpecialEntity(int x, int y, SpecialEntity entity)
        {
            entity.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            this.AddChild(entity);

            foreach (var comp in entity.GetComponents())
            {
                int gridX = x + (int)(comp.Position.X / TILE_SIZE);
                int gridY = y + (int)(comp.Position.Y / TILE_SIZE);
                _layer2Nodes[GetKey(gridX, gridY)] = comp;
            }
        }
        public void AddCampfire(int x, int y, Campfire fire)
        {
            fire.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            _layer4Nodes[GetKey(x, y)] = fire;
            this.AddChild(fire);
        }

        /// <summary>
        /// Inregistreaza un personaj cand e creeat.
        /// </summary>
        public void AddCharacter(Character character)
        {
            // Active characters are used for collision checks even when they are not stored on layer 2.
            if (ActiveCharacters.Contains(character))
                return;

            ActiveCharacters.Add(character);

            //this.AddChild(character);
        }

        /// <summary>
        /// Inregistreaza un personaj cand e creeat.
        /// </summary>
        public void AddCharacter(Character character, int x, int y)
        {
            AddCharacter(character);
            int key = GetKey(x, y);
            _layer2Nodes[key] = character;
        }

        /// <summary>
        /// Verifica daca un personaj se afla in celula (x, y) a gridului.
        /// </summary>
        public bool IsCharacterAt(int x, int y)
        {
            foreach (var character in ActiveCharacters)
            {
                Vector2 characterCell = character.Parent == this
                    ? LocalPositionToCell(character.Position)
                    : WorldPositionToCell(character.GlobalPosition);

                int charGridX = (int)characterCell.X;
                int charGridY = (int)characterCell.Y;

                if (charGridX == x && charGridY == y)
                {
                    return true; // Am gasit un personaj fix pe celula asta
                }
            }
            return false;
        }
        /// <summary>
        /// Nodul curent
        /// </summary>
        /// <param name="current"></param>
        private void DisableYSortRecursive(Node current)
        {
            // Daca nodul este de tip Node2D, ii oprim YSort-ul
            if (current is Node2D node2d)
            {
                node2d.InheritYSortValue = false;
            }

            // Parcurgem absolut toti copiii acestui nod (inclusiv Sprite-urile din interior)
            for (int i = 0; i < current.GetChildCount(); i++)
            {
                DisableYSortRecursive(current.GetChild(i));
            }
        }

        /// <summary>
        /// Moves a node from one grid coordinate to another on a specific layer.
        /// Updates both the internal dictionary and the visual position.
        /// </summary>
        /// <param name="layer">The layer index (2 for Obstacles/Characters, 3 for Fruits).</param>
        /// <param name="fromX">Current grid X coordinate.</param>
        /// <param name="fromY">Current grid Y coordinate.</param>
        /// <param name="toX">Target grid X coordinate.</param>
        /// <param name="toY">Target grid Y coordinate.</param>
        public void MoveNodeOnLayer(int layer, int fromX, int fromY, int toX, int toY)
        {
            int oldKey = GetKey(fromX, fromY);
            int newKey = GetKey(toX, toY);
            Node2D? nodeToMove = null;

            if (layer == 2)
            {
                if (_layer2Nodes.TryGetValue(oldKey, out nodeToMove))
                {
                    _layer2Nodes.Remove(oldKey);
                    _layer2Nodes[newKey] = nodeToMove;
                }
            }
            else if (layer == 3)
            {
                if (_layer3Nodes.TryGetValue(oldKey, out Fruit? fruit))
                {
                    nodeToMove = fruit;
                    _layer3Nodes.Remove(oldKey);
                    _layer3Nodes[newKey] = fruit;
                }
            }
        }

        /// <summary>
        /// Checks if a specific cell is walkable (within bounds and not blocked by Layer 2).
        /// </summary>
        /// <param name="x">Grid X coordinate.</param>
        /// <param name="y">Grid Y coordinate.</param>
        /// <returns>True if the cell is within bounds and has no obstacle on Layer 2.</returns>
        public bool IsCellWalkable(int x, int y)
        {
            // Check boundaries
            if (x < 0 || x >= Width || y < 0 || y >= Height) return false;

            // Check if Layer 2 contains a wall or obstacle
            return !_layer2Nodes.ContainsKey(GetKey(x, y));
        }

        /// <summary>
        /// Clears all nodes from Layer 3. Useful for transitioning between fruit batches.
        /// </summary>
        public void ClearLayer3()
        {
            foreach (var fruit in _layer3Nodes.Values)
            {
                fruit.QueueFree();
            }
            _layer3Nodes.Clear();
        }
        public void ClearGrid()
        {
            // Simply call QueueFree() on the nodes. 
            // The Engine handles the removal from the parent automatically.

            foreach (var tile in _layer1Nodes.Values) tile?.QueueFree();
            _layer1Nodes.Clear();

            foreach (var node in _layer2Nodes.Values) node?.QueueFree();
            _layer2Nodes.Clear();

            foreach (var fruit in _layer3Nodes.Values) fruit?.QueueFree();
            _layer3Nodes.Clear();

            foreach (var fire in _layer4Nodes.Values) fire?.QueueFree();
            _layer4Nodes.Clear();

            foreach (var character in ActiveCharacters) character?.QueueFree();
            ActiveCharacters.Clear();

            // Reset your data array
            Array.Clear(_layer1Data, 0, _layer1Data.Length);
        }

        public void Clear()
        {
            // 1. Clean up visual nodes (tiles, walls, fruits)
            // We use QueueFree() so the engine cleans them up safely
            foreach (var node in _layer1Nodes.Values) node?.QueueFree();
            foreach (var node in _layer2Nodes.Values) node?.QueueFree();
            foreach (var node in _layer3Nodes.Values) node?.QueueFree();
            foreach (var node in _layer4Nodes.Values) node?.QueueFree();
            foreach (var chara in ActiveCharacters) chara?.QueueFree();

            // 2. Clear dictionaries
            _layer1Nodes.Clear();
            _layer2Nodes.Clear();
            _layer3Nodes.Clear();
            _layer4Nodes.Clear();
            ActiveCharacters.Clear();

            // 3. Reset the raw data
            Array.Clear(_layer1Data, 0, _layer1Data.Length);
        }
    }
}
