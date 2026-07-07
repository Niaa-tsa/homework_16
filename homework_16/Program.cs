namespace homework_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 8, 2, 5, 2, 10, 3, 8, 1 };

            foreach (var item in Algorithms.Where(numbers, x => x > 5))
                Console.Write(item + " ");

            Console.WriteLine();

            Console.WriteLine(Algorithms.First(numbers));
            Console.WriteLine(Algorithms.FirstOrDefault(numbers));
            Console.WriteLine(Algorithms.Single(numbers, x => x == 10));
            Console.WriteLine(Algorithms.SingleOrDefault(numbers, x => x == 100));
            Console.WriteLine(Algorithms.Any(numbers, x => x > 9));
            Console.WriteLine(Algorithms.All(numbers, x => x > 0));
            Console.WriteLine(Algorithms.Count(numbers));

            foreach (var item in Algorithms.Distinct(numbers))
                Console.Write(item + " ");

            Console.WriteLine();

            foreach (var item in Algorithms.OrderBy(numbers, x => x))
                Console.Write(item + " ");
        }
    }
}
