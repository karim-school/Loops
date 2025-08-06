namespace Loops;

/**
 * Given two integers, write a method that returns first number raised to the power of second one.
 */
public class ToThePowerOf : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("ToThePowerOf(-2, 3) -> " + PowWrapper(-2, 3));
        Console.WriteLine("ToThePowerOf(5, 5)  -> " + PowWrapper(5, 5));
    }

    public static int PowWrapper(int a, int b)
    {
        var c = a;
        for (var i = 1; i < b; i++) c *= a;
        return c;
    }
}
