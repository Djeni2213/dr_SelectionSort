using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many numbers will you enter?");
            Console.Write("Enter n = ");
            int n = int.Parse(Console.ReadLine());
            int[] nums = new int[n];
            int swaps = 0;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("========================================");
                Console.WriteLine($"Enter number {i + 1}");
                nums[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < nums.Length - 1; i++)
            {
                int min = i;

                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[j] < nums[min])
                    {
                        min = j;
                    }
                }

                if (min != i)
                {
                    int swap = nums[i];
                    nums[i] = nums[min];
                    nums[min] = swap;
                    swaps++;
                }
            }

            Console.WriteLine("===================================================");
            Console.WriteLine("Sorted array:");
            Console.WriteLine(string.Join(" ", nums));

            Console.WriteLine();
            Console.WriteLine($"The number of swaps are: {swaps}");
        }
    }
}
