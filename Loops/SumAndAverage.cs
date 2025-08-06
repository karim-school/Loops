namespace Loops;

/**
 * Given two integers n and m (n <= m), write a method that returns sum of all integers and average from range [n, m].
 */
public class SumAndAverage : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("SumAndAverage(11, 66) -> " + FormatSumAndAverageBetweenIntegers(11, 66));
        Console.WriteLine("SumAndAverage(-10, 0) -> " + FormatSumAndAverageBetweenIntegers(-10, 0));
    }

    public static string FormatSumAndAverageBetweenIntegers(int n, int m)
    {
        if (n > m) throw new ArgumentException("n must be less than or equal to m");
        var range = Enumerable.Range(n, m - n + 1).ToArray();
        var sum = 0.0f;
        var average = 0.0f;
        foreach (var a in range) sum += a;
        average = sum / range.Length;
        return $"Sum: {sum}, Average: {average}";
    }
}
