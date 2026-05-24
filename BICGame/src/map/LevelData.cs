/******************************************************************************
 *
 *  File: LevelManager.cs
 *  Copyright: 2026, Apostol Laura-Elena, Hermeziu Claudiu Alexandru
 *  Description: Defines the data models used for deserializing JSON level files. 
 *  It includes the structural representation of the game map, layers, tiles, walls, entities, and fruits.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BICGame.src.map
{
    /// <summary>
    /// Root object representing the parsed JSON level file.
    /// </summary>
    public class LevelData
    {
        /// <summary>
        /// General level metadata.
        /// </summary>
        [JsonPropertyName("details")]
        public LevelDetails Details { get; set; } = new LevelDetails();

        /// <summary>
        /// Layer data used to build the map.
        /// </summary>
        [JsonPropertyName("layers")]
        public LevelLayers Layers { get; set; } = new LevelLayers();
    }

    /// <summary>
    /// Contains general information about the level grid dimensions.
    /// </summary>
    public class LevelDetails
    {
        /// <summary>
        /// Level number defined by the JSON file.
        /// </summary>
        [JsonPropertyName("Level")]
        public int Level { get; set; }

        /// <summary>
        /// Level width in grid cells.
        /// </summary>
        [JsonPropertyName("width")]
        public int Width { get; set; }

        /// <summary>
        /// Level height in grid cells.
        /// </summary>
        [JsonPropertyName("height")]
        public int Height { get; set; }
    }

    /// <summary>
    /// Holds all the layers of the map as defined in the JSON.
    /// </summary>
    public class LevelLayers
    {
        /// <summary>
        /// Floor tile layer.
        /// </summary>
        [JsonPropertyName("1")]
        public Layer1Data Layer1 { get; set; } = new Layer1Data();

        /// <summary>
        /// Obstacle, enemy, and player layer.
        /// </summary>
        [JsonPropertyName("2")]
        public Layer2Data Layer2 { get; set; } = new Layer2Data();

        /// <summary>
        /// Fruit batches collected during the level.
        /// </summary>
        [JsonPropertyName("3")]
        public List<FruitBatchData> Layer3 { get; set; } = new List<FruitBatchData>();
    }

    /// <summary>
    /// Represents the floor tile data.
    /// </summary>
    public class Layer1Data
    {
        /// <summary>
        /// Layer type name.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Rectangular tile fills on layer 1.
        /// </summary>
        [JsonPropertyName("fills")]
        public List<FillData> Fills { get; set; } = new List<FillData>();
    }

    /// <summary>
    /// Represents a rectangular fill of floor tiles.
    /// </summary>
    public class FillData
    {
        /// <summary>
        /// Tile type used by this fill.
        /// </summary>
        [JsonPropertyName("tile")]
        public string Tile { get; set; } = string.Empty;

        /// <summary>
        /// Inclusive x range covered by this fill.
        /// </summary>
        [JsonPropertyName("x_range")]
        public List<int> X_Range { get; set; } = new List<int>();

        /// <summary>
        /// Inclusive y range covered by this fill.
        /// </summary>
        [JsonPropertyName("y_range")]
        public List<int> Y_Range { get; set; } = new List<int>();
    }

    /// <summary>
    /// Represents obstacles, enemies, and players on the map.
    /// </summary>
    public class Layer2Data
    {
        /// <summary>
        /// Walls and special obstacles on layer 2.
        /// </summary>
        [JsonPropertyName("walls")]
        public List<WallData> Walls { get; set; } = new List<WallData>();

        /// <summary>
        /// Enemy spawn points.
        /// </summary>
        [JsonPropertyName("enemies")]
        public List<EntityData> Enemies { get; set; } = new List<EntityData>();

        /// <summary>
        /// Player spawn points.
        /// </summary>
        [JsonPropertyName("players")]
        public List<EntityData> Players { get; set; } = new List<EntityData>();
    }

    /// <summary>
    /// Represents wall data, supporting both exact coordinates and ranges.
    /// </summary>
    public class WallData
    {
        /// <summary>
        /// Wall type name used by the map factory.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Optional orientation used with ranges.
        /// </summary>
        [JsonPropertyName("orientation")]
        public string Orientation { get; set; } = string.Empty;

        /// <summary>
        /// Optional single x coordinate.
        /// </summary>
        [JsonPropertyName("x")]
        public int? X { get; set; }

        /// <summary>
        /// Optional single y coordinate.
        /// </summary>
        [JsonPropertyName("y")]
        public int? Y { get; set; }

        /// <summary>
        /// Optional inclusive x coordinate range.
        /// </summary>
        [JsonPropertyName("x_range")]
        public List<int>? X_Range { get; set; }

        /// <summary>
        /// Optional inclusive y coordinate range.
        /// </summary>
        [JsonPropertyName("y_range")]
        public List<int>? Y_Range { get; set; }
    }

    /// <summary>
    /// Represents a character (player or enemy) spawn point.
    /// </summary>
    public class EntityData
    {
        /// <summary>
        /// Entity type name used by the map factory.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Spawn x coordinate.
        /// </summary>
        [JsonPropertyName("x")]
        public int X { get; set; }

        /// <summary>
        /// Spawn y coordinate.
        /// </summary>
        [JsonPropertyName("y")]
        public int Y { get; set; }
    }

    /// <summary>
    /// Represents a batch of fruits of a specific type.
    /// </summary>
    public class FruitBatchData
    {
        /// <summary>
        /// Fruit type spawned by this batch.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Fruit positions in this batch.
        /// </summary>
        [JsonPropertyName("positions")]
        public List<PositionData> Positions { get; set; } = new List<PositionData>();
    }

    /// <summary>
    /// Represents a simple X, Y grid coordinate.
    /// </summary>
    public class PositionData
    {
        /// <summary>
        /// Grid x coordinate.
        /// </summary>
        [JsonPropertyName("x")]
        public int X { get; set; }

        /// <summary>
        /// Grid y coordinate.
        /// </summary>
        [JsonPropertyName("y")]
        public int Y { get; set; }
    }
}
