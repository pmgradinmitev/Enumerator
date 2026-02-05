using System.Collections;

namespace ConsoleApp14
{
    public class CandyBag : IEnumerable<string>
    {
        private List<string> candies = new List<string>
        {
            "Chocolate",
            "Caramel",
            "Lollipop",
            "Jelly Candy"
        };

        public IEnumerator<string> GetEnumerator()
        {
            return new CandyEnumerator(candies);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}