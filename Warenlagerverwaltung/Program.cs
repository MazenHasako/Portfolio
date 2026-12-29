using WarenlagerEF;

using ArtikelContext ctx = new ArtikelContext();
ctx.Database.EnsureCreated();

ctx.ImportArtikel();
Console.WriteLine($"Warenwert: {ctx.GetWarenwert():F2} €");

