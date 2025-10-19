namespace MorningDotnetClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter your name: ");
            //string Name = Console.ReadLine();
            //Console.WriteLine($"Hello, {Name}! Welcome to the Morning .NET Class.");

            Calc calc = new Calc();
            calc.PerformCalculation();

            int sum = calc.Add(5, 10);
            Console.WriteLine($"The sum of 5 and 10 is: {sum}");


        }
    }
}
