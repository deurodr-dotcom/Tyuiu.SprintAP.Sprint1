using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.SprintAP.Sprint1.Task0.V27.Lib;
namespace Tyuiu.SprintAP.Sprint1.Task0.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            var res = ds.Calculate();
            Assert.AreEqual(27, res);
        }
    }
}