using System;

// КТ 14
public class Program
{
    public static long Fibonacci(int n)
    {
        if (n <= 1) return n;
        
        long[] dp = new long[n + 1];
        dp[0] = 0;
        dp[1] = 1;

        for (int i = 2; i <= n; i++)
        {
            dp[i] = dp[i - 1] + dp[i - 2];
        }

        return dp[n];
    }

    public static void Main()
    {
        Console.WriteLine(Fibonacci(10));
    }
}