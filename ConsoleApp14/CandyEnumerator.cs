using System.Collections;

namespace ConsoleApp14
{
    public class CandyEnumerator : IEnumerator<string>
    {
        private readonly List<string> candies;
        private int index = -1;

        public CandyEnumerator(List<string> candies)
        {
            this.candies = candies;
        }

        //public string Current => candies[index];

        //object IEnumerator.Current => Current;

        public string Current
        {
            get
            {
                return candies[index];
            }
        }

        object IEnumerator.Current
        {
            get
            {
                return Current;
            }
        }

        public bool MoveNext()
        {
            index++;
            return index < candies.Count;
        }

        public void Reset()
        {
            index = -1;
        }

        public void Dispose()
        {
            // Няма unmanaged ресурси
        }
    }
}
