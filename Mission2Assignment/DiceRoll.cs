namespace Mission2Assignment
{
    // Declaring class
    internal class DiceRoll
    {
        // Declaring array for dice roll
        public int [] RollDice(int num)
        {
            // Declaring array and size and selecting random number
            int[] rolls = new int[11];
            Random random = new Random();
            
            // Creating loop to roll each die, sum results, and store in array rolls
            for (int i = 0; i < num; i++)
            {
                int result1 = random.Next(1, 7);
                int result2 = random.Next(1, 7);
                int diceSum = (result1 + result2);

                int arrayResult = diceSum - 2;
                rolls[arrayResult]++;
            }
            
            // Returns array
            return rolls;
        }
    }
}