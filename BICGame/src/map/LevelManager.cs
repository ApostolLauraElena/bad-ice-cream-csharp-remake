/******************************************************************************
 *
 *  File: LevelManager.cs
 *  Copyright: 2026, Apostol Laura-Elena, Hermeziu Claudiu Alexandru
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
using BICGame.src.exceptions;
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
        /// <summary>
        /// Most recently loaded level data.
        /// </summary>
        public LevelData? CurrentLevelData => _levelData;
        private Grid _grid;
        private Map? _navigationMap;
        private LevelData? _levelData;
        private Node2D? _player;
        private int _currentBatchIndex = 0;
        private int _fruitsRemainingInBatch = 0;

        /// <summary>
        /// Raised when all fruit batches were collected.
        /// </summary>
        public event Action? OnLevelCompleted;

        /// <summary>
        /// Raised when the timer expires or the player is defeated.
        /// </summary>
        public event Action? OnLevelFailed;

        /// <summary>
        /// Raised when the displayed timer text changes.
        /// </summary>
        public event Action<string>? OnTimeUpdated;

        /// <summary>
        /// Raised when the current score changes.
        /// </summary>
        public event Action<int>? OnScoreUpdated;

        private float _levelTimer = 180f; // 3 minute standard
        private int _currentScore = 0;
        private bool _isLevelActive = false;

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
            LevelData loadedData = ReadLevelData(jsonPath);

            _grid.ClearGrid();
            ClearLevel();
            _levelTimer = 180f;
            _currentScore = 0;
            _isLevelActive = true;
            OnScoreUpdated?.Invoke(_currentScore);

            _currentBatchIndex = 0;
            _fruitsRemainingInBatch = 0;
            _levelData = loadedData;

            InitializeMapLayers();
            SpawnPlayer();
            SpawnEnemies();
            SpawnNextFruitBatch();
        }

        /// <summary>
        /// Reads, deserializes, and validates level data from disk.
        /// </summary>
        /// <param name="jsonPath">Path to the level JSON file.</param>
        /// <returns>Validated level data.</returns>
        /// <exception cref="LevelFileException">Thrown when the level file cannot be read.</exception>
        /// <exception cref="InvalidLevelDataException">Thrown when the JSON payload is invalid.</exception>
        private static LevelData ReadLevelData(string jsonPath)
        {
            string jsonString;

            try
            {
                jsonString = File.ReadAllText(jsonPath);
            }
            catch (Exception exception) when (IsFileAccessException(exception))
            {
                // Disk read errors become a game-specific setup exception.
                throw new LevelFileException($"Could not read level file '{jsonPath}': {exception.Message}");
            }

            LevelData? levelData;
            try
            {
                levelData = JsonSerializer.Deserialize<LevelData>(jsonString);
            }
            catch (JsonException exception)
            {
                throw new InvalidLevelDataException($"Level file '{jsonPath}' contains invalid JSON: {exception.Message}");
            }
            catch (NotSupportedException exception)
            {
                throw new InvalidLevelDataException($"Level file '{jsonPath}' contains unsupported JSON data: {exception.Message}");
            }

            if (levelData == null)
                throw new InvalidLevelDataException($"Level file '{jsonPath}' did not contain level data.");

            ValidateLevelData(levelData, jsonPath);
            return levelData;
        }

        /// <summary>
        /// Validates the required sections used by the runtime level loader.
        /// </summary>
        /// <param name="levelData">Parsed level data.</param>
        /// <param name="jsonPath">Source file path used in error messages.</param>
        /// <exception cref="InvalidLevelDataException">Thrown when a required level section is missing.</exception>
        private static void ValidateLevelData(LevelData levelData, string jsonPath)
        {
            if (levelData.Details == null)
                throw new InvalidLevelDataException($"Level file '{jsonPath}' is missing the details section.");

            if (levelData.Layers == null)
                throw new InvalidLevelDataException($"Level file '{jsonPath}' is missing the layers section.");

            if (levelData.Layers.Layer2 == null)
                throw new InvalidLevelDataException($"Level file '{jsonPath}' is missing layer 2 data.");

            if (levelData.Layers.Layer3 == null)
                throw new InvalidLevelDataException($"Level file '{jsonPath}' is missing layer 3 fruit batches.");

            foreach (FruitBatchData batch in levelData.Layers.Layer3)
            {
                if (string.IsNullOrWhiteSpace(batch.Type))
                    throw new InvalidLevelDataException($"Level file '{jsonPath}' contains a fruit batch without a type.");

                if (batch.Positions == null)
                    throw new InvalidLevelDataException($"Level file '{jsonPath}' contains a fruit batch without positions.");
            }
        }

        /// <summary>
        /// Returns true for exceptions commonly raised while reading files.
        /// </summary>
        /// <param name="exception">Exception raised by file or path APIs.</param>
        /// <returns>True when the exception should be reported as a level-file access issue.</returns>
        private static bool IsFileAccessException(Exception exception)
        {
            return exception is IOException
                or UnauthorizedAccessException
                or ArgumentException
                or NotSupportedException
                or PathTooLongException;
        }

        /// <summary>
        /// Updates level timer state and failure conditions.
        /// </summary>
        /// <param name="delta">Elapsed time since the previous frame.</param>
        public override void Update(float delta)
        {
            base.Update(delta);

            if (!_isLevelActive || Game.Paused) return;

            _levelTimer -= delta;

            if (_levelTimer <= 0)
            {
                _levelTimer = 0;
                _isLevelActive = false;
                OnLevelFailed?.Invoke(); 
            }

            int minutes = (int)_levelTimer / 60;
            int seconds = (int)_levelTimer % 60;
            OnTimeUpdated?.Invoke($"{minutes:00}:{seconds:00}");
        }
        /// <summary>
        /// Loads a level by converting a level number to the matching JSON file name.
        /// </summary>
        /// <param name="levelNumber">Level number to load.</param>
        public void LoadLevelByNumber(int levelNumber)
        {
            try
            {
                // Build the path directly to the map files.
                string baseDirectory = "..\\..\\..\\src\\map\\";
                string fileName = levelNumber == 1 ? "grid.json" : $"grid{levelNumber}.json";
                string fullPath = System.IO.Path.Combine(baseDirectory, fileName);

                System.Diagnostics.Debug.WriteLine($"Attempting to load level from: {fullPath}");

                if (!LevelFileExists(fullPath))
                    throw new LevelFileException($"Could not find level file: {fullPath}");

                // Set the tracking variable so the manager knows we switched.
                _currentBatchIndex = 0;

                // Run the dynamic JSON loader.
                LoadLevel(fullPath);

                // Make sure the engine unpauses so the game starts instantly.
                Game.Paused = false;
            }
            catch (GameSetupException exception)
            {
                System.Diagnostics.Debug.WriteLine($"Level loading error: {exception.Message}");
                throw;
            }
        }

        /// <summary>
        /// Checks for a level file while converting disk/path errors into a custom exception.
        /// </summary>
        /// <param name="path">Path to check.</param>
        /// <returns>True when the file exists.</returns>
        private static bool LevelFileExists(string path)
        {
            try
            {
                return File.Exists(path);
            }
            catch (Exception exception) when (IsFileAccessException(exception))
            {
                throw new LevelFileException($"Could not inspect level file '{path}': {exception.Message}");
            }
        }

        /// <summary>
        /// Safely wipes out characters, permanent walls, broken ice fragments, 
        /// and item drops before reloading a pristine level layout.
        /// </summary>
        public void ClearLevel()
        {
            if (_grid == null) return;

            _grid.Clear();

            _grid.InitializeMap();

            if (_navigationMap != null)
            {
                _navigationMap.ResetMap();
            }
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
                void PlaceInGrid(int x, int y, Node2D node)
                {
                    node.Position = new Vector2(x * Grid.TILE_SIZE, y * Grid.TILE_SIZE);
                    _grid.AddChild(node);

                    if (node is Zid zid)
                    {
                        _grid.AddObstacle(x, y, zid);
                    }
                    else if (node is SpecialEntity special)
                    {
                        _grid.AddSpecialEntity(x, y, special);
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
                else if (wall.Orientation == "horizontal" && wall.X_Range != null && wall.Y.HasValue)
                {
                    for (int x = wall.X_Range[0]; x <= wall.X_Range[1]; x++)
                    {
                        for (int y = wall.Y.Value; y <= wall.Y.Value; y++) // Ensures localized single coordinate evaluation
                        {
                            Node2D horizontalNode = MapObjectFactory.CreateWall(Game, wall.Type);
                            PlaceInGrid(x, y, horizontalNode);
                        }
                    }
                }
                else if (wall.Orientation == "vertical" && wall.Y_Range != null && wall.X.HasValue)
                {
                    for (int y = wall.Y_Range[0]; y <= wall.Y_Range[1]; y++)
                    {
                        Node2D verticalNode = MapObjectFactory.CreateWall(Game, wall.Type);
                        PlaceInGrid(wall.X.Value, y, verticalNode);
                    }
                }
                else if (wall.X.HasValue && wall.Y.HasValue)
                {
                    Node2D singleNode = MapObjectFactory.CreateWall(Game, wall.Type);
                    PlaceInGrid(wall.X.Value, wall.Y.Value, singleNode);
                }
            }
        }

        /// <summary>
        /// Spawns the first player and registers it on Grid layer 2 for navigation.
        /// </summary>
        private void SpawnPlayer()
        {
            // Safety check: Ensure our level layout data loaded properly
            if (_levelData == null || _levelData.Layers == null) return;

            // Default fallback starting tile index
            int spawnX = 1;
            int spawnY = 1;

            if (_levelData.Details != null)
            {
                // Double-check property names match your LevelDetails (e.g., Width)
                spawnX = _levelData.Details.Width > 0 ? 1 : 1;
            }

            // --- FIX: BYPASS MISSING FACTORY METHOD VIA DIRECT INSTANTIATION ---
            // If MapObjectFactory doesn't have CreateCharacter, instantiate the player class directly
            // Using default scale and transform values matching your InitRoot2 test setup
            Player1Example playerInstance = new Player1Example(Game, new Vector2(spawnX * Grid.TILE_SIZE, spawnY * Grid.TILE_SIZE), new Vector2(2, 2));
            playerInstance.MapReference = _grid;

            // Track the object within the manager's state
            _player = playerInstance;

            // Attach to the structural tree hierarchy
            _grid.AddChild(playerInstance);
            _grid.AddCharacter(playerInstance);

            // Attach the Cam2D camera view node to focus right onto the player node
            var gameCamera = new BICEngine.core.render.Cam2D(
                Game,
                Vector2.Zero,
                Vector2.One,
                0f,
                Vector2.Zero,
                playerInstance
            );
            playerInstance.AddChild(gameCamera);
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

                enemy.PlayerHit.ConnectSignal(this, () => OnPlayerDefeated());

                // The active-character list is enough for enemy collision checks.
                _grid.AddChild(enemy);
                _grid.AddCharacter(enemy);
            }

            // Generate immediately so enemies have valid directions on the first update.
            _navigationMap?.GenerateMap();
        }

        private void OnPlayerDefeated()
        {
            if (!_isLevelActive) return; 

            Console.WriteLine("--- GAME OVER ---");
            _isLevelActive = false;

            OnLevelFailed?.Invoke();
        }

        /// <summary>
        /// Spawns the next fruit batch, or marks the level complete when no batches remain.
        /// </summary>
        public void SpawnNextFruitBatch()
        {
            if (_levelData == null)
                throw new FruitCollectionException("Cannot spawn fruit batches before level data is loaded.");

            if (_player == null)
                throw new FruitCollectionException("Cannot spawn fruit batches without an active player.");

            // Win condition: there are no fruit batches left in the JSON data.
            if (_levelData == null || _currentBatchIndex >= _levelData.Layers.Layer3.Count)
            {
                Console.WriteLine("--- LEVEL COMPLETE ---");
                _isLevelActive = false;
                OnLevelCompleted?.Invoke(); // Calls ShowWinMenu() from GameUi.
                return;
            }

            FruitBatchData batch = _levelData.Layers.Layer3[_currentBatchIndex];
            _fruitsRemainingInBatch = batch.Positions.Count;

            foreach (var pos in batch.Positions)
            {
                Fruit fruit = MapObjectFactory.CreateFruit(Game, batch.Type, _player!);
                fruit.MapReference = _grid;
                fruit.Position = new Vector2(pos.X * Grid.TILE_SIZE, pos.Y * Grid.TILE_SIZE);

                int fruitScore = fruit.ScoreValue;
                fruit.FruitCollected.ConnectSignal(this, () => OnFruitCollected(pos.X, pos.Y, fruitScore));

                _grid.AddChild(fruit);
                _grid.SetNodeOnLayer(3, pos.X, pos.Y, fruit);
            }
        }
        /// <summary>
        /// Handles fruit collection and advances to the next batch when the current one is empty.
        /// </summary>
        /// <param name="x">Grid x coordinate of the collected fruit.</param>
        /// <param name="y">Grid y coordinate of the collected fruit.</param>
        /// <param name="scoreToAdd">Score value awarded by the collected fruit.</param>
        private void OnFruitCollected(int x, int y, int scoreToAdd)
        {
            _grid.ClearNodeFromLayer(3, x, y);
            _fruitsRemainingInBatch--;

            if (_fruitsRemainingInBatch < 0)
                throw new FruitCollectionException("Fruit collection count went below zero.");

            _currentScore += scoreToAdd;
            OnScoreUpdated?.Invoke(_currentScore);

            if (_fruitsRemainingInBatch <= 0)
            {
                Console.WriteLine($"Batch {_currentBatchIndex} cleared!");
                _currentBatchIndex++;
                SpawnNextFruitBatch();
            }
        }

        
       


    }
}
