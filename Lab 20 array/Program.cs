using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_20_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter word {i + 1}: ");
                words[i] = Console.ReadLine();

                string reversed = "";
                for (int j = words[i].Length - 1; j >= 0; j--)
                {
                    reversed += words[i][j];
                }

                if (words[i].Equals(reversed, StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine("Result: Palindrome\n");
                else
                    Console.WriteLine("Result: Not a Palindrome\n");
            }
        }
    }
}
