using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Tasks2
{
    public abstract class MusicalInstrument
    {
        public string Name { get; }
        public string Description { get; }
        public string HistoryInfo { get; }

        protected MusicalInstrument(string name, string description, string history)
        {
            Name = name;
            Description = description;
            HistoryInfo = history;
        }

        public virtual void Show() => Console.WriteLine($"Інструмент: {Name}");
        public abstract void Desc();
        public abstract void History();
    }
    public class Violin : MusicalInstrument
    {
        public Violin() : base("Скрипка", "Струнний інструмент з чотирма струнами", "З’явилася в Італії у XVI ст.") { }

        public override void Desc() => Console.WriteLine(Description);
        public override void History() => Console.WriteLine(HistoryInfo);
    }

    public class Trombone : MusicalInstrument
    {
        public Trombone() : base("Тромбон", "Духовий інструмент із рухомою трубкою", "Походить з XV століття, використовувався у військових оркестрах.") { }

        public override void Desc() => Console.WriteLine(Description);
        public override void History() => Console.WriteLine(HistoryInfo);
    }

    public class Ukulele : MusicalInstrument
    {
        public Ukulele() : base("Укулеле", "Невелика гітара з Гаваїв", "Виникла у XIX столітті на Гаваях.") { }

        public override void Desc() => Console.WriteLine(Description);
        public override void History() => Console.WriteLine(HistoryInfo);
    }

    public class Cello : MusicalInstrument
    {
        public Cello() : base("Віолончель", "Струнно-смичковий інструмент", "Сформувалась у XVII ст. в Італії.") { }

        public override void Desc() => Console.WriteLine(Description);
        public override void History() => Console.WriteLine(HistoryInfo);
    }
}
