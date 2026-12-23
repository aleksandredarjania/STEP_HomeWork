using System.Diagnostics;
using System.Numerics;

namespace Home_Work_4
{
    internal class Program
    {

        #region n1
        //static double CalculateAverage(double score1, double score2, double score3)
        //{
        //    return (score1 + score2 + score3) / 3;
        //}
        //static char GetGrade(double averageScore)
        //{
        //    if (averageScore > 90)
        //        return 'A';
        //    else if (averageScore > 80)
        //        return 'B';
        //    else if (averageScore > 70)
        //        return 'C';
        //    else if (averageScore > 60)
        //        return 'D';
        //    else
        //        return 'F';
        //}

        //static bool IsPassed(double averageScore)
        //{
        //    return averageScore >= 60;
        //}
        //static void Main(string[] args)
        //{ bool IsValidScore(double score)
        //    {
        //        return score >= 0 && score <= 100;
        //    }
        //    Console.WriteLine("Enter the first score:");
        //    double score1 = double.Parse(Console.ReadLine());
        //    Console.WriteLine("Enter the second score:");
        //    double score2 = double.Parse(Console.ReadLine());
        //    Console.WriteLine("Enter the third score:");
        //    double score3 = double.Parse(Console.ReadLine());

        //    if (!IsValidScore(score1) || !IsValidScore(score2) || !IsValidScore(score3))
        //    {
        //        Console.WriteLine("Invalid scores. Please enter scores between 0 and 100.");
        //        return;
        //    }

        //    double average = CalculateAverage(score1, score2, score3);
        //    char grade = GetGrade(average);
        //    bool passed = IsPassed(average);

        //    Console.WriteLine($"Average Score: {average}");
        //    Console.WriteLine($"Grade: {grade}");
        //    Console.WriteLine($"Passed: {passed}");
        //}
        #endregion


        #region n2
      

        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }
        static int ReverseNumber(int number)
        {
            int reversed = 0;
            while (number != 0)
            {
                int digit = number % 10;
                reversed = reversed * 10 + digit;
                number /= 10;
            }
            return reversed;
        }
        static int CountDigits(int number)
        {
            return number.ToString().Length;
        }

        static void Main(string[] args)
        {
            bool IsPositive(int number)
            {
                return number > 0;
            }


            Console.WriteLine("Enter an integer:");
            int number = int.Parse(Console.ReadLine());

            Console.WriteLine($"Is Even: {IsEven(number)}");
            Console.WriteLine($"Is Prime: {IsPrime(number)}");
            Console.WriteLine($"Count of Digits: {CountDigits(number)}");
            Console.WriteLine($"Reversed Number: {ReverseNumber(number)}");
            Console.WriteLine($"Is Positive: {IsPositive(number)}");

        }
            #endregion
    }
}
