using ConsoleApp1;

namespace Exp3
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestAverageCommon()
        {
            RealArray a = new RealArray(new double[] { 2.5, 3.5, 6.0 });
            Assert.AreEqual(4.0, a.Average(), 0.01);
        }
        [TestMethod]
        public void TestAverageNegative()
        {
            RealArray a = new RealArray(new double[] { -4.0, 2.0, -1.0 });
            Assert.AreEqual(-1.0, a.Average(), 0.01);
        }
        [TestMethod]
        public void TestAverageSingle()
        {
            RealArray a = new RealArray(new double[] { 7.25 });
            Assert.AreEqual(7.25, a.Average(), 0.01);
        }
        [TestMethod]
        public void TestMaxCommon()
        {
            RealArray a = new RealArray(new double[] { 1.5, 8.25, -3.0, 4.5 });
            Assert.AreEqual(8.25, a.Max(), 0.01);
        }
        [TestMethod]
        public void TestMaxNegative()
        {
            RealArray a = new RealArray(new double[] { -10.5, -2.5, -30.0 });
            Assert.AreEqual(-2.5, a.Max(), 0.01);
        }
        [TestMethod]
        public void TestMinCommon()
        {
            RealArray a = new RealArray(new double[] { 1.5, 8.25, -3.0, 4.5 });
            Assert.AreEqual(-3.0, a.Min(), 0.01);
        }
        [TestMethod]
        public void TestMinEqual()
        {
            RealArray a = new RealArray(new double[] { 5.0, 5.0, 5.0 });
            Assert.AreEqual(5.0, a.Min(), 0.01);
        }
    }
}
