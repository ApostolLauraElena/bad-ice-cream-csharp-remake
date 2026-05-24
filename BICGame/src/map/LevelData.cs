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
        [JsonPropertyName("details")]
        public LevelDetails Details { get; set; } = new LevelDetails();

        [JsonPropertyName("layers")]
        public LevelLayers Layers { get; set; } = new LevelLayers();
    }

    /// <summary>
    /// Contains general information about the level grid dimensions.
    /// </summary>
    public class LevelDetails
    {
        [JsonPropertyName("Level")]
        public int Level { get; set; }

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }
    }

    /// <summary>
    /// Holds all the layers of the map as defined in the JSON.
    /// </summary>
    public class LevelLayers
    {
        [JsonPropertyName("1")]
        public Layer1Data Layer1 { get; set; } = new Layer1Data();

        [JsonPropertyName("2")]
        public Layer2Data Layer2 { get; set; } = new Layer2Data();

        [JsonPropertyName("3")]
        public List<FruitBatchData> Layer3 { get; set; } = new List<FruitBatchData>();
    }

    /// <summary>
    /// Represents the floor tile data.
    /// </summary>
    public class Layer1Data
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("fills")]
        public List<FillData> Fills { get; set; } = new List<FillData>();
    }

    /// <summary>
    /// Represents a rectangular fill of floor tiles.
    /// </summary>
    public class FillData
    {
        [JsonPropertyName("tile")]
        public string Tile { get; set; } = string.Empty;

        [JsonPropertyName("x_range")]
        public List<int> X_Range { get; set; } = new List<int>();

        [JsonPropertyName("y_range")]
        public List<int> Y_Range { get; set; } = new List<int>();
    }

    /// <summary>
    /// Represents obstacles, enemies, and players on the map.
    /// </summary>
    public class Layer2Data
    {
        [JsonPropertyName("walls")]
        public List<WallData> Walls { get; set; } = new List<WallData>();

        [JsonPropertyName("enemies")]
        public List<EntityData> Enemies { get; set; } = new List<EntityData>();

        [JsonPropertyName("players")]
        public List<EntityData> Players { get; set; } = new List<EntityData>();
    }

    /// <summary>
    /// Represents wall data, supporting both exact coordinates and ranges.
    /// </summary>
    public class WallData
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("orientation")]
        public string Orientation { get; set; } = string.Empty;

        [JsonPropertyName("x")]
        public int? X { get; set; }

        [JsonPropertyName("y")]
        public int? Y { get; set; }

        [JsonPropertyName("x_range")]
        public List<int>? X_Range { get; set; }

        [JsonPropertyName("y_range")]
        public List<int>? Y_Range { get; set; }
    }

    /// <summary>
    /// Represents a character (player or enemy) spawn point.
    /// </summary>
    public class EntityData
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }
    }

    /// <summary>
    /// Represents a batch of fruits of a specific type.
    /// </summary>
    public class FruitBatchData
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("positions")]
        public List<PositionData> Positions { get; set; } = new List<PositionData>();
    }

    /// <summary>
    /// Represents a simple X, Y grid coordinate.
    /// </summary>
    public class PositionData
    {
        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }
    }
}