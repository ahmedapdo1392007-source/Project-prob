using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        Array.Sort(data);

        int n = data.Length;

        // Mean
        double mean = data.Average();

        // Median
        double median;
        if (n % 2 == 0)
            median = (data[n / 2] + data[n / 2 - 1]) / 2.0;
        else
            median = data[n / 2];

        // Mode
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First()
                       .Key;

        // Variance
        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;

        // Standard Deviation
        double stdDeviation = Math.Sqrt(variance);

        // Range
        int range = data.Max() - data.Min();

        // Percentiles
        double p20 = Percentile(data, 20);
        double p50 = Percentile(data, 50);

        // Quartiles
        double q1 = Percentile(data, 25);
        double q2 = Percentile(data, 50);
        double q3 = Percentile(data, 75);

        // Interquartile Range
        double iqr = q3 - q1;

        // Summation
        int sum = data.Sum();

        // Output
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("P20 = " + p20);
        Console.WriteLine("P50 = " + p50);
        Console.WriteLine("Q1 = " + q1);
        Console.WriteLine("Q2 = " + q2);
        Console.WriteLine("Q3 = " + q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("Interquartile Range = " + iqr);
        Console.WriteLine("Standard Deviation = " + stdDeviation);
        Console.WriteLine("Summation = " + sum);
    }

    static double Percentile(int[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length - 1);

        int lower = (int)Math.Floor(position);
        int upper = (int)Math.Ceiling(position);

        if (lower == upper)
            return sortedData[lower];

        return sortedData[lower] +
               (position - lower) *
               (sortedData[upper] - sortedData[lower]);
    }
}