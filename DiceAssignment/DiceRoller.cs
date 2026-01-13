using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceAssignment
{
    public class DiceRoller
    {
        public int[] RollDice(int numberOfRolls)
        {
            // Step 1: Create array to store count for sums 2-12
            int[] results = new int[11];

            // Step 2: Create random object to generate random numbers
            Random random = new Random();

            // Step 3: Loof for the number of rolls specified
            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll first die (1-6)
                int die1 = random.Next(1, 7);

                // Roll seecond die (1-6)
                int die2 = random.Next(1, 7);

                // Add them together to get the sum
                int sum = die1 + die2;

                // Increment the appropriate array index
                // Since sum ranges from 2-12, we subtract 2 to get index 0-10
                results[sum - 2]++;
            }
            return results;
        }
    }
}
