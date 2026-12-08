using Tyuiu.SprintAP.Sprint1.Task2.V23.Lib;

namespace Tyuiu.SprintAP.Sprint1.Task2.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int value = 5;
            var res = ds.ConvertMinutesToSeconds(value);
            Assert.AreEqual(300, res);
        }
    }
}
