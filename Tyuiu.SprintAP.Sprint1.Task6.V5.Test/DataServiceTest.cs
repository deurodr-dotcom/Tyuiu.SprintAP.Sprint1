using Tyuiu.SprintAP.Sprint1.Task6.V5.Lib;

namespace Tyuiu.SprintAP.Sprint1.Task6.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string value = "казак шалаш дом";
            var res = ds.CheckSymmetricalWords(value);
            Assert.AreEqual("казак шалаш", res);
        }
    }
}
