using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LowerOrNotLower
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Write a C# program that inputs a character and checks to see if it is lowercase or not.
            //Your program should work as follows:
            //  • gets the user to enter a character and store it in a suitable variable
            //  • determines if the entered character is a lowercase character
            //  • outputs LOWER if the user has entered a lowercase character
            //  • outputs NOT LOWER if the user has entered any other character.
            //You should use meaningful variable name(s), correct syntax and indentation in your answer.
            //The answer grid below contains vertical lines to help you indent your code accurately.

            Console.WriteLine("Enter a character");
            char myChar = Convert.ToChar(Console.ReadLine());
            int charValue = Convert.ToInt32(myChar);
            bool lowercase = false;
            if (charValue >= 97 && charValue <= 122)
            {
                lowercase = true;
            }
            if (lowercase == true)
            {
                Console.WriteLine("LOWER");
            }
            else
            {
                Console.WriteLine("NOT LOWER");
            }
        }
    }
}
