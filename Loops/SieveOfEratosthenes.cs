namespace Loops;

/**
 * Given an integer n (n>2), write a method that returns prime numbers from range [2, n].
 */
public class SieveOfEratosthenes : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine($"SieveOfEratosthenes(30) -> [{string.Join(", ", GetPrimes(30))}]");
    }
    
    // Iterative solution
    
    public static int[] GetPrimes(int n)
    {
        if (n < 2) return [];
        var integers = Enumerable.Range(2, n - 1).ToList();
        var p = 2;
        while (true)
        {
            for (var i = 2 * p; i <= n; i += p) integers.Remove(i);
            try
            {
                var nextSmallest = integers.First(i => i > p);
                p = nextSmallest;
            }
            catch (InvalidOperationException)
            {
                break;
            }
        }
        return integers.ToArray();
    }
    
    // Recursive solution

    public static int[] GetPrimesRecursive(int n)
    {
        if (n < 2) return [];
        var integers = Enumerable.Range(2, n - 1).ToList();
        return FilterPrimes(integers, n).ToArray();
    }

    public static List<int> FilterPrimes(List<int> integers, int n, int p = 2)
    {
        for (var i = 2 * p; i <= n; i += p) integers.Remove(i);
        try
        {
            var nextSmallest = integers.First(i => i > p);
            return FilterPrimes(integers, n, nextSmallest);
        }
        catch (InvalidOperationException) {}
        return integers;
    }
}
