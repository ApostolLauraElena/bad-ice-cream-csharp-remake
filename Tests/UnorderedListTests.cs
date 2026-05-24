/******************************************************************************
 *
 *  File: UnorderedListTests.cs
 *  Copyright: 2026, Apostol Laura-Elena
 *  Description: Tests the custom unordered list collection used by the engine.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICTypes.src;

namespace BICGame.Tests
{
    /// <summary>
    /// Unit tests for UnorderedList.
    /// </summary>
    [TestClass]
    public class UnorderedListTests
    {
        /// <summary>
        /// Verifies that Add increases Count and Size.
        /// </summary>
        [TestMethod]
        public void Add_ShouldIncreaseCountAndSize()
        {
            UnorderedList<int> list = new UnorderedList<int>();

            list.Add(10);

            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(1, list.Size());
        }

        /// <summary>
        /// Verifies that the indexer returns the inserted value.
        /// </summary>
        [TestMethod]
        public void Indexer_ShouldReturnStoredValue()
        {
            UnorderedList<string> list = new UnorderedList<string>();
            list.Add("ice");

            Assert.AreEqual("ice", list[0]);
        }

        /// <summary>
        /// Verifies that RemoveAt replaces a removed item with the last item.
        /// </summary>
        [TestMethod]
        public void RemoveAt_ShouldSwapLastItemIntoRemovedSlot()
        {
            UnorderedList<int> list = new UnorderedList<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);

            list.RemoveAt(0);

            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(3, list[0]);
        }

        /// <summary>
        /// Verifies that Last returns the current last value.
        /// </summary>
        [TestMethod]
        public void Last_ShouldReturnLastValue()
        {
            UnorderedList<int> list = new UnorderedList<int>();
            list.Add(4);
            list.Add(7);

            Assert.AreEqual(7, list.Last());
        }

        /// <summary>
        /// Verifies that Clear removes all values.
        /// </summary>
        [TestMethod]
        public void Clear_ShouldRemoveAllValues()
        {
            UnorderedList<int> list = new UnorderedList<int>();
            list.Add(4);
            list.Add(7);

            list.Clear();

            Assert.AreEqual(0, list.Count);
        }

        /// <summary>
        /// Verifies that enumeration returns all current values.
        /// </summary>
        [TestMethod]
        public void Enumerator_ShouldReturnAllValues()
        {
            UnorderedList<int> list = new UnorderedList<int>();
            list.Add(4);
            list.Add(7);

            CollectionAssert.AreEquivalent(new[] { 4, 7 }, list.ToArray());
        }
    }
}
