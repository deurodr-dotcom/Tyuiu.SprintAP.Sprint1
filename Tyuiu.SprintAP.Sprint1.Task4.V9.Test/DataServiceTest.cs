using Tyuiu.SprintAP.Sprint1.Task4.V9.Lib;

namespace Tyuiu.SprintAP.Sprint1.Task4.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 2;
            double y = 3;
            var res = ds.Calculate(x, y);
            Assert.AreEqual(-1.542, res);
        }
    }
}
