/******************************************************************************
 *
 *  File: GridTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: 
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BICEngine.core;
using BICGame.src.map; 

namespace BICGame.Tests
{
    [TestClass]
    public class GridTests
    {
        private Game _game;
        private Grid _map; 

        [TestInitialize]
        public void Init()
        {
            _game = new Game("assets", null);
            _map = new Grid(_game);
        }

        [TestMethod]
        public void Test_Grid_IsWall_ShouldReturnTrue_ForIceWall()
        {
            _map.SetTile(3, 3, TileType.IceWall);

            bool isWall = _map.IsWall(3, 3);

            Assert.IsTrue(isWall, "Funcția IsWall trebuie să returneze TRUE pentru un zid de gheață.");
        }

        [TestMethod]
        public void Test_Grid_DestroyIce_ShouldMakeTileEmpty()
        {
            _map.SetTile(2, 2, TileType.IceWall);

            _map.DestroyIceAt(2, 2);

            TileType currentTile = _map.GetTileAt(2, 2);
            Assert.AreEqual(TileType.Empty, currentTile, "Gheața distrusă trebuie să lase un Tile gol în urmă.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Test_Grid_ShouldThrowException_WhenCoordinatesAreNegative()
        {
            _map.GetTileAt(-5, -5);
        }
    }
}