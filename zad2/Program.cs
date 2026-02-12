using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many numbers do you want to enter in the array?");
            Console.Write("Enter n = ");
            byte n = byte.Parse(Console.ReadLine());

            int[] nums = new int[n];

            Console.WriteLine();
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                nums[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-");

            Console.WriteLine("Here is the array sorted by desending:");
            for (int i = 0; i < nums.Length - 1; i++)
            {
                int max = i;
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[j] > nums[max])
                    {
                        max = j;
                    }
                }
                int swap = nums[i];
                nums[i] = nums[max];
                nums[max] = swap;
            }
            Console.WriteLine(string.Join(" ", nums));
        }
    }
}
