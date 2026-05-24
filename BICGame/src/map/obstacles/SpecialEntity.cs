/******************************************************************************
 *
 *  File: SpecialEntity.cs
 *  Copyright: 2026, Hermeziu Claudiu Alexandru
 *  Description: Used for implementing obstacles that have special effects.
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
    /// Base class for large or complex entities that occupy multiple tiles.
    /// Some derived prototypes were kept for references even though their effects were not completed in time.
    /// </summary>
    public class SpecialEntity : Node2D
    {
        /// <summary> Individual wall components that make up this large entity. </summary>
        protected List<Zid> components = new List<Zid>();

        /// <summary> Optional animation for the entity. </summary>
        protected AnimatedSprite2D? animatedSprite;

        /// <summary>
        /// Initializes a multi-tile special entity at the grid origin.
        /// </summary>
        /// <param name="game">Reference to the main game object.</param>
        public SpecialEntity(Game game) : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
        }

        /// <summary> Access to all components for grid registration. </summary>
        public List<Zid> GetComponents() => components;
    }
}
