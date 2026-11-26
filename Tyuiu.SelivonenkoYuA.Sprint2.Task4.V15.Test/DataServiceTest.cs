using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SelivonenkoYuA.Sprint2.Task4.V15.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task4.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(2, 5);

            Assert.AreEqual(9.486, res, 0.001);
        }

        [TestMethod]
        public void ValidCondition1Big()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(10, 15);

            Assert.AreEqual(60822.113, res, 0.001);
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(4, 576);

            Assert.AreEqual(0.286, res, 0.001);
        }
    }
}
