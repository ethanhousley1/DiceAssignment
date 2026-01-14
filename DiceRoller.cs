using System;

public class DiceRoller
{
    public static int[] RollDice(int numberOfRolls)
    {
        int[] results = new int[numberOfRolls];
        Random rng = new Random();

        for (int i = 0; i < numberOfRolls; i++)
        {
            int die1 = rng.Next(1, 7); // 1–6 inclusive [web:81][web:3]
            int die2 = rng.Next(1, 7); // 1–6 inclusive [web:81][web:3]
            results[i] = die1 + die2;
        }

        return results;
    }
}
