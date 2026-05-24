/******************************************************************************
 *
 *  File: BadIceCreamException.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Declares the root exception type for Bad Ice Cream errors.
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
    /// Base exception for all Bad Ice Cream specific errors.
    /// </summary>
    public class BadIceCreamException : Exception
    {
        /// <summary>
        /// Initializes the exception with a readable game-specific message.
        /// </summary>
        /// <param name="message">The explanation of the game error.</param>
        public BadIceCreamException(string message) : base(message) { }
    }
}
