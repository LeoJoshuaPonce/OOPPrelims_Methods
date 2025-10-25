using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OOPPrelims_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The program will search for all prime numbers between 1 and the user input.");
            Console.Write("Please enter a number that is greater than 2: ");
            string userInput = Console.ReadLine();
            int maxNumber;
            IntTryParse(userInput, out maxNumber);
            ValidateNumber(maxNumber);
            int[] ints = new int[maxNumber];
            PopulateArray(ints);
            DisplayArray(ints);

            #region MyRegion
            //string userInput = Console.ReadLine();
            //int maxNumber = int.Parse(userInput);
            //while (true)
            //{
            //    if (maxNumber > 2)
            //    {
            //        break;
            //    }
            //    Console.Write("Invalid input. Please enter a number that is greater than 2: ");
            //    userInput = Console.ReadLine();
            //    maxNumber = int.Parse(userInput);
            //}
            //int[] numbers = new int[maxNumber];
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    numbers[i] = i + 1;
            //}
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"{numbers[i]}\t ");
            //}
            //Console.WriteLine();
            //Console.ReadLine();
            //numbers[0] = 0;
            //Console.WriteLine($"\nRemoving {numbers[0]}, because {numbers[0]} is not a prime number...");

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] == 0)
            //    {
            //        Console.Write("\t ");
            //    }
            //    else
            //    {
            //        Console.Write($"{numbers[i]}\t ");
            //    }
            //}
            //Console.WriteLine();
            //Console.ReadLine();
            //Console.Clear();
            //for (int i = 1; i < numbers.Length; i++)
            //{
            //    if (numbers[i] == 0)
            //    {
            //        continue;
            //    }
            //    int currentPrime = numbers[i];
            //    Console.WriteLine($"{currentPrime} is a prime number. All of its multiples are removed.");

            //    for (int j = i + 1; j < numbers.Length; j++)
            //    {
            //        if (numbers[j] != 0 && numbers[j] % currentPrime == 0)
            //        {
            //            numbers[j] = 0;
            //        }
            //    }

            //    for (int j = 0; j < numbers.Length; j++)
            //    {
            //        if (numbers[j] == 0)
            //        {
            //            Console.Write(" \t");
            //        }
            //        else
            //        {
            //            Console.Write($"{numbers[j]}\t ");
            //        }
            //    }
            //    Console.WriteLine();
            //    Console.ReadLine();
            //    Console.Clear();
            //}

            //Console.WriteLine("These are the prime numbers:");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] != 0)
            //    {
            //        Console.Write($"{numbers[i]}\t ");
            //    }
            //}
            //Console.WriteLine("\n\nPress any key to continue...");
            //Console.ReadLine(); 
            #endregion
        }
        /// <summary>
        /// converts string to int
        /// </summary>
        /// <param name="userInput"></param>
        /// <param name="maxNumber"></param>
        /// <returns></returns>
        static bool IntTryParse(string userInput, out int maxNumber)
        {
            try
            {
                maxNumber = int.Parse(userInput);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                maxNumber = 0;
                RemoveDisplay();
                return false;
            }
        }

        /// <summary>
        /// validates the user input
        /// </summary>
        /// <param name="maxNumber"></param>
        /// <param name="userInput"></param>
        static bool ValidateNumber(int maxNumber)
        {
            while (true)
            {
                try
                {
                    if (maxNumber > 2)
                    {
                        return true;
                    }
                    Console.Write("Invalid input. Please enter a number that is greater than 2: ");
                    string userInput = Console.ReadLine();
                    maxNumber = int.Parse(userInput);
                    RemoveDisplay();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    RemoveDisplay();
                }
            }
        }
        static void RemoveDisplay()
        {
            Console.Clear();
        }
        /// <summary>
        /// populates the array with values
        /// </summary>
        /// <param name="ints"></param>
        static void PopulateArray(int[] ints)
        {
            for (int i = 0; i < ints.Length; i++)
            {
                ints[i] = i + 1;
            }
        }
        /// <summary>
        /// displays the array
        /// </summary>
        /// <param name="ints"></param>
        static void DisplayArray(int[] ints)
        {
            for (int i = 0; i < ints.Length; i++)
            {
                if (ints[i] == 0)
                {
                    Console.Write("\t ");
                    continue;
                }
                else if (ints[i] == 1)
                {
                    Console.WriteLine($"Removing {ints[i]}, because {ints[i]} is not a prime number...");
                    ints[i] = 0;
                    for (int j = 0; j < ints.Length; j++)
                    {
                        Console.Write($"{ints[j]}\t ");
                    }
                    Console.ReadLine();
                }
                else
                {
                    int currentPrime = ints[i];
                    Console.WriteLine($"{currentPrime} is a prime number. All of its multiples are removed.");

                    for (int j = i + 1; j < ints.Length; j++)
                    {
                        if (ints[j] != 0 && ints[j] % currentPrime == 0)
                        {
                            ints[j] = 0;
                        }
                    }

                    for (int j = 0; j < ints.Length; j++)
                    {
                        if (ints[j] == 0)
                        {
                            Console.Write(" \t");
                        }
                        else
                        {
                            Console.Write($"{ints[j]}\t ");
                        }
                    }
                    Console.WriteLine();
                    Console.ReadLine();
                    RemoveDisplay();
                }
            }
        }
    }
}
