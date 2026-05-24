/******************************************************************************
 *
 *  File: MSTestSettings.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Configures MSTest execution for Raylib-backed game tests.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Disables parallel execution so Raylib-backed tests share one game window safely.
/// </summary>
[assembly: DoNotParallelize]
