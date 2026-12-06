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
            double res = ds.Calculate();
            double wait = 22;
            Assert.AreEqual(wait, res);
        }
    }
}