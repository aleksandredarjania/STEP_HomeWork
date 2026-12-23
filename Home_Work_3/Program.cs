namespace Home_Work_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region n1
            //int[] nums1 = [1, 2, 3, 4, 5];
            //int[] nums2 = [6, 7, 8, 9, 10];
            //int[] nums1and2 = new int[nums1.Length + nums2.Length];

            //for(int i = 0; i < nums1.Length; i++)
            //{
            //    nums1and2[i] = nums1[i];
            //}

            //for(int i = 0; i < nums2.Length; i++)
            //{
            //    nums1and2[nums1.Length + i] = nums2[i];
            //}
            //Console.WriteLine("first array:");
            //for (int i = 0; i < nums1.Length; i++)
            //{

            //    Console.Write(nums1[i] + " ");
            //}
            //Console.WriteLine("\n");
            //Console.WriteLine("second array:");

            //for (int i = 0; i < nums2.Length; i++)
            //{

            //    Console.Write(nums2[i] + " ");
            //}
            //Console.WriteLine("\n");


            //Console.WriteLine("first and second array:");
            //for (int i = 0; i < nums1and2.Length; i++)
            //{ 
            //    Console.Write(nums1and2[i] + " ");
            //}
            #endregion



            #region n2

            int[] array = [3, 2, 4, 6, 5, 1];

            Console.WriteLine("Enter targetSum:");
            bool isvalid = int.TryParse(Console.ReadLine(), out int targetSum);
            if (isvalid)
            {
                List<(int, int)> sums = new List<(int, int)>();

                for (int i = 0; i < array.Length; i++)
                {
                    for (int j = i + 1; j < array.Length; j++)
                    {
                        if (array[i] + array[j] == targetSum)
                        {
                            sums.Add((array[i], array[j]));
                        }
                    }
                }
                foreach (var pair in sums)
                {
                    Console.WriteLine($"{pair.Item1} + {pair.Item2} = {targetSum}");
                }
                Console.WriteLine("resultArray = [" +
                 string.Join(", ", sums.Select(pair => $"[{pair.Item1}, {pair.Item2}]")) + "]");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }




            #endregion
        }
    }
}
