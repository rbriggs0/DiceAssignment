using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Print welcome message
            Console.WriteLine("Welcome to the dice throwing simulator!");

            // Step 2: Get number of rolls from user
            Console.WriteLine("How many dice rolls would you like to simulate?");
            string userInput = Console.ReadLine();
            int numberOfRolls = int.Parse(userInput);

            // Step 3: Create instance of DiceRoller class
            DiceRoller roller = new DiceRoller();

            // Step 4: Call method to simulate rolls
            int[] results = roller.RollDice(numberOfRolls);

            // Step 6:
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
			Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
			Console.WriteLine("Total number of rolls = " + numberOfRolls + ".");

            //Step 7: Loop through the array and print histogram
            for (int i = 0; i < results.Length; i++)
            {
                int diceSum = i + 2; // convert inde to dice sum

                // Calculate percentage
                double percentage = (double)results[i] / numberOfRolls * 100;
                int asteriskCount = (int)Math.Round(percentage);

                // Create the asterisk string
                string stars = new string('*', asteriskCount);

                // Print the line
                Console.WriteLine(diceSum + ": " + stars);
            }
            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }

}


