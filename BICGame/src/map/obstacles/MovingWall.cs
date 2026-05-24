/******************************************************************************
 *
 *  File: MovingWall.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Implements a moving wall that can't be passed through or destroyed.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/
using BICEngine;
using BICEngine.core;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src.map.obstacles
{
    /// <summary> 
    /// A 2x2 entity that moves across the grid, destroying ice walls and killing entities. 
    /// Movement logic was not fully implemented in the final game due to time constraints.
    /// </summary>
    public class MovingWall : SpecialEntity
    {
        private float speed = 5.0f;
        private int currentDirection = 0; // 0: Up, 1: Right, 2: Down, 3: Left

        /// <summary>
        /// Initializes the moving wall prototype.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        public MovingWall(Game game) : base(game)
        {
            // We create 4 pieces to form a 2x2 block
            for (int i = 0; i < 4; i++)
            {
                Zid part = new Zid(game, "moving_wall_part.png");
                components.Add(part);
                this.AddChild(part);
            }

            // Position components in a 2x2 square relative to the SpecialEntity origin
            float ts = Grid.TILE_SIZE;
            components[0].Position = new Vector2(0, 0);
            components[1].Position = new Vector2(ts, 0);
            components[2].Position = new Vector2(0, ts);
            components[3].Position = new Vector2(ts, ts);
        }

        /// <summary>
        /// Handles the movement and interaction logic.
        /// To be called from the Grid's Update method.
        /// </summary>
        public void UpdateLogic(float deltaTime)
        {
            // Prototype fields are kept for the future movement implementation.
            _ = speed;
            _ = currentDirection;

            // Here we will implement:
            // 1. Movement in currentDirection
            // 2. Collision detection with IndestructibleWall (to change direction)
            // 3. Crushing IceWalls or Players
        }
    }
}
