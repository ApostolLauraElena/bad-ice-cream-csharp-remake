/******************************************************************************
 *
 *  File: MapObjectFactory.cs
 *  Copyright: 2026, Apostol Laura-Elena, Hermeziu Clauiu Alexandru
 *  Description: A factory class that maps string identifiers to concrete C# classes, automating the creation of Fruit, 
 *  Enemy, and Wall objects during level generation.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine.core;
using BICGame.src.characters.enemies;
using BICGame.src.exceptions;
using BICGame.src.characters.fruits;
using BICGame.src.map.obstacles;
using BICGame.src.map.tiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace BICGame.src.map
{
    /// <summary>
    /// Factory class responsible for instantiating game objects based on their JSON string names.
    /// </summary>
    public static class MapObjectFactory
    {
        /// <summary>
        /// Instantiates a specific Fruit based on the type string.
        /// </summary>
        /// <param name="game">The game instance.</param>
        /// <param name="type">The name of the fruit from JSON (e.g., "pear").</param>
        /// <param name="playerRef">Reference to the player for collision logic.</param>
        /// <returns>A new instance of a Fruit.</returns>
        public static Fruit CreateFruit(Game game, string type, Node2D playerRef)
        {
            return NormalizeType(type, "fruit") switch
            {
                "apple" => new Apple(game, playerRef),
                "banana" => new Banana(game, playerRef),
                "cherry" => new Cherry(game, playerRef),
                "cocos" => new Cocos(game, playerRef),
                "nut" => new Nut(game, playerRef),
                "orange" => new Orange(game, playerRef),
                "pear" => new Pear(game, playerRef),
                "pepper" => new Pepper(game, playerRef),
                "pineapple" => new Pineapple(game, playerRef),
                "strawberry" => new Strawberry(game, playerRef),
                "watermelon" => new Watermelon(game, playerRef),
                _ => throw new UnknownMapObjectException($"Unknown fruit type '{type}'.")
            };
        }

        /// <summary>
        /// Instantiates a specific Enemy based on the type string.
        /// </summary>
        /// <param name="game">The game instance.</param>
        /// <param name="type">The name of the enemy from JSON (e.g., "enemy1").</param>
        /// <param name="playerRef">Reference to the player to chase/collide with.</param>
        /// <returns>A new instance of an Enemy.</returns>
        public static Enemy CreateEnemy(Game game, string type, Node2D playerRef)
        {
            return NormalizeType(type, "enemy") switch
            {
                "enemy1" => new Enemy1(game, playerRef),
                "enemy2" => new Enemy2(game, playerRef),
                "enemy3" => new Enemy3(game, playerRef),
                "enemy4" => new Enemy4(game, playerRef),
                "enemy5" => new Enemy5(game, playerRef),
                "enemy6" => new Enemy6(game, playerRef),
                "enemy7" => new Enemy7(game, playerRef),
                "enemy8" => new Enemy8(game, playerRef),
                "enemy9" => new Enemy9(game, playerRef),
                "enemy10" => new Enemy10(game, playerRef),
                "enemy11" => new Enemy11(game, playerRef),
                _ => throw new UnknownMapObjectException($"Unknown enemy type '{type}'.")
            };
        }
        /// <summary>
        /// Instantiates a specific Tile based on the type string.
        /// </summary>
        /// <param name="game">The game instance.</param>
        /// <param name="type">The name of the tile from JSON (e.g., "icefloor").</param>
        /// <returns>A new instance of a Tile.</returns>
        public static Tile CreateTile(Game game, string type)
        {
            return NormalizeType(type, "tile") switch
            {
                "decoration" => new DecorationTile(game),
                "heat" => new HeatTile(game),
                "icefloor" => new IceFloorTile(game),
                "regen" => new RegenTile(game),
                "speed" => new SpeedTile(game),
                "teleport" => new TeleportTile(game),
                _ => throw new UnknownMapObjectException($"Unknown tile type '{type}'.")
            };
        }
        /// <summary>
        /// Instantiates a Wall or Obstacle based on the type string.
        /// </summary>
        /// <param name="game">The game instance.</param>
        /// <param name="type">The name of the wall from JSON (e.g., "IndWall").</param>
        /// <returns>A new instance of a Zid.</returns>
        public static Node2D CreateWall(Game game, string type)
        {
            return NormalizeType(type, "wall") switch
            {
                "indwall" => new IndestructibleWall(game),
                "icewall" => new IceWall(game),
                "movingwall" => new MovingWall(game),
                "invisibleblock" => new InvisibleBlock(game),
                _ => throw new UnknownMapObjectException($"Unknown wall type '{type}'.")
            };
        }

        /// <summary>
        /// Normalizes a JSON object type and rejects missing names with a setup exception.
        /// </summary>
        /// <param name="type">Raw object type from JSON.</param>
        /// <param name="category">Category name used in the error message.</param>
        /// <returns>Normalized lowercase type.</returns>
        private static string NormalizeType(string type, string category)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new UnknownMapObjectException($"Missing {category} type.");

            // Trim JSON text before switch matching so small formatting mistakes are harmless.
            return type.Trim().ToLowerInvariant();
        }
    }
}
