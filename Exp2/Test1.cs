namespace Exp2
{
    [TestClass]
    public sealed class Test1
    {
        static double Product(double[] numbers, double precision)
        {
            double max = numbers[0];
            double min = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max) max = numbers[i];
                if (numbers[i] < min) min = numbers[i];
            }
            double p = max * min;
            double m = 1 / precision;
            if (p >= 0) return (int)(p * m + 0.5) / m;
            return (int)(p * m - 0.5) / m;
        }
        [TestMethod]
        public void TestMethod1()
        {
            double[] numbers = { 2.5, 4.0, -1.25, 3.2 };
            Assert.AreEqual(-5.0, Product(numbers, 0.01), 0.01);
        }
        [TestMethod]
        public void TestMethod2()
        {
            double[] numbers = { 3.14159, 2.71828, 1.41421 };
            Assert.AreEqual(4.442, Product(numbers, 0.001), 0.001);
        }
        [TestMethod]
        public void TestMethod3()
        {
            double[] numbers = { -2.5, -4.5, -1.5 };
            Assert.AreEqual(6.8, Product(numbers, 0.1), 0.1);
        }
        [TestMethod]
        public void TestMethod4()
        {
            double[] numbers = { 5.123, -2.987 };
            Assert.AreEqual(-15.3, Product(numbers, 0.1), 0.1);
        }
        [TestMethod]
        public void TestMethod5()
        {
            double[] numbers = { 4.567 };
            Assert.AreEqual(20.86, Product(numbers, 0.01), 0.01);
        }
    }
}
