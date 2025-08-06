namespace Loops;

/**
 * Write a method that prints 10 by 10 multiplication table. Remember readability (spaces in the right place).
 */
public class MultiplicationTable : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        for (var i = 1; i <= 10; i++)
        {
            for (var j = 1; j <= 10; j++)
            {
                Console.Write($"{i * j}".PadRight(3));
            }
            Console.WriteLine();
        }
    }
}
