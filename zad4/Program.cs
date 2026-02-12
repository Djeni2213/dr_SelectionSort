using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter students grades (from 2 to 6 grade system):");
            List<int> grades = Console.ReadLine().Split(' ').Select(int.Parse).ToList();
            Console.WriteLine("---------------------------------------------------------------------------------------");
            for (int i = 0; i < grades.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < grades.Count; j++)
                {
                    if (grades[j] < grades[min])
                    {
                        min = j;
                    }
                }
                int swap = grades[i];
                grades[i] = grades[min];
                grades[min] = swap;
            }

            Console.WriteLine(string.Join(" ", grades));



        }
    }
}
