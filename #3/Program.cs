namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first integer:");
            int firstNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second integer:");
            int secondNumber = int.Parse(Console.ReadLine());
            int sum = (firstNumber == secondNumber) ? (firstNumber + secondNumber) * 3 : (firstNumber + secondNumber);
            Console.WriteLine("The sum is: " + sum);
        }
    }
}
