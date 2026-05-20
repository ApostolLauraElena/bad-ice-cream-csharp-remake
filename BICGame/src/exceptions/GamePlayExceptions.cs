/******************************************************************************
 *
 *  File: GamePlayExceptions.cs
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
    /// <summary>Base exception for gameplay actions and interactions.</summary>
    public class GameActionException : BadIceCreamException
    {
        public GameActionException(string message) : base(message) { }
    }

    /// <summary>Thrown when an action is not valid in the current UI or game context.</summary>
    public class ActionNotAllowedException : GameActionException
    {
        public ActionNotAllowedException(string message) : base(message) { }
    }

    /// <summary>Thrown when a player cannot afford an action.</summary>
    public class InsufficientResourcesException : GameActionException
    {
        public InsufficientResourcesException(string message) : base(message) { }
    }

    /// <summary>Thrown when a placement violates game rules.</summary>
    public class InvalidPlacementException : GameActionException
    {
        public InvalidPlacementException(string message) : base(message) { }
    }

    /// <summary>Thrown when the player clicks outside a valid board element.</summary>
    public class InvalidBoardSelectionException : GameActionException
    {
        public InvalidBoardSelectionException(string message) : base(message) { }
    }

    /// <summary>Thrown when a build mode is selected but there are no legal placements available.</summary>
    public class NoAvailablePlacementException : GameActionException
    {
        public NoAvailablePlacementException(string message) : base(message) { }
    }

    /// <summary>Thrown when an action is not allowed in the current game phase.</summary>
    public class InvalidPhaseActionException : GameActionException
    {
        public InvalidPhaseActionException(string message) : base(message) { }
    }

    /// <summary>Thrown when a trade request is invalid.</summary>
    public class InvalidTradeException : GameActionException
    {
        public InvalidTradeException(string message) : base(message) { }
    }

    /// <summary>Thrown when the trade quantities entered by the player are invalid.</summary>
    public class InvalidTradeQuantityException : InvalidTradeException
    {
        public InvalidTradeQuantityException(string message) : base(message) { }
    }

    /// <summary>Thrown when a development card action is invalid.</summary>
    public class InvalidDevelopmentCardException : GameActionException
    {
        public InvalidDevelopmentCardException(string message) : base(message) { }
    }
}
