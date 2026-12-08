using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.SprintAP.Sprint1.Task6.V5.Lib
{
    public class DataService : ISprint1Task6V5
    {
        public string CheckSymmetricalWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            string[] words = value.Split(
                new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries);

            var symmetricalWords = words.Where(word =>
                word.Equals(new string(word.Reverse().ToArray()), StringComparison.OrdinalIgnoreCase));

            return string.Join(" ", symmetricalWords);
        }
    }
}
