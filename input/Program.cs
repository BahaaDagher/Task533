namespace input
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int number = Convert.ToInt32(Console.ReadLine()); // "12" > 12 
            double number = Convert.ToDouble(Console.ReadLine()); // "12" > 12 
            bool flag = Convert.ToBoolean(Console.ReadLine()); // "true" > true 
            char letter = Convert.ToChar(Console.ReadLine()); // "12" > 12 
            string  name = Console.ReadLine(); // "12" > 12 


            Console.WriteLine(number + 1 );

        }
    }
}
