/******************************************************************************
 *
 *  File: EnemyTests.cs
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
using BICGame.src.characters.enemies;

namespace BICGame.Tests
{
    public abstract class EnemyTests
    {
        protected Enemy _enemy;
        protected Game _game;
        protected Player _player;

        public abstract void Init();

        [TestMethod]
        public void Test_Enemy_ShouldKillPlayerOnCollision()
        {
            _enemy.Update(0.1f);
            Assert.IsFalse(Node.IsValid(ref _player));
        }
    }

    [TestClass]
    public class Enemy1Tests : EnemyTests
    {
        [TestInitialize]
        public override void Init()
        {
            _game = new Game("assets", null);
            _player = new Player(_game, new Vector2(0, 0));
            _enemy = new Enemy1(_game, _player, new Vector2(0, 0));
        }

        [TestMethod]
        public void Test_Enemy1_SpecificLogic() { /* 1 test specific lui */ }
    }

    [TestClass]
    public class Enemy4Tests : EnemyTests
    {
        [TestInitialize]
        public override void Init()
        {
            _game = new Game("assets", null);
            _player = new Player(_game, new Vector2(0, 0));
            _enemy = new Enemy4(_game, _player, new Vector2(0, 0));
        }

        [TestMethod]
        public void Test_Enemy4_TiredState() { /* 1 test specific lui */ }
    }

    // ... 
}