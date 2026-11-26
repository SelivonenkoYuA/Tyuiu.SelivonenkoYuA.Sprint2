using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SelivonenkoYuA.Sprint2.Task7.V15.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task7.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(1, 1));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0, 1.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1, -1));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(2, 2));
        }
    }
}
