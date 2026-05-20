/******************************************************************************
 *
 *  File: GamePlayExceptions.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Declares exceptions for runtime gameplay and enemy behavior.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System;

namespace BICGame.src.exceptions
{
    /// <summary>
    /// Base exception for gameplay actions and interactions.
    /// </summary>
    public class GameActionException : BadIceCreamException
    {
        /// <summary>
        /// Initializes a gameplay exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the gameplay error.</param>
        public GameActionException(string message) : base(message) { }
    }

    /// <summary>
    /// Base exception for enemy setup, navigation, and action failures.
    /// </summary>
    public class EnemyException : GameActionException
    {
        /// <summary>
        /// Initializes an enemy exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the enemy error.</param>
        public EnemyException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when an enemy is missing required references during creation or setup.
    /// </summary>
    public class EnemyConfigurationException : EnemyException
    {
        /// <summary>
        /// Initializes an enemy configuration exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the configuration error.</param>
        public EnemyConfigurationException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when an enemy cannot use the grid or navigation map required by its behavior.
    /// </summary>
    public class EnemyNavigationException : EnemyException
    {
        /// <summary>
        /// Initializes an enemy navigation exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the navigation error.</param>
        public EnemyNavigationException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when an enemy action cannot be completed in the current game state.
    /// </summary>
    public class EnemyActionException : EnemyException
    {
        /// <summary>
        /// Initializes an enemy action exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the action error.</param>
        public EnemyActionException(string message) : base(message) { }
    }

    /// <summary>
    /// Base exception for player-related errors during gameplay.
    /// </summary>
    public class PlayerException : GameActionException
    {
        /// <summary>
        /// Initializes a player exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the player error.</param>
        public PlayerException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when an invalid ice ability action is attempted (e.g., trying to break an indestructible wall, or placing ice out of bounds).
    /// </summary>
    public class IceAbilityException : PlayerException
    {
        /// <summary>
        /// Initializes an ice ability exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the ice ability error.</param>
        public IceAbilityException(string message) : base(message) { }
    }

    /// <summary>
    /// Base exception for runtime map and grid logic errors.
    /// </summary>
    public class GridInteractionException : GameActionException
    {
        /// <summary>
        /// Initializes a grid interaction exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the grid error.</param>
        public GridInteractionException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when a character attempts to move to or interact with a coordinate outside the map boundaries.
    /// </summary>
    public class OutOfBoundsMovementException : GridInteractionException
    {
        /// <summary>
        /// Initializes an out of bounds movement exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the movement error.</param>
        public OutOfBoundsMovementException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when trying to move an entity into a grid cell that is already occupied by a solid object.
    /// </summary>
    public class CellOccupiedException : GridInteractionException
    {
        /// <summary>
        /// Initializes a cell occupied exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the collision/occupation error.</param>
        public CellOccupiedException(string message) : base(message) { }
    }


    /// <summary>
    /// Thrown when an error occurs during the collection of a fruit or validating the fruit wave.
    /// </summary>
    public class FruitCollectionException : GameActionException
    {
        /// <summary>
        /// Initializes a fruit collection exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the fruit logic error.</param>
        public FruitCollectionException(string message) : base(message) { }
    }
}
