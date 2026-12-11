using System;
using System.Collections.Generic;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region List
            List<int> numbers = new List<int>();
            #endregion

            do
            {
                Console.WriteLine("Menu Options :");
                Console.WriteLine("P - Print Numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("D - Display the total of the numbers");   // (bonus)
                Console.WriteLine("N - Display how many numbers");          // (bonus)
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Find a number in the list");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice : ");

                string input = Console.ReadLine();
                char choice = input.Length > 0 ? char.ToUpper(input[0]) : ' ';

                ///////////////////// P
                if (choice == 'P')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine(" the list is empty");

                            
                         
                    }
                    else
                    {
                        Console.Write("[ ");
                        int i = 0;
                        while (i < numbers.Count)
                        {
                            Console.Write(numbers[i] + " ");
                            i = i + 1;
                        }
                        Console.WriteLine("]");
                    }
                }

                ///////////////////// A - add a number
                else if (choice == 'A')
                {
                    Console.Write("Enter an integer to add : ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    numbers.Add(num);
                    Console.WriteLine($"{num} added");
                }

                ///////////////////// D - total of the numbers (bonus)
                else if (choice == 'D')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - The list is empty");
                    }
                    else
                    {
                        int total = 0;
                        int i = 0;
                        while (i < numbers.Count)
                        {
                            total = total + numbers[i];
                            i = i + 1;
                        }
                        Console.WriteLine($"The total is {total}");
                    }
                }

                ///////////////////// N - how many numbers (bonus)
                else if (choice == 'N')
                {
                    Console.WriteLine($"The list contains {numbers.Count} numbers");
                }

                ///////////////////// M - mean
                else if (choice == 'M')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to calculate the mean - no data");
                    }
                    else
                    {
                        double sum = 0;
                        int i = 0;
                        while (i < numbers.Count)
                        {
                            sum = sum + numbers[i];
                            i = i + 1;
                        }
                        double mean = sum / numbers.Count;
                        Console.WriteLine($"Mean : {mean}");
                    }
                }

                ///////////////////// S - smallest number
                else if (choice == 'S')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                    else
                    {
                        int smallest = numbers[0];
                        int i = 1;
                        while (i < numbers.Count)
                        {
                            if (numbers[i] < smallest)
                            {
                                smallest = numbers[i];
                            }
                            i = i + 1;
                        }
                        Console.WriteLine($"The smallest number is {smallest}");
                    }
                }

                ///////////////////// L - largest number
                else if (choice == 'L')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the largest number - list is empty");
                    }
                    else
                    {
                        int largest = numbers[0];
                        int i = 1;
                        while (i < numbers.Count)
                        {
                            if (numbers[i] > largest)
                            {
                                largest = numbers[i];
                            }
                            i = i + 1;
                        }
                        Console.WriteLine($"The largest number is {largest}");
                    }
                }

               
                else if (choice == 'F')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to search - list is empty");
                    }
                    else
                    {
                        Console.Write("Enter a number to find : ");
                        int numToFind = Convert.ToInt32(Console.ReadLine());

                        int position = -1;
                        int i = 0;
                        while (i < numbers.Count)
                        {
                            if (numbers[i] == numToFind)
                            {
                                position = i;
                                break;
                            }
                            i = i + 1;
                        }

                        if (position == -1)
                        {
                            Console.WriteLine($"{numToFind} is not in the list");
                        }
                        else
                        {
                            Console.WriteLine($"{numToFind} found at index {position}");
                        }
                    }
                }

             
                else if (choice == 'C')
                {
                    numbers.Clear();
                    Console.WriteLine("List cleared.");
                }

               
                else if (choice == 'Q')
                {
                    Console.WriteLine("Goodbye");
                    break;
                }

                else
                {
                    Console.WriteLine("Unknown selection, please try again");
                }

                Console.WriteLine("               ");

            } while (true);
        }
    }
}
