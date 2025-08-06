namespace Loops;

/**
 * Given an array of positive digits, write a method that returns number of times that two 7's are next to each other in an array.
 */
public class Two7sNextToEachOther : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("Two7sNextToEachOther([8, 2, 5, 7, 9, 0, 7, 7, 3, 1])       -> " + CountImmediateDuplicates([8, 2, 5, 7, 9, 0, 7, 7, 3, 1]));
        Console.WriteLine("Two7sNextToEachOther([9, 4, 5, 3, 7, 7, 7, 3, 2, 5, 7, 7]) -> " + CountImmediateDuplicates([9, 4, 5, 3, 7, 7, 7, 3, 2, 5, 7, 7]));
    }

    public static int CountImmediateDuplicates(int[] integers)
    {
        var hits = 0;
        var previous = integers[0];
        for (var i = 1; i < integers.Length; i++)
        {
            if (previous == integers[i]) hits++;
            previous = integers[i];
        }
        return hits;
    }
}
