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
using BICGame.src.exceptions;
using BICGame.src.characters.fruits;
using BICGame.src.map.effects;
using BICGame.src.map.obstacles;
using BICGame.src.map.tiles;
using System.Numerics;

namespace BICGame.src.map
{
    /// <summary>
    /// Stores map layers, obstacle cells, item cells, and active character positions.
    /// </summary>
    public class Grid : Node2D
    {
        /// <summary>
        /// Tile size in pixels for every grid cell.
        /// </summary>
        public const int TILE_SIZE = 32;


        private int[,] _layer1Data;
        private Dictionary<int, Tile> _layer1Nodes = new Dictionary<int, Tile>();

        private Dictionary<int, Node2D> _layer2Nodes = new Dictionary<int, Node2D>();
        private Dictionary<int, Fruit> _layer3Nodes = new Dictionary<int, Fruit>();
        private Dictionary<int, Campfire> _layer4Nodes = new Dictionary<int, Campfire>();

        /// <summary>
        /// Grid width in cells.
        /// </summary>
        public int Width { get; private set; }

        /// <summary>
        /// Grid height in cells.
        /// </summary>
        public int Height { get; private set; }

        /// <summary>
        /// Characters currently participating in grid collision checks.
        /// </summary>
        public List<Character> ActiveCharacters { get; private set; } = new List<Character>();

        /// <summary>
        /// Initializes an empty grid with the provided cell dimensions.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="width">Grid width in cells.</param>
        /// <param name="height">Grid height in cells.</param>
        public Grid(Game game, int width, int height)
            : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            this.Width = width;
            this.Height = height;
            _layer1Data = new int[width, height];
        }

        /// <summary>
        /// Gets the floor tile registered on layer 1 at the provided cell.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <returns>The tile at the coordinate, or null when no tile is registered.</returns>
        public Tile? GetLayer1Tile(int x, int y)
        {
            if (_layer1Nodes.TryGetValue(GetKey(x, y), out Tile? tile)) return tile;
            return null;
        }

        /// <summary>
        /// Gets an obstacle, special entity component, or character registered on layer 2.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <returns>The node at the coordinate, or null when the cell is empty.</returns>
        public Node2D? GetLayer2Node(int x, int y)
        {
            if (_layer2Nodes.TryGetValue(GetKey(x, y), out Node2D? node)) return node;
            return null;
        }

        /// <summary>
        /// Gets the fruit registered on layer 3 at the provided cell.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <returns>The fruit at the coordinate, or null when the cell is empty.</returns>
        public Fruit? GetLayer3Node(int x, int y)
        {
            if (_layer3Nodes.TryGetValue(GetKey(x, y), out Fruit? node)) return node;
            return null;
        }

        /// <summary>
        /// Gets the campfire registered on layer 4 at the provided cell.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <returns>The campfire at the coordinate, or null when the cell is empty.</returns>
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

        /// <summary>
        /// Registers a node on a supported gameplay layer.
        /// </summary>
        /// <param name="layer">Layer number to update.</param>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <param name="node">Node to register.</param>
        public void SetNodeOnLayer(int layer, int x, int y, Node2D node)
        {
            RequireInsideGrid(x, y, "set a node on a layer");

            int key = GetKey(x, y);
            if (layer == 2)
            {
                _layer2Nodes[key] = node;
            }
            else if (layer == 3)
            {
                if (node is not Fruit fruit)
                    throw new GridInteractionException("Layer 3 can only store Fruit nodes.");

                _layer3Nodes[key] = fruit;
            }
            else
            {
                throw new GridInteractionException($"Unsupported grid layer '{layer}'.");
            }
        }

        /// <summary> Removes an entity from a specific coordinate (used when moving). </summary>
        public void ClearNodeFromLayer(int layer, int x, int y)
        {
            RequireInsideGrid(x, y, "clear a node from a layer");

            int key = GetKey(x, y);
            if (layer == 2) _layer2Nodes.Remove(key);
            else if (layer == 3) _layer3Nodes.Remove(key);
            else throw new GridInteractionException($"Unsupported grid layer '{layer}'.");
        }

        /// <summary>
        /// Initializes base map data and creates border walls around the playable area.
        /// </summary>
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

        /// <summary>
        /// Clears all visual and tracked objects from every grid layer.
        /// </summary>
        public void ClearAll()
        {
            // Manually iterate and free every child to avoid engine index collisions.
            int childCount = this.GetChildCount();
            for (int i = childCount - 1; i >= 0; i--)
            {
                var child = this.GetChild(i);
                // Only free game-managed objects such as walls, enemies, and fruit.
                child.QueueFree();
            }

            // Clear all tracking dictionaries.
            _layer1Nodes.Clear();
            _layer2Nodes.Clear();
            _layer3Nodes.Clear();
            _layer4Nodes.Clear();
            ActiveCharacters.Clear();

            // Reset the raw layer state.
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
            RequireInsideGrid(x, y, "add an obstacle");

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

        /// <summary>
        /// Loads a text map into the grid using W for indestructible walls and I for ice walls.
        /// </summary>
        /// <param name="layout">Array of strings with one row per grid row.</param>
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

        /// <summary>
        /// Adds a multi-tile special entity and registers all of its components on layer 2.
        /// </summary>
        /// <param name="x">Grid x coordinate for the entity origin.</param>
        /// <param name="y">Grid y coordinate for the entity origin.</param>
        /// <param name="entity">Special entity to add.</param>
        public void AddSpecialEntity(int x, int y, SpecialEntity entity)
        {
            RequireInsideGrid(x, y, "add a special entity");

            entity.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            this.AddChild(entity);

            foreach (var comp in entity.GetComponents())
            {
                int gridX = x + (int)(comp.Position.X / TILE_SIZE);
                int gridY = y + (int)(comp.Position.Y / TILE_SIZE);
                RequireInsideGrid(gridX, gridY, "add a special entity component");
                _layer2Nodes[GetKey(gridX, gridY)] = comp;
            }
        }

        /// <summary>
        /// Adds a campfire effect to layer 4.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <param name="fire">Campfire node to add.</param>
        public void AddCampfire(int x, int y, Campfire fire)
        {
            RequireInsideGrid(x, y, "add a campfire");

            fire.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            _layer4Nodes[GetKey(x, y)] = fire;
            this.AddChild(fire);
        }

        /// <summary>
        /// Registers a character when it is created.
        /// </summary>
        /// <param name="character">Character to track for collision checks.</param>
        public void AddCharacter(Character character)
        {
            // Active characters are used for collision checks even when they are not stored on layer 2.
            if (ActiveCharacters.Contains(character))
                return;

            ActiveCharacters.Add(character);

            //this.AddChild(character);
        }

        /// <summary>
        /// Registers a character and stores it at a specific layer 2 coordinate.
        /// </summary>
        /// <param name="character">Character to track for collision checks.</param>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        public void AddCharacter(Character character, int x, int y)
        {
            RequireInsideGrid(x, y, "add a character");

            AddCharacter(character);
            int key = GetKey(x, y);
            _layer2Nodes[key] = character;
        }

        /// <summary>
        /// Checks whether a character is positioned in the requested grid cell.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <returns>True when a tracked character occupies the cell.</returns>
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
                    return true; // A character was found exactly on this cell.
                }
            }
            return false;
        }
        /// <summary>
        /// Disables inherited Y sorting recursively for a node and all of its children.
        /// </summary>
        /// <param name="current">Current node in the traversal.</param>
        private void DisableYSortRecursive(Node current)
        {
            // Stop Y sorting for every Node2D in this subtree.
            if (current is Node2D node2d)
            {
                node2d.InheritYSortValue = false;
            }

            // Visit every child, including sprites inside compound objects.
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
            RequireSupportedLayer(layer);
            RequireInsideGrid(fromX, fromY, "move a node from a grid cell");
            RequireInsideGrid(toX, toY, "move a node to a grid cell");

            int oldKey = GetKey(fromX, fromY);
            int newKey = GetKey(toX, toY);
            Node2D? nodeToMove = null;

            if (oldKey != newKey && IsLayerOccupied(layer, newKey))
                throw new CellOccupiedException($"Cannot move a layer {layer} node to occupied cell ({toX}, {toY}).");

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
        /// <summary>
        /// Clears every layer dictionary and queues all tracked nodes for deletion.
        /// </summary>
        public void ClearGrid()
        {
            // QueueFree lets the engine remove nodes from their parents safely.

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

            // Reset the raw layer data.
            Array.Clear(_layer1Data, 0, _layer1Data.Length);
        }

        /// <summary>
        /// Clears all tracked runtime nodes and raw layer data.
        /// </summary>
        public void Clear()
        {
            // QueueFree makes the engine clean visual nodes safely.
            foreach (var node in _layer1Nodes.Values) node?.QueueFree();
            foreach (var node in _layer2Nodes.Values) node?.QueueFree();
            foreach (var node in _layer3Nodes.Values) node?.QueueFree();
            foreach (var node in _layer4Nodes.Values) node?.QueueFree();
            foreach (var chara in ActiveCharacters) chara?.QueueFree();

            // Clear dictionaries after the visual nodes have been queued for deletion.
            _layer1Nodes.Clear();
            _layer2Nodes.Clear();
            _layer3Nodes.Clear();
            _layer4Nodes.Clear();
            ActiveCharacters.Clear();

            // Reset the raw data.
            Array.Clear(_layer1Data, 0, _layer1Data.Length);
        }

        /// <summary>
        /// Throws when a coordinate is outside the grid.
        /// </summary>
        /// <param name="x">Grid x coordinate.</param>
        /// <param name="y">Grid y coordinate.</param>
        /// <param name="action">Action being attempted.</param>
        private void RequireInsideGrid(int x, int y, string action)
        {
            if (!IsInsideGrid(x, y))
                throw new OutOfBoundsMovementException($"Cannot {action} outside the grid at ({x}, {y}).");
        }

        /// <summary>
        /// Throws when a layer number is not supported by the grid dictionaries.
        /// </summary>
        /// <param name="layer">Layer number to validate.</param>
        private static void RequireSupportedLayer(int layer)
        {
            if (layer != 2 && layer != 3)
                throw new GridInteractionException($"Unsupported grid layer '{layer}'.");
        }

        /// <summary>
        /// Checks whether a supported layer already contains a node at the given key.
        /// </summary>
        /// <param name="layer">Layer number to inspect.</param>
        /// <param name="key">Linear grid key.</param>
        /// <returns>True when the layer contains a node at the key.</returns>
        private bool IsLayerOccupied(int layer, int key)
        {
            return layer switch
            {
                2 => _layer2Nodes.ContainsKey(key),
                3 => _layer3Nodes.ContainsKey(key),
                _ => throw new GridInteractionException($"Unsupported grid layer '{layer}'.")
            };
        }
    }
}
