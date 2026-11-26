using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SelivonenkoYuA.Sprint2.Task2.V11.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task2.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(6, 8));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(2, 3));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(15, 15));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1, 1));
        }
    }
}
