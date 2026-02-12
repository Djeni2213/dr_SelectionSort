using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many numbers will you enter?");
            Console.Write("Enter n = ");
            int n = int.Parse(Console.ReadLine());
            int[] nums = new int[n];
            bool sorted = true;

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
                int swap = nums[i];
                nums[i] = nums[min];
                nums[min] = swap;
            }

            for (int i = 0; i < nums.Length - 1; i++)
            {
                if (nums[i] > nums[i + 1])
                {
                    sorted = false;
                    break;
                }
            }

            Console.WriteLine("=========================================");
            
            if (sorted == true)
            {
                Console.WriteLine("YES");
                Console.WriteLine("The array is sorted assendingly!");
            }
            else
            {
                Console.WriteLine("NO");
                Console.WriteLine("The array is sorted desendingly!");
            }
        }
    }
}

