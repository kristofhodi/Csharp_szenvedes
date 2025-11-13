using csv_file_gyak;
using System.Globalization;
using System.IO.Pipes;

var lines = File.ReadAllLines("vizibicikli.csv").Skip(1);

var Vizibiciklik = new List<Vizibicikli>();

foreach (var line in lines)
{
    int nap = 12;
    var columns = line.Split(", ");
    var vizibicikli = new Vizibicikli();
    vizibicikli.Name = columns[0];
    vizibicikli.Id = columns[1];
    if (int.Parse(columns[2]) >= int.Parse(columns[4]))
    {
        nap = 13;
    }
    vizibicikli.Kezdes = new DateTime(2025, 11, 12, int.Parse(columns[2]), int.Parse(columns[3]), 0);
    vizibicikli.Vegzes = new DateTime(2025, 11, nap, int.Parse(columns[4]), int.Parse(columns[5]), 0);

    TimeSpan menetIdo = vizibicikli.Vegzes - vizibicikli.Kezdes;
    var berles = (menetIdo.TotalMinutes / 30) * 1000;

    vizibicikli.Berles = berles;

    Vizibiciklik.Add(vizibicikli);
    
    
    Console.WriteLine(vizibicikli.Name);
    Console.WriteLine(vizibicikli.Id);
    Console.WriteLine(vizibicikli.Kezdes);
    Console.WriteLine(vizibicikli.Vegzes);
    Console.WriteLine(vizibicikli.Berles);
}

var groupedBicikli = Vizibiciklik.GroupBy(b => b.Id).Select(g => new {id = g.Key, fizetendo = g.Sum(b => b.Berles)});

var legKeresettebb = groupedBicikli.MaxBy(b => b.fizetendo);
Console.WriteLine(legKeresettebb);

Console.WriteLine("Adja meg melyiket szeretne megnezni: ");
var randomBicikli = Console.ReadLine().ToUpper();

var randomKeresett = groupedBicikli.FirstOrDefault(b => b.id.Equals(randomBicikli));
Console.WriteLine(randomKeresett);