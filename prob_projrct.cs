using System;

class Program
{
    static void Main()
    {
        int[] numbers = {115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                      83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                      62, 109, 105, 183, 110};

        int n = numbers.Length;

        Array.Sort(numbers);

        double sum = 0;
        for (int i = 0; i < n; i++)
            sum += numbers[i];

        double mean = sum / n;
        Console.WriteLine("Mean = " + mean);

        double median;
        if (n % 2 == 0)
            median = (numbers[n / 2] + numbers[n / 2 - 1]) / 2.0;
        else
            median = numbers[n / 2];

        Console.WriteLine("Median = " + median);

        int mode = numbers[0], maxCount = 1;
        for (int i = 0; i < n; i++)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (numbers[i] == numbers[j]) count++;
            }
            if (count > maxCount)
            {
                maxCount = count;
                mode = numbers[i];
            }
        }
        Console.WriteLine("Mode = " + mode);

        double variance = 0;
        for (int i = 0; i < n; i++)
            variance += Math.Pow(numbers[i] - mean, 2);

        variance = variance / n;
        double std = Math.Sqrt(variance);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("Standard Deviation = " + std);

        double Q1 = numbers[(int)(n * 0.25)];
        double Q3 = numbers[(int)(n * 0.75)];
        double IQR = Q3 - Q1;

        Console.WriteLine("Q1 = " + Q1);
        Console.WriteLine("Q3 = " + Q3);
        Console.WriteLine("Interquartile Range = " + IQR);

        double lowerLimit = Q1 - 1.5 * IQR;
        double upperLimit = Q3 + 1.5 * IQR;

        Console.WriteLine("\nOutliers:");
        for (int i = 0; i < n; i++)
        {
            if (numbers[i] < lowerLimit || numbers[i] > upperLimit)
            {
                Console.WriteLine(numbers[i] + " is an outlier");
            }
        }
    }
}