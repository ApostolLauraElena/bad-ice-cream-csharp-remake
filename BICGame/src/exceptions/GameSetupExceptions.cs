/******************************************************************************
 *
 *  File: GameSetupExceptions.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Declares exceptions for game setup and level validation.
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
    /// Base exception for all setup and validation errors.
    /// </summary>
    public class GameSetupException : BadIceCreamException
    {
        /// <summary>
        /// Initializes a setup exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the setup error.</param>
        public GameSetupException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when a level file cannot be found or read.
    /// </summary>
    public class LevelFileException : GameSetupException
    {
        /// <summary>
        /// Initializes a level file exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the level file error.</param>
        public LevelFileException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when level data is missing a required section or contains invalid values.
    /// </summary>
    public class InvalidLevelDataException : GameSetupException
    {
        /// <summary>
        /// Initializes an invalid level data exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the level data error.</param>
        public InvalidLevelDataException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when a map object name from a level cannot be matched to a game class.
    /// </summary>
    public class UnknownMapObjectException : GameSetupException
    {
        /// <summary>
        /// Initializes an unknown map object exception with the provided message.
        /// </summary>
        /// <param name="message">The explanation of the unknown object error.</param>
        public UnknownMapObjectException(string message) : base(message) { }
    }
}
