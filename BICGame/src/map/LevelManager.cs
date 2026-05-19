using BICEngine.core;
using BICGame.src.characters;
using BICGame.src.characters.enemies;
using BICGame.src.characters.fruits;
using BICGame.src.map.obstacles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

namespace BICGame.src.map
{
    /// <summary>
    /// Manages level loading from JSON, character spawning, and batch progression.
    /// Supports multiple levels by calling LoadLevel with different paths.
    /// </summary>
    public class LevelManager : Node
    {
        private Grid _grid;
        private LevelData? _levelData;
        private Node2D? _player;
        private int _currentBatchIndex = 0;
        private int _fruitsRemainingInBatch = 0;

        public LevelManager(Game game, Grid grid) : base(game)
        {
            _grid = grid;
        }

        /// <summary>
        /// Loads a specific level file. Can be called multiple times for Level 1, 2, 3, etc.
        /// </summary>
        /// <param name="jsonPath">Path to the level JSON file.</param>
        public void LoadLevel(string jsonPath)
        {
            // Reset progression for the new level
            _currentBatchIndex = 0;
            _fruitsRemainingInBatch = 0;

            string jsonString = File.ReadAllText(jsonPath);
            _levelData = JsonSerializer.Deserialize<LevelData>(jsonString);

            if (_levelData == null) return;

            InitializeMapLayers();
            SpawnPlayer();
            SpawnEnemies();
            SpawnNextFruitBatch();
        }

        private void InitializeMapLayers()
        {
            if (_levelData?.Layers?.Layer2?.Walls == null) return;

            foreach (var wall in _levelData.Layers.Layer2.Walls)
            {
                // Generăm obiectul (poate fi Zid sau MovingWall)
                Node2D wallNode = MapObjectFactory.CreateWall(this.Game, wall.Type);

                // Funcție helper pentru a plasa nodul corect în Grid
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
                        // Dacă e altceva, doar îl punem ca și copil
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
                            var multiNode = MapObjectFactory.CreateWall(this.Game, wall.Type);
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

        private void SpawnPlayer()
        {
            var pData = _levelData?.Layers?.Layer2?.Players?.FirstOrDefault();
            if (pData != null)
            {
                var playerObj = new Player1Example(this.Game);

                _player = playerObj;
                playerObj.MapReference = _grid;
                _player.Position = new Vector2(pData.X * Grid.TILE_SIZE, pData.Y * Grid.TILE_SIZE);
                _grid.AddChild(_player);
                _grid.AddCharacter((Character)_player, pData.X, pData.Y);
            }
        }

        private void SpawnEnemies()
        {
            if (_levelData?.Layers?.Layer2?.Enemies == null || _player == null) return;

            foreach (var eData in _levelData.Layers.Layer2.Enemies)
            {
                var enemy = MapObjectFactory.CreateEnemy(this.Game, eData.Type, _player);
                enemy.Position = new Vector2(eData.X * Grid.TILE_SIZE, eData.Y * Grid.TILE_SIZE);
                _grid.AddChild(enemy);
                _grid.AddCharacter(enemy);
            }
        }

        public void SpawnNextFruitBatch()
        {
            if (_levelData == null || _currentBatchIndex >= _levelData.Layers.Layer3.Count)
            {
                Console.WriteLine("--- LEVEL COMPLETE ---");
                // Here you could call LoadLevel("level2.json") to progress!
                return;
            }

            var batch = _levelData.Layers.Layer3[_currentBatchIndex];
            _fruitsRemainingInBatch = batch.Positions.Count;

            foreach (var pos in batch.Positions)
            {
                var fruit = MapObjectFactory.CreateFruit(this.Game, batch.Type, _player!);
                fruit.MapReference = _grid;
                fruit.Position = new Vector2(pos.X * Grid.TILE_SIZE, pos.Y * Grid.TILE_SIZE);

                // FIXED: Using ConnectSignal with 'this' as the listening GObject
                fruit.FruitCollected.ConnectSignal(this, () => OnFruitCollected(pos.X, pos.Y));

                _grid.AddChild(fruit);
                _grid.SetNodeOnLayer(3, pos.X, pos.Y, fruit);
            }
        }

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