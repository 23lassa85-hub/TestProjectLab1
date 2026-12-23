namespace TestProjectLab1
{
    [TestClass]
    public sealed class Test1
    {
        static string MinWord(string[] words)
        {
            string min = words[0];
            for (int i = 1; i < words.Length; i++)
                if (words[i].Length < min.Length)
                    min = words[i];
            return min;
        }
        [TestMethod]
        public void TestMethodCommon()
        {
            string[] words = { "word", "world", "and", "library", "hello" };
            Assert.AreEqual("and", MinWord(words));
        }
        [TestMethod]
        public void TestMethodSeveralMin()
        {
            string[] words = { "apple", "cat", "dog", "elephant" };
            Assert.AreEqual("cat", MinWord(words));
        }
        [TestMethod]
        public void TestMethodLastMin()
        {
            string[] words = { "library", "window", "hi" };
            Assert.AreEqual("hi", MinWord(words));
        }
        [TestMethod]
        public void TestMethodSingle()
        {
            string[] words = { "one" };
            Assert.AreEqual("one", MinWord(words));
        }
        [TestMethod]
        public void TestMethodEmptyString()
        {
            string[] words = { "table", "", "pen" };
            Assert.AreEqual("", MinWord(words));
        }
    }
}
