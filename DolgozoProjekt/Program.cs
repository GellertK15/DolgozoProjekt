using System;
using System.Collections.Generic;
using System.IO;

namespace DolgozoProjekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dolgozo> dolgozok = new List<Dolgozo>();

            using (StreamReader sr = new StreamReader("adatok.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();
                    string[] adatok = sor.Split(' ');

                    dolgozok.Add(new Dolgozo(
                        adatok[0],
                        adatok[1],
                        adatok[2],
                        int.Parse(adatok[3]),
                        int.Parse(adatok[4])
                    ));
                }
            }

            Console.WriteLine($"3.feladat: A dolgozók száma: {dolgozok.Count}");

            //4.feladat
            int osszfizetes = 0;
            foreach (Dolgozo d in dolgozok)
            {
                if (d.Eletkor < 25)
                {
                    osszfizetes += d.Fizetes;
                }
            }
            Console.WriteLine($"4.feladat: A 25 éven aluliak összfizetése: {osszfizetes} Ft");

            //5. feladat
            Dolgozo legnagyobbFizetesu = dolgozok[0];
            foreach (Dolgozo d in dolgozok)
            {
                if (d.Fizetes > legnagyobbFizetesu.Fizetes)
                {
                    legnagyobbFizetesu = d;
                }
            }

            Console.WriteLine("5.feladat: A legnagyobb fizetésű dolgozó adatai:");
            Console.WriteLine($"    A dolgozó neve: {legnagyobbFizetesu.Vezeteknev} {legnagyobbFizetesu.Keresztnev}");
            Console.WriteLine($"    Neme: {legnagyobbFizetesu.Nem}");
            Console.WriteLine($"    Életkora: {legnagyobbFizetesu.Eletkor}");
            Console.WriteLine($"    Fizetése: {legnagyobbFizetesu.Fizetes} Ft");


            Console.Write("6.feladat: Kérem adjon meg egy összeget: ");
            string input = Console.ReadLine();
            int bekertOsszeg;

            if (int.TryParse(input, out bekertOsszeg))
            {
                bool vanNagyobbFizetesu = false;

                foreach (Dolgozo d in dolgozok)
                {
                    if (d.Fizetes > bekertOsszeg)
                    {
                        vanNagyobbFizetesu = true;
                        break;
                    }
                }

                if (vanNagyobbFizetesu)
                {
                    Console.WriteLine($"Van olyan dolgozó, akinek {bekertOsszeg} Ft felett van.");
                }
                else
                {
                    Console.WriteLine($"Nincs olyan dolgozó, akinek {bekertOsszeg} Ft felett van.");
                }
            }
        }
    }
}