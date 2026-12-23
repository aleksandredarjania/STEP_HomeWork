namespace Home_WOrk_2
{
      internal class Program
        {
            static void Main(string[] args)
            {



                #region n1

                //Console.WriteLine("Enter number: ");

                //bool isvalid = int.TryParse(Console.ReadLine(), out int number);

                //if (isvalid)
                //{
                //    for (int i = 1; i <= 10; i++)
                //    {
                //        Console.WriteLine($"{number} * {i} = {number * i}");
                //    }

                //}



                #endregion


                #region n2

                //Console.WriteLine("Enter number: ");
                //bool isvalid = int.TryParse(Console.ReadLine(), out int number);
                //int sum = 0;
                //if (isvalid)
                //{
                //    for (int i = 0; i < number; i += 2)
                //    {
                //        sum += i;
                //    }

                //    Console.WriteLine($"Sum of even numbers before {number}: is {sum}");
                //}

                #endregion



                #region n3


                Random random = new Random();
                int randomNumber = random.Next(1, 11);

                Console.WriteLine("Guess the number between 1 and 10:");

                bool isvalid = int.TryParse(Console.ReadLine(), out int userGuess);

                while (!isvalid || userGuess < 1 || userGuess > 10 || userGuess != randomNumber)
                {
                    if (!isvalid || userGuess < 1 || userGuess > 10)
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 10:");
                    }
                    else
                    {
                        Console.WriteLine("Wrong guess! Try again:");
                    }
                    isvalid = int.TryParse(Console.ReadLine(), out userGuess);
                }

                Console.WriteLine("Congratulations! You guessed the correct number.");





                #endregion


            }
        }
    

}
