using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250908
{
    internal class Program
    {
        /// <summary>
        /// Prints GetSummation(GetNums())
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine($"The sum of the following numbers is : {GetSummation(GetNums())}");
            Console.ReadKey();
        }

        /// <summary>
        /// Gets the number inputs of the user with a loop, the loop terminates when the user wants to end inputting.
        /// </summary>
        /// <returns> The list of number inputs will be returned.</returns>
        static List<int> GetNums()  
        {
            List<int> numList = new List<int>();
            string userInput = "Y";

            while (userInput == "Y" || userInput == "y") 
            {
                Console.Write("Please input a number: ");
                numList.Add(int.Parse(Console.ReadLine()));
                Console.WriteLine();
                Console.Write("Type 'Y' if you want to add more numbers. Else, type anything: ");
                userInput = Console.ReadLine();
                Console.WriteLine();
            }

            return numList;
        }
        /// <summary>
        /// Adds the inputs from the GetNums list.
        /// </summary>
        /// <returns> The sum of the num inputs. </returns>
        static int GetSummation(List<int> GetNums)
        {
            int summation = 0;
            foreach (int num in GetNums) 
            { 
                summation += num;
            }

            return summation;
        }
    }
}
