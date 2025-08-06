using System.Text;

namespace Loops;

/**
 * Given a string of two letters, where first one occurs before the second in the alphabet, write a method that returns full sequence of letters starting from first and ending at the second one.
 */
public class FullSequenceOfLettersM : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("FullSequenceOfLetters(\"ds\") -> " + FullSequenceOfLetters("ds"));
        Console.WriteLine("FullSequenceOfLetters(\"or\") -> " + FullSequenceOfLetters("or"));
    }

    public static string FullSequenceOfLetters(string text)
    {
        if (text.Length != 2) throw new ArgumentException("Text length must be 2 characters");
        if (!isLowerLetter(text[0]) || !isLowerLetter(text[1])) throw new ArgumentException("Characters must be ASCII letters in lower case (a-z)");
        if (text[0] > text[1]) throw new ArgumentException("The first letter must come before the last letter in alphabetic order");
        var builder = new StringBuilder();
        for (var i = text[0]; i <= text[1]; i++) builder.Append(i);
        return builder.ToString();
    }

    public static bool isLowerLetter(char c)
    {
        return c >= 'a' && c <= 'z';
    }
}
