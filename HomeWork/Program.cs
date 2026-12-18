namespace HomeWork
{
    internal class Program
    {
        
        //N 1
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter your age:");
            
            byte age = byte.TryParse(Console.ReadLine(), out byte result)?result : (byte)255;

            if (age < 18)
            {
                Console.WriteLine("Sorry, you can not  vote");
            
            }
            else if (age >= 18&&age<=150)
            {
                Console.WriteLine("Congratulations, you can vote");
            }
            else
            {
                Console.WriteLine("Please enter a valid age");
            }
        }
    }
    }


