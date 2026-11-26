using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SelivonenkoYuA.Sprint2.Task3.V24.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task3.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(2);

            Assert.AreEqual(60.357, res, 0.001);
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(0);

            Assert.IsTrue(double.IsPositiveInfinity(res));
        }

        [TestMethod]
        public void ValidCondition3()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(-1);

            Assert.AreEqual(0.5, res, 0.001);
        }

        [TestMethod]
        public void ValidCondition4()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(-30);

            Assert.AreEqual(600.033, res, 0.001);
        }
    }
}
