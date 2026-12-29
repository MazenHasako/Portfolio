using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Kontaktverwaltung
{

    public class PlzAnfrage
    {
        public string postcode { get; set; }
        public string country { get; set; }
        public string countryabbreviation { get; set; }
        public Place[] places { get; set; }
    }

    public class Place
    {
        [JsonPropertyName("place name")]
        public string placename { get; set; }
        public string longitude { get; set; }
        public string state { get; set; }
        public string stateabbreviation { get; set; }
        public string latitude { get; set; }
    }

    public class Kontakt
    {
        public int Id { get; set; }
        public string vorname {  get; set; }
        public string nachname { get; set; }
        public string geschlecht {  get; set; }
        public string plz {  get; set; }
        public string ort { get; set; }
        public string telefonnummer { get; set; }
        public string email { get; set; }
        public Kontakt(string vorname, string nachname, string geschlecht, string plz, string ort, string telefonnummer, string email)
        {
            this.vorname = vorname;
            this.nachname = nachname;
            this.geschlecht = geschlecht;
            this.plz = plz;
            this.ort = ort;
            this.telefonnummer = telefonnummer;
            this.email = email;
        }
        public override string ToString()
        {
            return $"ID: {Id} \nName: {vorname} {nachname} \nGeschlecht: {geschlecht} \nPLZ: {plz} \nOrt: {ort}\nTelefonnummer:" +
                $"{telefonnummer}\nE-Mail: {email}";
        }
    }
    public class KontaktDbContext: DbContext
    {
        public DbSet<Kontakt> Kontakte { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=PortfolioKontakte;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    internal class Program
    {
        private static readonly Regex EmailRegex = new Regex(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);
        static void Main(string[] args)
        {
          using (KontaktDbContext ctx = new KontaktDbContext())
          {
              ctx.Database.EnsureCreated();
          }
            HauptMenu();
        }
        public static void HauptMenu()
        {
            bool eingabe = true;
            while (eingabe)
            {
                eingabe = false;
                Console.WriteLine("===== Kontaktverwaltung =====\n\n1. Neuer Kontakt\n" +
                    "2. Kontakte anzeigen\n3. Kontakt bearbeiten\n4. Kontakt löschen\n5. Beenden" +
                    "\n\nAuswahl");
                int auswahl = int.Parse(Console.ReadLine());
                switch (auswahl)
                {
                    case 1:
                        NeuerKontakt();
                        break;
                    case 2:
                        KontakteAnzeigen();
                        break;
                    case 3:
                        KontaktBearbeiten();
                        break;
                    case 4:
                        KontaktLöschen();
                        break;
                    case 5:
                        Beenden();
                        break;
                    default:
                        Console.WriteLine("Ungültige Eingabe!!!! versuchen Sie nochmal");
                        eingabe = true;
                        break;
                } 
            }
        }
        public static void NeuerKontakt()
        {
            bool wiederholung;
            do
            {
                wiederholung = false;
                Console.WriteLine("Neuer Kontakt:\nVorname:");
                string? name = Console.ReadLine();
                string gender;

                do
                {
                    Console.Write("Geschlecht (m/w/d): ");
                    gender = (Console.ReadLine() ?? "").Trim().ToLower();
                
                    if (gender != "m" && gender != "w" && gender != "d")
                    {
                        Console.WriteLine("Ungültige Eingabe!");
                    }
                
                } while (gender != "m" && gender != "w" && gender != "d");

                HttpClient client = new HttpClient();
                string url;
                string antwort;

                string plz;

                do
                {
                    Console.Write("Postleitzahl: ");
                    plz = (Console.ReadLine() ?? "").Trim();
                
                    if (!System.Text.RegularExpressions.Regex.IsMatch(plz, @"^[0-9]{5}$"))
                    {
                        Console.WriteLine("Ungültige Postleitzahl!");
                    }
                
                } while (!System.Text.RegularExpressions.Regex.IsMatch(plz, @"^[0-9]{5}$"));
                string stadt = "";

                try
                {
                    url = $"https://api.zippopotam.us/de/{plz}";
                    antwort = client.GetStringAsync(url).Result;
                
                    PlzAnfrage? ort = JsonSerializer.Deserialize<PlzAnfrage>(antwort);
                
                    if (ort?.places != null)
                    {
                        foreach (Place p in ort.places)
                        {
                            Console.WriteLine($"Ort: {p.placename}");
                            stadt = p.placename;
                        }
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("PLZ-Abfrage fehlgeschlagen.");
                }
                
                if (string.IsNullOrWhiteSpace(stadt))
                {
                    Console.Write("Bitte Ort manuell eingeben: ");
                    stadt = Console.ReadLine() ?? "";
                }
                Console.Write("Nachname: ");
                string? nachname = Console.ReadLine();
                Console.WriteLine("Telefonnummer: ");
                string telefonnummer = Console.ReadLine();
                Console.WriteLine("E-Mail: ");
                bool richtigeEingabe;
                do
                {
                    richtigeEingabe = false;
                    string email = Console.ReadLine();

                    if (email != null)
                    {
                        bool istGueltig = EmailRegex.IsMatch(email);
                        if (istGueltig == true)
                        {
                            using (KontaktDbContext ctx = new KontaktDbContext())
                            {
                                if (name != null && nachname != null && gender != null && plz != null && stadt != null && stadt != "")
                                {
                                    Kontakt kontakt = new Kontakt(name, nachname, gender, plz, stadt, telefonnummer, email);
                                    ctx.Database.EnsureCreated();
                                    ctx.Add(kontakt);
                                    ctx.SaveChanges();
                                }
                                Console.WriteLine("Möchten Sie noch mehr Kontakte hinzufügen?");
                                string answer = Console.ReadLine();
                                if (answer == "ja" || answer == "Ja")
                                {
                                    Console.Clear();
                                    wiederholung = true;
                                }
                                else
                                {
                                    Console.WriteLine("Möchten Sie zur haupt Menu?");
                                    string answer1 = Console.ReadLine();
                                    if (answer1 == "ja" || answer1 == "Ja")
                                    {
                                        HauptMenu();
                                        wiederholung = false;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Programm wurde beendet");
                                        Console.ReadKey();
                                        wiederholung = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Email!!!! versuchen Sie nochmal");
                            richtigeEingabe = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Email!!!! versuchen Sie nochmal");
                        richtigeEingabe = true;
                    }
                } while (richtigeEingabe);
            } while (wiederholung);
        }
        public static void KontakteAnzeigen()
        {
            Console.WriteLine("****************************************");
            using (KontaktDbContext ctx = new KontaktDbContext())
            {
                var allKontakte = ctx.Kontakte.OrderBy(x => x.vorname);
                foreach (var item in allKontakte)
                {
                    Console.WriteLine(item);
                }
                Console.ReadKey();
            }
        }
        public static void KontaktBearbeiten()
        {
            Console.WriteLine("****************************************");
            using (KontaktDbContext ctx = new KontaktDbContext())
            {
                var allKontakte = ctx.Kontakte.OrderBy(x => x.Id);
                foreach (var item in allKontakte)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine("IdNummer:");
                int id = int.Parse(Console.ReadLine());
                bool nochmal;
                do
                {
                    nochmal = false;
                    Console.WriteLine("Was möchten Sie bearbeiten?\n1. Vorname\n2. Nachname\n3. Ort\n4. PLZ\n5. Telefonnumer\n6. E-Mail");
                    int bearbeiten = int.Parse(Console.ReadLine());
                    foreach (var item in allKontakte)
                    {

                        if (id == item.Id)
                        {

                            if (bearbeiten == 1)
                            {
                                Console.WriteLine("Neuen Vorname eingeben:");
                                item.vorname = Console.ReadLine();
                            }
                            else if (bearbeiten == 2)
                            {
                                Console.WriteLine("Neuen Nachname eingeben:");
                                item.nachname = Console.ReadLine();
                            }
                            else if (bearbeiten == 3)
                            {
                                Console.WriteLine("Neues Ort eingeben:");
                                item.ort = Console.ReadLine();
                            }
                            else if (bearbeiten == 4)
                            {
                                Console.WriteLine("Neue PLZ eingeben:");
                                HttpClient client = new HttpClient();
                                string plzAtwort = Console.ReadLine();
                                string url = $"https://api.zippopotam.us/de/{plzAtwort}";
                                string antwort = client.GetStringAsync(url).Result;
                                PlzAnfrage? ort = JsonSerializer.Deserialize<PlzAnfrage>(antwort);
                                string stadt = "";
                                if (ort?.places != null)
                                {
                                    foreach (Place p in ort.places)
                                    {
                                        Console.WriteLine($"Ort: {p.placename}");
                                        stadt = p.placename;
                                    }
                                }
                                if (stadt != "")
                                {
                                    item.ort = stadt;
                                    item.plz = plzAtwort;
                                }
                            }
                            else if (bearbeiten == 5)
                            {
                                Console.WriteLine("Neue Telefonnummer eingeben:");
                                item.telefonnummer = Console.ReadLine();
                            }
                            else if (bearbeiten == 6)
                            {
                                while (true)
                                {
                                    Console.WriteLine("Neue E-Mail eingeben");
                                    string email = Console.ReadLine();

                                    bool istGueltig = email != null && EmailRegex.IsMatch(email);

                                    if (istGueltig)
                                    {
                                        item.email = email;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Ungültige E-Mail!!!!! versuchen Sie nochmal");
                                        Console.ReadKey();
                                        Console.Clear();
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ungültige Eingabe");
                                nochmal = true;
                            }
                        }
                    }
                } while (nochmal);
                ctx.SaveChanges();
                Console.ReadKey();
            }
        }
        public static void KontaktLöschen()
        {
            Console.WriteLine("****************************************");
            using (KontaktDbContext ctx = new KontaktDbContext())
            {
                var alleKontakte = ctx.Kontakte;
                Console.WriteLine("IdNummer eingeben:");
                int id = int.Parse(Console.ReadLine());
                foreach (var item in alleKontakte)
                {
                    if (id == item.Id)
                    {
                        ctx.Remove(item);
                    }
                }
                ctx.SaveChanges();
                foreach (var item in alleKontakte)
                {
                    Console.WriteLine(item);
                }
                Console.ReadKey();
            } 
        }
        public static void Beenden()
        {
            Console.WriteLine("****************************************");
            Console.WriteLine("Das Programm wurde beendet");
            Console.ReadKey();
        }
    }
}
