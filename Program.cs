using System;

namespace FreqArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input the number of elements to be stored in the array");
            
            int arraynum = int.Parse(Console.ReadLine());


           int [] array = new int[arraynum];

            //inputting values into the array
            for (int i = 0; i < arraynum; i++)
            {
                Console.WriteLine($"Input the number for element {i+1}");
                array[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"Freqency of all elements in the array:");
            //finding out how many times the number appears in the array! 
            for (int i = 0;i < arraynum; i++)
            {
                int index = array.Count(array[i]);
                Console.WriteLine($"{array[i]} occurs {index} times");
            }
            
            






        }
    }
}
