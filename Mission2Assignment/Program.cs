// Hannah Galindo
// Section 04
// This program creates a dice-throwing simulation, using the user's inputted number for rolls and creating a histogram representing the sum of two dice rolling.

using Mission2Assignment;

// Declaring class
public class Program
{
    public static void Main(string[] args)
    {
        // Declare variable of counts and array for storage of dice rolls
        int numOfRolls;
        int[] rolls;
        
        // Welcome message
        Console.WriteLine("Welcome to the dice throwing simulator!");

        // Message asking for dice roll simulations & variable storing and converting response into integer
        Console.Write("\nHow many dice rolls would you like to simulate? ");
        numOfRolls = int.Parse(Console.ReadLine());
        
        // Calling DiceRoll class from DiceRoll.cs and passing number of rolls
        DiceRoll dr = new DiceRoll();
        rolls = dr.RollDice(numOfRolls);

        // Final display messages
        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each ' * ' represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + numOfRolls + ".\n");
        
        // Loop displaying histograms
        for (int i = 0; i < rolls.Length; i++)
        {
            // Declaring dice sum number and percentages for histogram display
            int diceNumber = i + 2;
            double percentage = (double)rolls[i] / numOfRolls * 100;
            int stars = (int)percentage;
            
            Console.Write(diceNumber + ": ");
            
            // Second loop to display * for each 1% of total number of rolls
            for (int s = 0; s < stars; s++)
            {
                Console.Write("*");
            }
            
            Console.WriteLine("");
        }
        
        // Final message
        Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");

    }
}
