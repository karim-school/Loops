namespace Loops;

/**
 * Write a method that draws triangle shape like below.
 */
public class DrawTriangle : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        var n = 19;
        for (var i = 0; i < (n >> 1) + 1; i++)
        {
            Console.WriteLine(new string(' ', (n >> 1) - i) + new string('*', i * 2 + 1));
        }
    }
}
