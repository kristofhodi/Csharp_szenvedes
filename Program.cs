using csv_file_gyak;
using System.Globalization;
using System.IO.Pipes;

var lines = File.ReadAllLines("vizibicikli.csv").Skip(1);

var Vizibiciklik = new List<Vizibicikli>();

foreach (var line in lines)
{
    int nap = 12;
    var columns = line.Split(", ");
    var Name = columns[0];
    var Id = columns[1];
    if (int.Parse(columns[2]) > int.Parse(columns[3]))
    {
        nap = 13;
    }

    DateTime kezdes = new DateTime(2025, 11, nap, int.Parse(columns[2]), int.Parse(columns[3]), 0);
    DateTime vegzes = new DateTime(2025, 11, nap, int.Parse(columns[4]), int.Parse(columns[5]), 0);

    TimeSpan menetIdo = vegzes - kezdes;

    Console.WriteLine(kezdes);
    Console.WriteLine(vegzes);
    Console.WriteLine(menetIdo);

    var berlesiDij = menetIdo.TotalMinutes / 30 * 1000;
    Console.WriteLine(berlesiDij);
}


