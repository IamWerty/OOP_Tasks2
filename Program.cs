using OOP_Tasks2;
using System;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<MusicalInstrument> orchestra = new()
        {
            new Violin(),
            new Trombone(),
            new Ukulele(),
            new Cello()
        };

        foreach (var instrument in orchestra)
        {
            instrument.Show();
            instrument.Desc();
            instrument.History();
            Console.WriteLine();
        }
    }
}
