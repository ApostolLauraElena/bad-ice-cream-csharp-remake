/******************************************************************************
 *
 *  File: PlayerTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: 
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Numerics;
using BICEngine.core;
using BICGame.src.characters;

namespace BICGame.Tests
{
    [TestClass]
    public class PlayerTests
    {
        private Game _game;
        private Player _player;

        [TestInitialize]
        public void Init()
        {
            _game = new Game("assets", null);
            _player = new Player(_game, new Vector2(50, 50));
        }

        [TestMethod]
        public void Test_Player_ShouldMoveRight_WhenVelocityIsPositiveX()
        {
           
            float initialX = _player.Position.X;

            _player.Velocity = new Vector2(100f, 0f);
            _player.Update(1.0f);

            Assert.IsTrue(_player.Position.X > initialX, "Jucătorul trebuie să se miște spre dreapta pe axa X.");
        }

        [TestMethod]
        public void Test_Player_ShouldMoveUp_WhenVelocityIsNegativeY()
        {
            float initialY = _player.Position.Y;

            //...
            _player.Update(1.0f);

            Assert.IsTrue(_player.Position.Y < initialY, "Jucătorul trebuie să se miște în sus (Y scade).");
        }

        [TestMethod]
        public void Test_Player_ShouldDie_WhenCallingQueueFree()
        {
            _player.QueueFree();

            Assert.IsFalse(Node.IsValid(ref _player), "Jucatorul nu ar trebui să mai fie valid după ce primeste QueueFree.");
        }
    }
}