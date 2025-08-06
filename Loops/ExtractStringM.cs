namespace Loops;

/**
 * Given a string, write a method that returns substring from between two double hash signs (#).
 */
public class ExtractStringM : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("ExtractString(\"##abc##def\") -> " + ExtractString("##abc##def"));
        Console.WriteLine("ExtractString(\"12####78\")   -> " + ExtractString("12####78"));
        Console.WriteLine("ExtractString(\"gar##d#en\")  -> " + ExtractString("gar##d#en"));
        Console.WriteLine("ExtractString(\"++##--##++\")  -> " + ExtractString("++##--##++"));
    }

    public static string ExtractString(string text)
    {
        // I assume this to be faster than regex compilation,
        // but this has not been tested
        var start = text.IndexOf("##", StringComparison.Ordinal);
        var end = text.IndexOf("##", start + 1, StringComparison.Ordinal);
        if (start == -1 || end == -1) return "empty string";
        var length = end - (start + 2);
        return length > 0 ? text.Substring(start + 2, length) : "empty string";
    }
}
