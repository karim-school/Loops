namespace Loops;

/**
 * Given an array of integers, write a method that returns the biggest number in this array.
 */
public class TheBiggestNumber : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("TheBiggestNumber([190, 291, 145, 209, 280, 200]) -> " + GetBiggestNumber([190, 291, 145, 209, 280, 200]));
        Console.WriteLine("TheBiggestNumber([-9, -2, -7, -8, -4])           -> " + GetBiggestNumber([-9, -2, -7, -8, -4]));
    }

    public static int GetBiggestNumber(int[] integers)
    {
        var largest = integers[0];
        for (var i = 1; i < integers.Length; i++)
        {
            if (integers[i] > largest) largest = integers[i];
        }
        return largest;
    }
}
