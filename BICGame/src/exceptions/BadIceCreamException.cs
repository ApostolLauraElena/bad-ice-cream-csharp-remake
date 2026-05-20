/******************************************************************************
 *
 *  File: BadIceExceptions.cs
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
using System.Text;

namespace BICGame.src.exceptions
{
    /// <summary>Base exception for all BadIceCream-specific errors.</summary>
    public class BadIceCreamException : Exception
    {
        public BadIceCreamException(string message) : base(message) { }
    }
}
