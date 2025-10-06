using System;
using System.Collections.Generic;
using System.Linq;

class Auto
{
    private string _rendszam;
    private string _megfigyelesiHely;
    private int _megfigyelesOra;
    private int _megfigyelesPerc;

    public Auto(string rendszam, string megfigyelesiHely, int megfigyelesOra, int megfigyelesPerc)
    {
        _rendszam = rendszam;
        _megfigyelesiHely = megfigyelesiHely;
        _megfigyelesOra = megfigyelesOra;
        _megfigyelesPerc = megfigyelesPerc;
    }

    public string Rendszam { get { return _rendszam; } }
    public string MegfigyelesiHely { get { return _megfigyelesiHely; } }
    public int MegfigyelesOra { get { return _megfigyelesOra; } }
    public int MegfigyelesPerc { get { return _megfigyelesPerc; } }
    public int OsszPerc => _megfigyelesOra * 60 + _megfigyelesPerc;
}

class Program
{
    static void Main(string[] args)
    {
        var line = Console.ReadLine();
        var parts = line.Split(' ');
        int helyekSzama;
        int.TryParse(parts[0], out helyekSzama);

        int megfigyelesekSzama;
        int.TryParse(parts[1], out megfigyelesekSzama);

        var autok = Enumerable.Range(1, megfigyelesekSzama).Select(index =>
        {
            var line = Console.ReadLine();
            var parts = line.Split(' ');
            if (parts.Length == 4 && int.TryParse(parts[2], out int ora) && int.TryParse(parts[3], out int perc))
            {
                return new { Index = index, Auto = new Auto(parts[0], parts[1], ora, perc) };
            }
            else
            {
                throw new FormatException("Invalid input format");
            }
        }).ToDictionary(x => x.Index, x => x.Auto);

        // 1. feladat
        Console.WriteLine($"{autok.Select(x => x.Value.Rendszam).Distinct().Count()}");

        // 2. feladat
        string SorrendMegfigyelesszerint(List<Auto> megfigyelesek)
        {
            var autokCsoportositva = megfigyelesek
                .GroupBy(a => a.Rendszam)
                .Select(g =>
                {
                    var elso = g.OrderBy(a => a.MegfigyelesOra).ThenBy(a => a.MegfigyelesPerc).First();
                    var utolso = g.OrderByDescending(a => a.MegfigyelesOra).ThenByDescending(a => a.MegfigyelesPerc).First();

                    int elsoPerc = elso.MegfigyelesOra * 60 + elso.MegfigyelesPerc;
                    int utolsoPerc = utolso.MegfigyelesOra * 60 + utolso.MegfigyelesPerc;
                    int idotartam = utolsoPerc - elsoPerc;

                    return new
                    {
                        Rendszam = g.Key,
                        ElsoOra = elso.MegfigyelesOra,
                        ElsoPerc = elso.MegfigyelesPerc,
                        Ido = idotartam
                    };
                })
                .OrderBy(x => x.ElsoOra)
                .ThenBy(x => x.ElsoPerc)
                .ToList();

            return string.Join(" ", autokCsoportositva.Select(x => $"{x.Rendszam} {x.Ido}"));
        }

        Console.WriteLine(SorrendMegfigyelesszerint(autok.Values.ToList()));

        // 3. feladat – LEGFORGALMASABB SZAKASZ (javított változat)
        (string, string) LegforgalmasabbSzakasz(List<Auto> megfigyelesek)
        {
            var szamlalo = new Dictionary<(int, int), int>();

            foreach (var auto in megfigyelesek.GroupBy(a => a.Rendszam))
            {
                var sorrend = auto
                    .OrderBy(a => a.MegfigyelesOra * 60 + a.MegfigyelesPerc)
                    .ToList();

                for (int i = 0; i < sorrend.Count - 1; i++)
                {
                    int a = int.Parse(sorrend[i].MegfigyelesiHely);
                    int b = int.Parse(sorrend[i + 1].MegfigyelesiHely);

                    if (Math.Abs(a - b) == 1)
                    {
                        var szakasz = (a, b);
                        if (!szamlalo.ContainsKey(szakasz))
                            szamlalo[szakasz] = 0;
                        szamlalo[szakasz]++;
                    }
                }
            }

            var max = szamlalo
                .OrderByDescending(kvp => kvp.Value)
                .ThenBy(kvp => Math.Min(kvp.Key.Item1, kvp.Key.Item2))
                .ThenBy(kvp => Math.Max(kvp.Key.Item1, kvp.Key.Item2))
                .First().Key;

            return (max.Item1.ToString(), max.Item2.ToString());
        }

        var (a, b) = LegforgalmasabbSzakasz(autok.Values.ToList());
        Console.WriteLine($"{a} {b}");
    }
}
