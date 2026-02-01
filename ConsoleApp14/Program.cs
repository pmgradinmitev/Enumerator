namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var myNumbers = new MyNumbers();
            foreach (var number in myNumbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
