using Tyuiu.SprintAP.Sprint1.Task3.V18.Lib;

namespace Tyuiu.SprintAP.Sprint1.Task3.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double a = 10;
            double b = 5;
            double c = 2;
            var res = ds.HowManySquares(a, b, c);
            Assert.AreEqual(10, res);
        }
    }
}
