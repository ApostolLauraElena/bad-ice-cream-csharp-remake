/******************************************************************************
 *
 *  File: LevelManager.cs
 *  Copyright: 2026, Apostol Laura-Elena, etc ...
 *  Description: Loads JSON levels and wires spawned objects into the grid.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.enemies;
using BICGame.src.characters.fruits;
using BICGame.src.map.obstacles;
using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

namespace BICGame.src.map
{
    /// <summary>
    /// Manages level loading from JSON, character spawning, and batch progression.
    /// </summary>
    public class LevelManager : Node
    {
        private readonly Grid _grid;
        private readonly Map? _navigationMap;
        private LevelData? _levelData;
        private Node2D? _player;
        private int _currentBatchIndex = 0;
        private int _fruitsRemainingInBatch = 0;

        /// <summary>
        /// Initializes the level manager for a grid and an optional navigation map.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        /// <param name="grid">Grid that receives spawned objects.</param>
        /// <param name="navigationMap">Map used by enemies for path directions.</param>
        public LevelManager(Game game, Grid grid, Map? navigationMap = null) : base(game)
        {
            _grid = grid;
            _navigationMap = navigationMap;
        }

        /// <summary>
        /// Loads a specific level file and spawns all objects described by it.
        /// </summary>
        /// <param name="jsonPath">Path to the level JSON file.</param>
        public void LoadLevel(string jsonPath)
        {
            _currentBatchIndex = 0;
            _fruitsRemainingInBatch = 0;

            string jsonString = File.ReadAllText(jsonPath);
            _levelData = JsonSerializer.Deserialize<LevelData>(jsonString);

            if (_levelData == null)
                return;

            InitializeMapLayers();
            SpawnPlayer();
            SpawnEnemies();
            SpawnNextFruitBatch();
        }

        /// <summary>
        /// Creates walls and special entities from layer 2 of the level data.
        /// </summary>
        private void InitializeMapLayers()
        {
            if (_levelData?.Layers?.Layer2?.Walls == null)
                return;

            foreach (var wall in _levelData.Layers.Layer2.Walls)
            {
                Node2D wallNode = MapObjectFactory.CreateWall(Game, wall.Type);

                // PlaceInGrid keeps the JSON loading code readable for single cells and ranges.
                void PlaceInGrid(int x, int y, Node2D node)
                {
                    if (node is Zid zid)
                    {
                        _grid.AddObstacle(x, y, zid);
                    }
                    else if (node is SpecialEntity special)
                    {
                        _grid.AddSpecialEntity(x, y, special);
                    }
                    else
                    {
                        node.Position = new Vector2(x * Grid.TILE_SIZE, y * Grid.TILE_SIZE);
                        _grid.AddChild(node);
                    }
                }

                if (wall.X_Range != null && wall.Y_Range != null && wall.X_Range.Count >= 2 && wall.Y_Range.Count >= 2)
                {
                    for (int x = wall.X_Range[0]; x <= wall.X_Range[1]; x++)
                    {
                        for (int y = wall.Y_Range[0]; y <= wall.Y_Range[1]; y++)
                        {
                            Node2D multiNode = MapObjectFactory.CreateWall(Game, wall.Type);
                            PlaceInGrid(x, y, multiNode);
                        }
                    }
                }
                else if (wall.X.HasValue && wall.Y.HasValue)
                {
                    PlaceInGrid(wall.X.Value, wall.Y.Value, wallNode);
                }
            }
        }

        /// <summary>
        /// Spawns the first player and registers it on Grid layer 2 for navigation.
        /// </summary>
        private void SpawnPlayer()
        {
            var pData = _levelData?.Layers?.Layer2?.Players?.FirstOrDefault();

            if (pData == null)
                return;

            Player1Example playerObj = new Player1Example(Game);
            _player = playerObj;
            playerObj.MapReference = _grid;
            _player.Position = new Vector2(pData.X * Grid.TILE_SIZE, pData.Y * Grid.TILE_SIZE);
            _grid.AddChild(_player);
            _grid.AddCharacter((Character)_player, pData.X, pData.Y);
        }

        /// <summary>
        /// Spawns enemies and provides the grid plus navigation map references they need.
        /// </summary>
        private void SpawnEnemies()
        {
            if (_levelData?.Layers?.Layer2?.Enemies == null || _player == null)
                return;

            foreach (var eData in _levelData.Layers.Layer2.Enemies)
            {
                Enemy enemy = MapObjectFactory.CreateEnemy(Game, eData.Type, _player);
                enemy.Position = new Vector2(eData.X * Grid.TILE_SIZE, eData.Y * Grid.TILE_SIZE);
                enemy.MapReference = _grid;
                enemy.NavigationMap = _navigationMap;

                // The active-character list is enough for enemy collision checks.
                _grid.AddChild(enemy);
                _grid.AddCharacter(enemy);
            }

            // Generate immediately so enemies have valid directions on the first update.
            _navigationMap?.GenerateMap();
        }

        /// <summary>
        /// Spawns the next fruit batch, or marks the level complete when no batches remain.
        /// </summary>
        public void SpawnNextFruitBatch()
        {
            if (_levelData == null || _currentBatchIndex >= _levelData.Layers.Layer3.Count)
            {
                Console.WriteLine("--- LEVEL COMPLETE ---");
                return;
            }

            FruitBatchData batch = _levelData.Layers.Layer3[_currentBatchIndex];
            _fruitsRemainingInBatch = batch.Positions.Count;

            foreach (var pos in batch.Positions)
            {
                Fruit fruit = MapObjectFactory.CreateFruit(Game, batch.Type, _player!);
                fruit.MapReference = _grid;
                fruit.Position = new Vector2(pos.X * Grid.TILE_SIZE, pos.Y * Grid.TILE_SIZE);

                // The manager listens for fruit collection to unlock the next batch.
                fruit.FruitCollected.ConnectSignal(this, () => OnFruitCollected(pos.X, pos.Y));

                _grid.AddChild(fruit);
                _grid.SetNodeOnLayer(3, pos.X, pos.Y, fruit);
            }
        }

        /// <summary>
        /// Handles fruit collection and advances to the next batch when the current one is empty.
        /// </summary>
        /// <param name="x">Grid x coordinate of the collected fruit.</param>
        /// <param name="y">Grid y coordinate of the collected fruit.</param>
        private void OnFruitCollected(int x, int y)
        {
            _grid.ClearNodeFromLayer(3, x, y);
            _fruitsRemainingInBatch--;

            if (_fruitsRemainingInBatch <= 0)
            {
                Console.WriteLine($"Batch {_currentBatchIndex} cleared!");
                _currentBatchIndex++;
                SpawnNextFruitBatch();
            }
        }
    }
}
