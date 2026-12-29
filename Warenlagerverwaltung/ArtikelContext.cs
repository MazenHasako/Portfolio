using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace WarenlagerEF
{
    public class ArtikelContext : DbContext
    {
        public DbSet<Artikel> Artikels { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=.;Database=WarenlagerPortfolioDB;Trusted_Connection=True;Encrypt=False");
        }
        public void ImportArtikel()
        {
            if (!Artikels.Any())
            {
                using (StreamReader sr = new StreamReader("Artikel.csv"))
                {
                    sr.ReadLine();

                    string? zeile = sr.ReadLine();

                    while (zeile != null)
                    {
                        string[] spalten = zeile.Split(';');

                        Artikel artikel = new Artikel();

                        artikel.Id = int.Parse(spalten[0]);
                        artikel._bezeichnung = spalten[1];
                        artikel._istbestand = int.Parse(spalten[2]);
                        artikel._höchstbestand = int.Parse(spalten[3]);
                        artikel._preis = double.Parse(spalten[4]);
                        artikel._verbrauch = int.Parse(spalten[5]);
                        artikel._bestelldauerTagen = int.Parse(spalten[6]);

                        Artikels.Add(artikel);

                        zeile = sr.ReadLine();
                    }
                }
                SaveChanges();
            }
        }
        public double GetWarenwert()
        {
            return Artikels.Sum(a => a._preis * a._istbestand);
        }
    }
}
