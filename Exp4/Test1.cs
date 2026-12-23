using ConsoleApp1;

namespace Exp4
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestExchangeCommon()
        {
            IntArray a = new IntArray(new int[] { 5, -3, 12, 0, 8, -1 });
            int[] expected = { -3, -1, 0, 5, 8, 12 };
            a.SortExchange();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
        [TestMethod]
        public void TestExchangeSorted()
        {
            IntArray a = new IntArray(new int[] { 1, 2, 3, 4 });
            int[] expected = { 1, 2, 3, 4 };
            a.SortExchange();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
        [TestMethod]
        public void TestExchangeEqual()
        {
            IntArray a = new IntArray(new int[] { 4, 2, 4, 1, 2 });
            int[] expected = { 1, 2, 2, 4, 4 };
            a.SortExchange();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
        [TestMethod]
        public void TestInsertCommon()
        {
            IntArray a = new IntArray(new int[] { 9, -2, 5, -7, 0, 3 });
            int[] expected = { -7, -2, 0, 3, 5, 9 };
            a.SortInsert();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
        [TestMethod]
        public void TestInsertReverse()
        {
            IntArray a = new IntArray(new int[] { 6, 4, 2, 1 });
            int[] expected = { 1, 2, 4, 6 };
            a.SortInsert();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
        [TestMethod]
        public void TestInsertSingle()
        {
            IntArray a = new IntArray(new int[] { 42 });
            int[] expected = { 42 };
            a.SortInsert();
            CollectionAssert.AreEqual(expected, a.Numbers);
        }
    }
}
