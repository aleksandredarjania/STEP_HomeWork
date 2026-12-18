namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number:");
            int firstNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int secondNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter third number:");
            int thirdNumber = int.Parse(Console.ReadLine());

            int max= firstNumber;
            if(max< secondNumber)
            {
                max = secondNumber;
            }
           
            if(max< thirdNumber)
            {
                max = thirdNumber;
            }
           
            if(max ==firstNumber)
            {
                Console.WriteLine("The maximum number is the first number "+max);
            }
            else if (max == secondNumber)
            {
                Console.WriteLine("The maximum number is the second number "+max);
            }
            else
            {
                Console.WriteLine("The maximum number is the third number "+max);
            }
           
        }
    }
}
