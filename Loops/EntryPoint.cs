using System.Globalization;

namespace Loops;

public class EntryPoint
{
    public static void Main(string[] args)
    {
        // Make sure string representations of decimal numbers are printed using '.' instead of ','
        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        
        RunProject(typeof(MultiplicationTable));
        RunProject(typeof(TheBiggestNumber));
        RunProject(typeof(Two7sNextToEachOther));
        RunProject(typeof(ThreeIncreasingAdjacent));
        RunProject(typeof(SieveOfEratosthenes));
        RunProject(typeof(ExtractStringM));
        RunProject(typeof(FullSequenceOfLettersM));
        RunProject(typeof(SumAndAverage));
        RunProject(typeof(DrawTriangle));
        RunProject(typeof(ToThePowerOf));
    }

    public static void RunProject(Type type)
    {
        if (!typeof(SchoolProject).IsAssignableFrom(type))
        {
            throw new ArgumentException("type is not an instance of SchoolProject");
        }
        var projectInstance = type.GetConstructor([])?.Invoke([]);
        Console.WriteLine("--- " + type.Name);
        ((SchoolProject?)projectInstance)?.Run();
    }

    public abstract class SchoolProject
    {
        internal abstract void Run();
    }
}
