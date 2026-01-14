using static DiceRoller;
internal class Program
{
    private static void Main(string[] args)
    {
        int dice = GetDiceRolls();

        // call second class
        int[] results = DiceRoller.RollDice(dice);

        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls");
        Console.WriteLine("Total number of rolls = " + dice);
        Console.WriteLine();

        for (int sum = 2; sum <= 12; sum++)
        {
            int count = 0;
            for (int i = 0; i < results.Length; i++)
            {
                if (results[i] == sum)
                {
                    count++;
                }
            }

            double percentage = (double)count / results.Length * 100.0;
            int stars = (int)Math.Round(percentage);

            Console.Write($"{sum}: ");
            Console.WriteLine(new string('*', stars));
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }

    private static int GetDiceRolls()
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine();
        Console.Write("How many dice rolls would you like to simulate? ");
        

        string input = Console.ReadLine();
        Console.WriteLine();
        int dice_rolls = int.Parse(input);
        return dice_rolls;
    }
}


