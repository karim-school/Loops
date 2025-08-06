namespace Loops;

/**
 * Given an array of numbers, write a method that checks if there are three adjacent numbers where second is greater by 1 than the first one and third is greater by 1 than the second one.
 */
public class ThreeIncreasingAdjacent : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("ThreeIncreasingAdjacent([45, 23, 44, 68, 65, 70, 80, 81, 82]) -> " + HasThreeIncreasingAdjacent([45, 23, 44, 68, 65, 70, 80, 81, 82]));
        Console.WriteLine("ThreeIncreasingAdjacent([7, 3, 5, 8, 9, 3, 1, 4])             -> " + HasThreeIncreasingAdjacent([7, 3, 5, 8, 9, 3, 1, 4]));
    }

    public static bool HasThreeIncreasingAdjacent(int[] integers)
    {
        for (var i = 2; i < integers.Length; i++)
        {
            var first = integers[i - 2];
            var second = integers[i - 1];
            var third = integers[i];
            if (third - 1 == second && second - 1 == first) return true;
        }
        return false;
    }
}
