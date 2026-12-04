using System;

// КТ 15
public class Program
{
    public static void MinCoins(int[] coins, int target)
    {
        int[] dp = new int[target + 1];
        dp[0] = 0;

        for (int i = 1; i <= target; i++)
        {
            dp[i] = int.MaxValue;
        }

        for (int i = 1; i <= target; i++)
        {
            foreach (int coin in coins)
            {
                if (i >= coin && dp[i - coin] != int.MaxValue)
                {
                    dp[i] = Math.Min(dp[i], dp[i - coin] + 1);
                }
            }
        }

        if (dp[target] == int.MaxValue)
        {
            Console.WriteLine("Сумма " + target + " - набрать невозможно");
        }
        else
        {
            Console.WriteLine("Минимальный набор для " + target + ": " + dp[target] + " купюр");
        }
    }

    public static void Main()
    {
        int[] coins = { 5, 7, 10 };
        
        MinCoins(coins, 12); 
        MinCoins(coins, 13); 
    }
}