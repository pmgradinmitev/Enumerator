namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bag = new CandyBag();

            foreach (var candy in bag)
            {
                Console.WriteLine(candy);
            }
        }
    }
}
