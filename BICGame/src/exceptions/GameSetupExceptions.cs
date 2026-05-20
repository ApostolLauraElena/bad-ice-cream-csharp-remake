/******************************************************************************
 *
 *  File: GameSetupExceptions.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: 
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BICGame.src.exceptions
{
    /// <summary>Base exception for all setup and validation errors.</summary>
    public class GameSetupException : BadIceCreamException
    {
        public GameSetupException(string message) : base(message) { }
    }

    /// <summary>Thrown when the player count is missing, non-numeric, or outside 2-4.</summary>
    public class InvalidPlayerCountException : GameSetupException
    {
        public InvalidPlayerCountException(string message) : base(message) { }
    }

    /// <summary>Thrown when the number of entered player names does not match the requested count.</summary>
    public class PlayerCountMismatchException : GameSetupException
    {
        public PlayerCountMismatchException(string message) : base(message) { }
    }

    /// <summary>Thrown when a player name is empty or otherwise invalid.</summary>
    public class InvalidPlayerNameException : GameSetupException
    {
        public InvalidPlayerNameException(string message) : base(message) { }
    }

    /// <summary>Thrown when two or more players share the same visible name.</summary>
    public class DuplicatePlayerNameException : GameSetupException
    {
        public DuplicatePlayerNameException(string message) : base(message) { }
    }
}
