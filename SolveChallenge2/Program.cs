namespace SolveChallenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter their favorite number (between 1 and 100)");
            int number = Convert.ToInt32(Console.ReadLine());  // "12" > 12 
            Console.WriteLine($"No really!! {number} is my favorite number too!");
        }
    }
}
