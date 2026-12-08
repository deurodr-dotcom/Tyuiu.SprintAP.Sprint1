using Tyuiu.SprintAP.Sprint1.Task1.V5.Lib;

namespace Tyuiu.SprintAP.Sprint1.Task1.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 3;
            double y = 6;
            var res = ds.Calculate(x, y);
            Assert.AreEqual(11, res);
        }
    }
}
